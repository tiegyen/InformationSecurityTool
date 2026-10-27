using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;

namespace RsaTool
{
    /// <summary>
    /// Lớp lưu trữ cặp khóa RSA và các số nguyên tố sinh khóa.
    /// </summary>
    public class RsaKeyPair
    {
        public BigInteger N { get; set; } // Modulus n = p * q
        public BigInteger E { get; set; } // Số mũ công khai (public exponent)
        public BigInteger D { get; set; } // Số mũ bí mật (private exponent)
        public BigInteger P { get; set; } // Số nguyên tố thứ nhất
        public BigInteger Q { get; set; } // Số nguyên tố thứ hai
    }

    /// <summary>
    /// Lớp triển khai thuật toán mã hóa RSA tự tạo (không dùng System.Security.Cryptography).
    /// </summary>
    public static class RsaCustom
    {
        // Bộ sinh số ngẫu nhiên duy nhất dùng System.Random theo đúng ràng buộc
        private static readonly Random Rng = new Random();

        #region Các thuật toán toán học cơ bản

        /// <summary>
        /// Thuật toán Square-and-Multiply (Bình phương và nhân) tính (@base ^ exp) % mod.
        /// Độ phức tạp O(log(exp)).
        /// </summary>
        public static BigInteger ModPow(BigInteger @base, BigInteger exp, BigInteger mod)
        {
            if (mod <= 0)
                throw new ArgumentException("Modulus phải là số nguyên dương.", nameof(mod));
            if (exp < 0)
                throw new ArgumentException("Số mũ không được âm.", nameof(exp));
            if (mod == 1)
                return 0;

            BigInteger result = 1;
            BigInteger b = @base % mod;
            if (b < 0)
                b += mod; // Đảm bảo cơ số không âm

            // Duyệt từng bit của số mũ từ phải sang trái (LSB -> MSB)
            while (exp > 0)
            {
                // Nếu bit hiện tại là 1 (số lẻ): Nhân vào kết quả tích lũy
                if (!exp.IsEven)
                {
                    result = (result * b) % mod;
                }

                // Bình phương cơ số cho bit tiếp theo
                b = (b * b) % mod;

                // Dịch phải 1 bit (chia 2)
                exp >>= 1;
            }

            return result;
        }

        /// <summary>
        /// Thuật toán Euclid mở rộng: Tìm gcd(a, b) và các hệ số x, y sao cho a*x + b*y = gcd(a, b).
        /// </summary>
        public static BigInteger ExtendedGcd(BigInteger a, BigInteger b, out BigInteger x, out BigInteger y)
        {
            if (b == 0)
            {
                x = 1;
                y = 0;
                return a;
            }

            BigInteger x0 = 1, y0 = 0;
            BigInteger x1 = 0, y1 = 1;

            while (b > 0)
            {
                BigInteger q = a / b;
                BigInteger r = a % b;

                // Cập nhật các hệ số theo biểu thức: r = a - q * b
                BigInteger nextX = x0 - q * x1;
                BigInteger nextY = y0 - q * y1;

                a = b;
                b = r;
                x0 = x1;
                y0 = y1;
                x1 = nextX;
                y1 = nextY;
            }

            x = x0;
            y = y0;
            return a;
        }

        /// <summary>
        /// Tìm nghịch đảo modulo d = a^(-1) mod m sao cho (a * d) % m == 1 bằng thuật toán Euclid mở rộng.
        /// </summary>
        public static BigInteger ModInverse(BigInteger a, BigInteger m)
        {
            if (m <= 0)
                throw new ArgumentException("Modulus phải là số nguyên dương.", nameof(m));

            BigInteger gcd = ExtendedGcd(a, m, out BigInteger x, out _);
            if (gcd != 1)
            {
                throw new InvalidOperationException($"Không tồn tại nghịch đảo modulo vì gcd({a}, {m}) != 1.");
            }

            BigInteger res = x % m;
            if (res < 0)
            {
                res += m; // Đảm bảo kết quả nằm trong khoảng [0, m - 1]
            }

            return res;
        }

