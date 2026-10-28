using System;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace InformationSecurityTool
{
    public static class BitcoinLogic
    {
        private const string Base58Alphabet = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";

        // Tham số đường cong secp256k1 theo chuẩn SEC 2
        public static readonly BigInteger P = BigInteger.Parse(
            "0FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFC2F",
            NumberStyles.HexNumber);

        public static readonly BigInteger N = BigInteger.Parse(
            "0FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEBAAEDCE6AF48A03BBFD25E8CD0364141",
            NumberStyles.HexNumber);

        public static readonly BigInteger Gx = BigInteger.Parse(
            "079BE667EF9DCBBAC55A06295CE870B07029BFCDB2DCE28D959F2815B16F81798",
            NumberStyles.HexNumber);

        public static readonly BigInteger Gy = BigInteger.Parse(
            "0483ADA7726A3C4655DA4FBFC0E1108A8FD17B448A68554199C47D08FFB10D4B8",
            NumberStyles.HexNumber);

        #region Toán học đường cong Elliptic secp256k1

        private static BigInteger ModPositive(BigInteger a, BigInteger m)
        {
            BigInteger r = a % m;
            return r < 0 ? r + m : r;
        }

        private static BigInteger ModInverse(BigInteger a, BigInteger m)
        {
            a = ModPositive(a, m);
            if (a.IsZero)
                throw new DivideByZeroException("Không thể tìm nghịch đảo modulo của 0.");

            BigInteger x0 = 1, x1 = 0;
            BigInteger r0 = a, r1 = m;

            while (!r1.IsZero)
            {
                BigInteger q = r0 / r1;
                (r0, r1) = (r1, r0 - q * r1);
                (x0, x1) = (x1, x0 - q * x1);
            }

            if (r0 != 1)
                throw new InvalidOperationException("Không tồn tại nghịch đảo modulo.");

            return ModPositive(x0, m);
        }

        public static (BigInteger X, BigInteger Y, bool IsInfinity) PointDouble(
            (BigInteger X, BigInteger Y, bool IsInfinity) pt)
        {
            if (pt.IsInfinity || pt.Y.IsZero)
                return (BigInteger.Zero, BigInteger.Zero, true);

            // s = (3 * x^2 + a) / (2 * y) mod p, với a = 0 trên secp256k1
            BigInteger num = ModPositive(3 * pt.X * pt.X, P);
            BigInteger den = ModInverse(2 * pt.Y, P);
            BigInteger s = ModPositive(num * den, P);

            BigInteger rx = ModPositive(s * s - 2 * pt.X, P);
            BigInteger ry = ModPositive(s * (pt.X - rx) - pt.Y, P);

            return (rx, ry, false);
        }

        public static (BigInteger X, BigInteger Y, bool IsInfinity) PointAdd(
            (BigInteger X, BigInteger Y, bool IsInfinity) p1,
            (BigInteger X, BigInteger Y, bool IsInfinity) p2)
        {
            if (p1.IsInfinity) return p2;
            if (p2.IsInfinity) return p1;

            if (p1.X == p2.X)
            {
                if (ModPositive(p1.Y + p2.Y, P).IsZero)
                    return (BigInteger.Zero, BigInteger.Zero, true);
                return PointDouble(p1);
            }

            BigInteger num = ModPositive(p2.Y - p1.Y, P);
            BigInteger den = ModInverse(p2.X - p1.X, P);
            BigInteger s = ModPositive(num * den, P);

            BigInteger rx = ModPositive(s * s - p1.X - p2.X, P);
            BigInteger ry = ModPositive(s * (p1.X - rx) - p1.Y, P);

            return (rx, ry, false);
        }

        public static (BigInteger X, BigInteger Y) ScalarMultiplyGenerator(BigInteger k)
        {
            if (k <= 0 || k >= N)
                throw new ArgumentOutOfRangeException(nameof(k), "Khóa bí mật phải nằm trong khoảng [1, n - 1].");

            var result = (X: BigInteger.Zero, Y: BigInteger.Zero, IsInfinity: true);
            var addend = (X: Gx, Y: Gy, IsInfinity: false);
            BigInteger scalar = k;

            while (scalar > 0)
            {
                if (!scalar.IsEven)
                {
                    result = PointAdd(result, addend);
                }
                addend = PointDouble(addend);
                scalar >>= 1;
            }

            if (result.IsInfinity)
                throw new InvalidOperationException("Điểm kết quả rơi vào điểm vô cực.");

            return (result.X, result.Y);
        }

        #endregion

        #region Kiểm tra và sinh khóa Bitcoin

        public static bool TryValidatePrivateKey(string? privateKeyHex, out BigInteger scalar, out string errorMessage)
        {
            scalar = BigInteger.Zero;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(privateKeyHex))
            {
                errorMessage = "Khóa bí mật không được để trống.";
                return false;
            }

            string trimmed = privateKeyHex.Trim();
            if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = trimmed.Substring(2);
            }

            if (trimmed.Length != 64)
            {
                errorMessage = "Khóa bí mật phải có đúng 64 ký tự Hex (32 byte).";
                return false;
            }

            byte[] privBytes;
            try
            {
                privBytes = Convert.FromHexString(trimmed);
            }
            catch (FormatException)
            {
                errorMessage = "Khóa bí mật chứa ký tự không phải định dạng Hex hợp lệ.";
                return false;
            }

            scalar = new BigInteger(privBytes, isUnsigned: true, isBigEndian: true);
            if (scalar < 1 || scalar >= N)
            {
                errorMessage = "Giá trị khóa bí mật phải nằm trong khoảng [1, n - 1] của đường cong secp256k1.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Bước 1: Sinh Private Key (32-byte ngẫu nhiên an toàn trong khoảng [1, n - 1])
        /// Trả về chuỗi định dạng Hex 64 ký tự.
        /// </summary>
        public static string GeneratePrivateKey()
        {
            byte[] privateKeyBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            while (true)
            {
                rng.GetBytes(privateKeyBytes);
                BigInteger k = new BigInteger(privateKeyBytes, isUnsigned: true, isBigEndian: true);
                if (k >= 1 && k < N)
                {
                    return Convert.ToHexString(privateKeyBytes);
                }
            }
        }

        /// <summary>
        /// Bước 2: Tạo Public Key NÉN 33 byte (66 ký tự Hex) trên đường cong secp256k1:
        /// Tiền tố 02 nếu y chẵn, 03 nếu y lẻ, theo sau là tọa độ x 32 byte Big-Endian.
        /// </summary>
        public static string DerivePublicKey(string privateKeyHex)
        {
            if (!TryValidatePrivateKey(privateKeyHex, out BigInteger k, out string error))
            {
                throw new ArgumentException(error, nameof(privateKeyHex));
            }

            var (x, y) = ScalarMultiplyGenerator(k);

            byte[] compressed = new byte[33];
            compressed[0] = y.IsEven ? (byte)0x02 : (byte)0x03;

            byte[] xBytes = x.ToByteArray(isUnsigned: true, isBigEndian: true);
            if (xBytes.Length <= 32)
            {
                Array.Copy(xBytes, 0, compressed, 33 - xBytes.Length, xBytes.Length);
            }
            else
            {
                Array.Copy(xBytes, xBytes.Length - 32, compressed, 1, 32);
            }

            return Convert.ToHexString(compressed);
        }

        /// <summary>
        /// Bước 3: Tạo địa chỉ Bitcoin P2PKH chuẩn từ Public Key nén:
        /// Hash160 = RIPEMD160(SHA256(pubKey)), thêm version byte 0x00,
        /// nối 4 byte đầu của SHA256(SHA256(payload)), mã hóa Base58.
        /// </summary>
        public static string DeriveAddress(string publicKeyHex)
        {
            if (string.IsNullOrWhiteSpace(publicKeyHex))
                throw new ArgumentException("Khóa công khai không được để trống.", nameof(publicKeyHex));

            byte[] pubKeyBytes;
            try
            {
                pubKeyBytes = Convert.FromHexString(publicKeyHex.Trim());
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Khóa công khai không đúng định dạng Hex.", nameof(publicKeyHex), ex);
            }

            if (pubKeyBytes.Length != 33 || (pubKeyBytes[0] != 0x02 && pubKeyBytes[0] != 0x03))
            {
                throw new ArgumentException("Khóa công khai nén phải có độ dài 33 byte và bắt đầu bằng 02 hoặc 03.", nameof(publicKeyHex));
            }

            byte[] sha256Hash = SHA256.HashData(pubKeyBytes);
            byte[] hash160 = ComputeRipemd160(sha256Hash);

            byte[] payload = new byte[21];
            payload[0] = 0x00; // Mainnet P2PKH version byte
            Array.Copy(hash160, 0, payload, 1, 20);

            byte[] checksum = SHA256.HashData(SHA256.HashData(payload));

            byte[] addressBytes = new byte[25];
            Array.Copy(payload, 0, addressBytes, 0, 21);
            Array.Copy(checksum, 0, addressBytes, 21, 4);

            return Base58Encode(addressBytes);
        }

        #endregion

        #region Base58 và Base58Check

        public static string Base58Encode(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            int leadingZeros = 0;
            while (leadingZeros < data.Length && data[leadingZeros] == 0)
            {
                leadingZeros++;
            }

            BigInteger value = new BigInteger(data, isUnsigned: true, isBigEndian: true);
            var sb = new StringBuilder();
            while (value > 0)
            {
                value = BigInteger.DivRem(value, 58, out BigInteger remainder);
                sb.Insert(0, Base58Alphabet[(int)remainder]);
            }

            for (int i = 0; i < leadingZeros; i++)
            {
                sb.Insert(0, '1');
            }

            return sb.ToString();
        }

        /// <summary>
        /// Giải mã chuỗi Base58Check và kiểm tra 4 byte checksum cuối.
        /// Trả về phần payload (21 byte gồm version + hash160). Ném FormatException nếu sai ký tự hoặc sai checksum.
        /// </summary>
        public static byte[] Base58CheckDecode(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new FormatException("Địa chỉ không được để trống.");

            int leadingOnes = 0;
            while (leadingOnes < address.Length && address[leadingOnes] == '1')
            {
                leadingOnes++;
            }

            BigInteger value = BigInteger.Zero;
            foreach (char c in address)
            {
                int digit = Base58Alphabet.IndexOf(c);
                if (digit < 0)
                    throw new FormatException($"Ký tự '{c}' không thuộc bảng mã Base58.");

                value = value * 58 + digit;
            }

            byte[] valueBytes = value.IsZero
                ? Array.Empty<byte>()
                : value.ToByteArray(isUnsigned: true, isBigEndian: true);

            byte[] fullBytes = new byte[leadingOnes + valueBytes.Length];
            Array.Copy(valueBytes, 0, fullBytes, leadingOnes, valueBytes.Length);

            if (fullBytes.Length < 5)
                throw new FormatException("Địa chỉ Base58Check quá ngắn.");

            int payloadLength = fullBytes.Length - 4;
            byte[] payload = new byte[payloadLength];
            byte[] checksum = new byte[4];
            Array.Copy(fullBytes, 0, payload, 0, payloadLength);
            Array.Copy(fullBytes, payloadLength, checksum, 0, 4);

            byte[] expectedHash = SHA256.HashData(SHA256.HashData(payload));
            for (int i = 0; i < 4; i++)
            {
                if (checksum[i] != expectedHash[i])
                    throw new FormatException("Checksum Base58Check không hợp lệ.");
            }

            return payload;
        }

        /// <summary>
        /// Kiểm tra địa chỉ Bitcoin P2PKH có hợp lệ về độ dài, bảng chữ cái Base58 và checksum hay không.
        /// </summary>
        public static bool IsValidAddress(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            if (address.Length < 26 || address.Length > 35)
                return false;

            try
            {
                byte[] payload = Base58CheckDecode(address);
                return payload.Length == 21 && payload[0] == 0x00;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Thuật toán băm RIPEMD-160 chuẩn (ISO/IEC 10118-3)

        public static byte[] ComputeRipemd160(byte[] message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            // Đệm dữ liệu theo chuẩn Merkle-Damgård (Little-Endian length)
            long bitLength = (long)message.Length * 8;
            int padZeroBytes = (55 - (message.Length % 64) + 64) % 64;
            int totalLength = message.Length + 1 + padZeroBytes + 8;

            byte[] padded = new byte[totalLength];
            Array.Copy(message, 0, padded, 0, message.Length);
            padded[message.Length] = 0x80;

            for (int i = 0; i < 8; i++)
            {
                padded[totalLength - 8 + i] = (byte)((bitLength >> (8 * i)) & 0xFF);
            }

            uint h0 = 0x67452301U;
            uint h1 = 0xEFCDAB89U;
            uint h2 = 0x98BADCFEU;
            uint h3 = 0x10325476U;
            uint h4 = 0xC3D2E1F0U;

            int[] rl = [
                0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15,
                7, 4, 13, 1, 10, 6, 15, 3, 12, 0, 9, 5, 2, 14, 11, 8,
                3, 10, 14, 4, 9, 15, 8, 1, 2, 7, 0, 6, 13, 11, 5, 12,
                1, 9, 11, 10, 0, 8, 12, 4, 13, 3, 7, 15, 14, 5, 6, 2,
                4, 0, 5, 9, 7, 12, 2, 10, 14, 1, 3, 8, 11, 6, 15, 13
            ];

            int[] rr = [
                5, 14, 7, 0, 9, 2, 11, 4, 13, 6, 15, 8, 1, 10, 3, 12,
                6, 11, 3, 7, 0, 13, 5, 10, 14, 15, 8, 12, 4, 9, 1, 2,
                15, 5, 1, 3, 7, 14, 6, 9, 11, 8, 12, 2, 10, 0, 4, 13,
                8, 6, 4, 1, 3, 11, 15, 0, 5, 12, 2, 13, 9, 7, 10, 14,
                12, 15, 10, 4, 1, 5, 8, 7, 6, 2, 13, 14, 0, 3, 9, 11
            ];

            int[] sl = [
                11, 14, 15, 12, 5, 8, 7, 9, 11, 13, 14, 15, 6, 7, 9, 8,
                7, 6, 8, 13, 11, 9, 7, 15, 7, 12, 15, 9, 11, 7, 13, 12,
                11, 13, 6, 7, 14, 9, 13, 15, 14, 8, 13, 6, 5, 12, 7, 5,
                11, 12, 14, 15, 14, 15, 9, 8, 9, 14, 5, 6, 8, 6, 5, 12,
                9, 15, 5, 11, 6, 8, 13, 12, 5, 12, 13, 14, 11, 8, 5, 6
            ];

            int[] sr = [
                8, 9, 9, 11, 13, 15, 15, 5, 7, 7, 8, 11, 14, 14, 12, 6,
                9, 13, 15, 7, 12, 8, 9, 11, 7, 7, 12, 7, 6, 15, 13, 11,
                9, 7, 15, 11, 8, 6, 6, 14, 12, 13, 5, 14, 13, 13, 7, 5,
                15, 5, 8, 11, 14, 14, 6, 14, 6, 9, 12, 9, 12, 5, 15, 8,
                8, 5, 12, 9, 12, 5, 14, 6, 8, 13, 6, 5, 15, 13, 11, 11
            ];

            uint[] x = new uint[16];

            for (int offset = 0; offset < padded.Length; offset += 64)
            {
                for (int i = 0; i < 16; i++)
                {
                    int idx = offset + i * 4;
                    x[i] = (uint)(padded[idx]
                        | (padded[idx + 1] << 8)
                        | (padded[idx + 2] << 16)
                        | (padded[idx + 3] << 24));
                }

                uint al = h0, bl = h1, cl = h2, dl = h3, el = h4;
                uint ar = h0, br = h1, cr = h2, dr = h3, er = h4;

                for (int j = 0; j < 80; j++)
                {
                    uint fl, kl, fr, kr;
                    if (j < 16)
                    {
                        fl = bl ^ cl ^ dl;
                        kl = 0x00000000U;
                        fr = br ^ (cr | ~dr);
                        kr = 0x50A28BE6U;
                    }
                    else if (j < 32)
                    {
                        fl = (bl & cl) | (~bl & dl);
                        kl = 0x5A827999U;
                        fr = (br & dr) | (cr & ~dr);
                        kr = 0x5C4DD124U;
                    }
                    else if (j < 48)
                    {
                        fl = (bl | ~cl) ^ dl;
                        kl = 0x6ED9EBA1U;
                        fr = (br | ~cr) ^ dr;
                        kr = 0x6D703EF3U;
                    }
                    else if (j < 64)
                    {
                        fl = (bl & dl) | (cl & ~dl);
                        kl = 0x8F1BBCDCU;
                        fr = (br & cr) | (~br & dr);
                        kr = 0x7A6D76E9U;
                    }
                    else
                    {
                        fl = bl ^ (cl | ~dl);
                        kl = 0xA953FD4EU;
                        fr = br ^ cr ^ dr;
                        kr = 0x00000000U;
                    }

                    uint tl = BitOperations.RotateLeft(al + fl + x[rl[j]] + kl, sl[j]) + el;
                    al = el;
                    el = dl;
                    dl = BitOperations.RotateLeft(cl, 10);
                    cl = bl;
                    bl = tl;

                    uint tr = BitOperations.RotateLeft(ar + fr + x[rr[j]] + kr, sr[j]) + er;
                    ar = er;
                    er = dr;
                    dr = BitOperations.RotateLeft(cr, 10);
                    cr = br;
                    br = tr;
                }

                uint t = h1 + cl + dr;
                h1 = h2 + dl + er;
                h2 = h3 + el + ar;
                h3 = h4 + al + br;
                h4 = h0 + bl + cr;
                h0 = t;
            }

            byte[] result = new byte[20];
            uint[] hs = [h0, h1, h2, h3, h4];
            for (int i = 0; i < 5; i++)
            {
                result[i * 4] = (byte)(hs[i] & 0xFF);
                result[i * 4 + 1] = (byte)((hs[i] >> 8) & 0xFF);
                result[i * 4 + 2] = (byte)((hs[i] >> 16) & 0xFF);
                result[i * 4 + 3] = (byte)((hs[i] >> 24) & 0xFF);
            }

            return result;
        }

        #endregion
    }
}