        /// <summary>
        /// Sinh số nguyên lớn ngẫu nhiên trong đoạn [min, max] dùng System.Random (phương pháp Rejection Sampling).
        /// </summary>
        private static BigInteger NextBigInteger(BigInteger min, BigInteger max, Random rng)
        {
            if (min > max)
                throw new ArgumentException("min phải nhỏ hơn hoặc bằng max.");

            BigInteger range = max - min + 1;
            int bitLength = (int)range.GetBitLength();
            int byteLength = (bitLength + 7) / 8;
            byte[] buffer = new byte[byteLength];
            int excessBits = byteLength * 8 - bitLength;
            byte mask = (byte)(0xFF >> excessBits);

            BigInteger val;
            do
            {
                rng.NextBytes(buffer);
                if (excessBits > 0 && buffer.Length > 0)
                {
                    buffer[^1] &= mask; // Xóa các bit vượt ngoài phạm vi số bit
                }
                val = new BigInteger(buffer, isUnsigned: true, isBigEndian: false);
            } while (val >= range);

            return min + val;
        }

        /// <summary>
        /// Kiểm tra tính nguyên tố bằng thuật toán xác suất Miller-Rabin (mặc định 20 vòng).
        /// Xác suất sai sót tối đa là (1/4)^20 ≈ 9.09 x 10^-13.
        /// </summary>
        public static bool IsProbablePrime(BigInteger n, int rounds = 20)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if (n.IsEven) return false;

            // Bước 0: Sàng nhanh với các số nguyên tố nhỏ để loại bỏ phần lớn hợp số ngay lập tức
            int[] smallPrimes = [3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97];
            foreach (int p in smallPrimes)
            {
                if (n == p) return true;
                if (n % p == 0) return false;
            }

            // Bước 1: Biểu diễn n - 1 dưới dạng 2^s * d, với d là số lẻ
            BigInteger d = n - 1;
            int s = 0;
            while (d.IsEven)
            {
                d >>= 1;
                s++;
            }

            // Bước 2: Lặp kiểm tra với số vòng chỉ định (tối thiểu 20 vòng)
            int actualRounds = Math.Max(rounds, 20);
            for (int i = 0; i < actualRounds; i++)
            {
                // Chọn ngẫu nhiên nhân chứng a trong đoạn [2, n - 2]
                BigInteger a = NextBigInteger(2, n - 2, Rng);

                // Tính x = (a ^ d) mod n
                BigInteger x = ModPow(a, d, n);

                if (x == 1 || x == n - 1)
                    continue;

                bool composite = true;
                // Lặp s - 1 lần bình phương: x = (x ^ 2) mod n
                for (int r = 1; r < s; r++)
                {
                    x = ModPow(x, 2, n);
                    if (x == n - 1)
                    {
                        composite = false;
                        break;
                    }
                }

                // Nếu không tìm được x == n - 1 thì chắc chắn n là hợp số
                if (composite)
                    return false;
            }

            // Nếu vượt qua tất cả các vòng, n là số nguyên tố với xác suất cực cao
            return true;
        }

        /// <summary>
        /// Sinh số nguyên tố ngẫu nhiên có đúng số bit chỉ định.
        /// </summary>
        public static BigInteger GeneratePrime(int bits)
        {
            if (bits < 2)
                throw new ArgumentException("Số bit phải >= 2.", nameof(bits));
            if (bits == 2)
                return Rng.Next(0, 2) == 0 ? 2 : 3;

            int byteLength = (bits + 7) / 8;
            byte[] buffer = new byte[byteLength];
            int excessBits = byteLength * 8 - bits;

            while (true)
            {
                Rng.NextBytes(buffer);

                // Xóa bit thừa nếu bits không tròn byte
                if (excessBits > 0)
                {
                    byte mask = (byte)(0xFF >> excessBits);
                    buffer[^1] &= mask;
                }

                // Bật bit cao nhất (bit bits - 1) lên 1 để đảm bảo số sinh ra có đủ số bit
                int highBitInByte = (bits - 1) % 8;
                buffer[^1] |= (byte)(1 << highBitInByte);

                // Bật bit thấp nhất (bit 0) lên 1 để đảm bảo là số lẻ
                buffer[0] |= 1;

                BigInteger candidate = new BigInteger(buffer, isUnsigned: true, isBigEndian: false);

                // Kiểm tra nguyên tố bằng Miller-Rabin với ít nhất 20 vòng
                if (IsProbablePrime(candidate, 20))
                {
                    return candidate;
                }
            }
        }

        #endregion

        #region Sinh khóa RSA

        /// <summary>
        /// Sinh cặp khóa RSA: p, q mỗi số keyBits/2 bit, p != q, e = 65537 (gcd(e, phi) = 1).
        /// </summary>
        public static RsaKeyPair GenerateKeys(int keyBits = 1024)
        {
            if (keyBits < 16 || keyBits % 2 != 0)
                throw new ArgumentException("keyBits phải là số chẵn >= 16.", nameof(keyBits));

            int primeBits = keyBits / 2;
            BigInteger e = 65537;

            while (true)
            {
                // Bước 1: Sinh 2 số nguyên tố p và q độc lập
                BigInteger p = GeneratePrime(primeBits);
                BigInteger q = GeneratePrime(primeBits);

                // Đảm bảo p != q
                if (p == q)
                    continue;

                // Bước 2: Tính modulus n = p * q
                BigInteger n = p * q;

                // Bước 3: Tính hàm Euler phi(n) = (p - 1) * (q - 1)
                BigInteger phi = (p - 1) * (q - 1);

                // Bước 4: Kiểm tra gcd(e, phi) = 1 bằng thuật toán Euclid mở rộng
                BigInteger gcd = ExtendedGcd(e, phi, out BigInteger x, out _);
                if (gcd != 1)
                    continue; // Nếu không nguyên tố cùng nhau thì sinh lại p, q

                // Bước 5: Tính số mũ bí mật d = e^(-1) mod phi(n)
                BigInteger d = x % phi;
                if (d < 0)
                    d += phi;

                return new RsaKeyPair
                {
                    N = n,
                    E = e,
                    D = d,
                    P = p,
                    Q = q
                };
            }
        }

        #endregion

        #region Mã hóa / Giải mã theo khối (Bytes & Stream)

        /// <summary>
        /// Mã hóa luồng dữ liệu (Stream) theo cơ chế chia khối:
        /// - k = số byte của modulus n.
        /// - Khối plaintext dài (k - 1) byte, đệm byte 0 vào cuối khối nếu thiếu.
        /// - Khối ciphertext dài đúng k byte (đệm byte 0 vào đầu).
        /// - Ghi 8 byte đầu là độ dài gốc (Big-Endian) để cắt bỏ phần đệm khi giải mã.
        /// </summary>
        private static void EncryptStream(Stream inStream, Stream outStream, BigInteger n, BigInteger e)
        {
            // Xác định số byte của n trong biểu diễn không dấu Big-Endian
            int k = n.ToByteArray(isUnsigned: true, isBigEndian: true).Length;
            if (k < 2)
                throw new ArgumentException("Modulus n quá nhỏ để mã hóa theo khối.", nameof(n));

            int plainBlockSize = k - 1;
            long originalLength = inStream.Length - inStream.Position;

            // Ghi 8 byte đầu lưu độ dài thực tế của dữ liệu (Big-Endian)
            for (int i = 7; i >= 0; i--)
            {
                outStream.WriteByte((byte)((originalLength >> (i * 8)) & 0xFF));
            }

            // Nếu dữ liệu rỗng, kết thúc sau khi ghi 8 byte độ dài 0
            if (originalLength == 0)
                return;

            byte[] plainBuffer = new byte[plainBlockSize];
            byte[] cipherBuffer = new byte[k];

            int bytesRead;
            while ((bytesRead = inStream.Read(plainBuffer, 0, plainBlockSize)) > 0)
            {
                // Nếu khối cuối không đủ (k - 1) byte, đệm các byte còn lại bằng 0
                if (bytesRead < plainBlockSize)
                {
                    Array.Clear(plainBuffer, bytesRead, plainBlockSize - bytesRead);
                }

                // Chuyển khối byte sang BigInteger (luôn dương, không dấu, Big-Endian)
                // Vì plainBlockSize = k - 1 nên giá trị m luôn nhỏ hơn n
                BigInteger m = new BigInteger(plainBuffer, isUnsigned: true, isBigEndian: true);

                // Tính c = (m ^ e) mod n bằng square-and-multiply
                BigInteger c = ModPow(m, e, n);

                // Chuyển c sang mảng byte với đúng k byte (đệm 0 ở đầu)
                byte[] cBytes = c.ToByteArray(isUnsigned: true, isBigEndian: true);
                Array.Clear(cipherBuffer, 0, k);
                if (cBytes.Length <= k)
                {
                    Array.Copy(cBytes, 0, cipherBuffer, k - cBytes.Length, cBytes.Length);
                }
                else
                {
                    Array.Copy(cBytes, cBytes.Length - k, cipherBuffer, 0, k);
                }

                // Ghi đúng k byte khối bản mã vào luồng đích
                outStream.Write(cipherBuffer, 0, k);
            }
        }

        /// <summary>
        /// Giải mã luồng dữ liệu (Stream) theo cơ chế chia khối:
        /// - Đọc 8 byte đầu lấy độ dài gốc.
        /// - Đọc từng khối k byte ciphertext, giải mã thành (k - 1) byte plaintext.
        /// - Cắt bỏ phần đệm ở khối cuối dựa trên độ dài gốc ban đầu.
        /// </summary>
        private static void DecryptStream(Stream inStream, Stream outStream, BigInteger n, BigInteger d)
        {
            int k = n.ToByteArray(isUnsigned: true, isBigEndian: true).Length;
            if (k < 2)
                throw new ArgumentException("Modulus n quá nhỏ.", nameof(n));

            int plainBlockSize = k - 1;

            // Đọc 8 byte đầu lưu độ dài gốc
            byte[] header = new byte[8];
            int headerRead = inStream.Read(header, 0, 8);
            if (headerRead < 8)
                throw new InvalidDataException("Dữ liệu bản mã không hợp lệ (nhỏ hơn 8 byte header độ dài).");

            long originalLength = 0;
            for (int i = 0; i < 8; i++)
            {
                originalLength = (originalLength << 8) | header[i];
            }

            if (originalLength < 0)
                throw new InvalidDataException("Độ dài dữ liệu gốc trong bản mã không hợp lệ.");

            if (originalLength == 0)
                return;

            byte[] cipherBuffer = new byte[k];
            byte[] plainBuffer = new byte[plainBlockSize];
            long remainingBytes = originalLength;

            int bytesRead;
            while ((bytesRead = inStream.Read(cipherBuffer, 0, k)) > 0)
            {
                if (bytesRead < k)
                    throw new InvalidDataException("Khối bản mã bị cắt cụt (không đủ k byte).");

                // Đổi khối ciphertext k byte sang BigInteger (không dấu, Big-Endian)
                BigInteger c = new BigInteger(cipherBuffer, isUnsigned: true, isBigEndian: true);

                // Tính m = (c ^ d) mod n bằng square-and-multiply
                BigInteger m = ModPow(c, d, n);

                // Chuyển m về đúng (k - 1) byte (đệm 0 ở đầu)
                byte[] mBytes = m.ToByteArray(isUnsigned: true, isBigEndian: true);
                Array.Clear(plainBuffer, 0, plainBlockSize);
                if (mBytes.Length <= plainBlockSize)
                {
                    Array.Copy(mBytes, 0, plainBuffer, plainBlockSize - mBytes.Length, mBytes.Length);
                }
                else
                {
                    Array.Copy(mBytes, mBytes.Length - plainBlockSize, plainBuffer, 0, plainBlockSize);
                }

                // Ghi vào kết quả, chỉ lấy số byte thực tế để cắt bỏ phần đệm ở khối cuối
                int bytesToWrite = (int)Math.Min(plainBlockSize, remainingBytes);
                if (bytesToWrite > 0)
                {
                    outStream.Write(plainBuffer, 0, bytesToWrite);
                    remainingBytes -= bytesToWrite;
                }
            }

            if (remainingBytes > 0)
                throw new InvalidDataException("Dữ liệu bản mã bị thiếu khối so với độ dài gốc trong header.");
        }

        /// <summary>
        /// Mã hóa mảng byte dữ liệu bằng khóa công khai (n, e).
        /// </summary>
        public static byte[] EncryptBytes(byte[] data, BigInteger n, BigInteger e)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            using var inMs = new MemoryStream(data);
            using var outMs = new MemoryStream();
            EncryptStream(inMs, outMs, n, e);
            return outMs.ToArray();
        }

        /// <summary>
        /// Giải mã mảng byte bản mã bằng khóa bí mật (n, d).
        /// </summary>
        public static byte[] DecryptBytes(byte[] cipher, BigInteger n, BigInteger d)
        {
            if (cipher == null)
                throw new ArgumentNullException(nameof(cipher));

            using var inMs = new MemoryStream(cipher);
            using var outMs = new MemoryStream();
            DecryptStream(inMs, outMs, n, d);
            return outMs.ToArray();
        }

        /// <summary>
        /// Mã hóa file nhị phân bất kỳ bằng khóa công khai (n, e).
        /// </summary>
        public static void EncryptFile(string inPath, string outPath, BigInteger n, BigInteger e)
        {
            if (!File.Exists(inPath))
                throw new FileNotFoundException($"Không tìm thấy file nguồn: {inPath}");

            using var inStream = File.OpenRead(inPath);
            using var outStream = File.Create(outPath);
            EncryptStream(inStream, outStream, n, e);
        }

        /// <summary>
        /// Giải mã file nhị phân bằng khóa bí mật (n, d).
        /// </summary>
        public static void DecryptFile(string inPath, string outPath, BigInteger n, BigInteger d)
        {
            if (!File.Exists(inPath))
                throw new FileNotFoundException($"Không tìm thấy file mã hóa: {inPath}");

            using var inStream = File.OpenRead(inPath);
            using var outStream = File.Create(outPath);
            DecryptStream(inStream, outStream, n, d);
        }

        #endregion

        #region Lưu / Đọc khóa dạng Text (Hex)

        /// <summary>
        /// Lưu khóa ra file text dưới dạng Hex (N, E, D).
        /// </summary>
        public static void SaveKey(string filePath, BigInteger n, BigInteger e, BigInteger d)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"N={n.ToString("X")}");
            sb.AppendLine($"E={e.ToString("X")}");
            if (d > 0)
            {
                sb.AppendLine($"D={d.ToString("X")}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Tiện ích lưu cặp khóa RsaKeyPair ra file text.
        /// </summary>
        public static void SaveKey(string filePath, RsaKeyPair keyPair)
        {
            if (keyPair == null) throw new ArgumentNullException(nameof(keyPair));
            SaveKey(filePath, keyPair.N, keyPair.E, keyPair.D);
        }

        /// <summary>
        /// Đọc khóa từ file text (N, E, D ở dạng Hex).
        /// </summary>
        public static (BigInteger N, BigInteger E, BigInteger D) LoadKey(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Không tìm thấy file khóa: {filePath}");

            BigInteger n = BigInteger.Zero;
            BigInteger e = BigInteger.Zero;
            BigInteger d = BigInteger.Zero;

            foreach (string rawLine in File.ReadAllLines(filePath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('=', 2);
                if (parts.Length != 2) continue;

                string key = parts[0].Trim().ToUpperInvariant();
                string valHex = parts[1].Trim();

                // Thêm tiền tố "0" để BigInteger.Parse không hiểu nhầm là số âm khi bit cao nhất là 1
                BigInteger val = BigInteger.Parse("0" + valHex, NumberStyles.HexNumber);

                switch (key)
                {
                    case "N": n = val; break;
                    case "E": e = val; break;
                    case "D": d = val; break;
                }
            }

            return (n, e, d);
        }

        #endregion
    }
}
