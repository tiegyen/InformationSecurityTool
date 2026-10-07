using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RsaLibDemo
{
    /// <summary>
    /// Lớp cung cấp dịch vụ bảo mật (Confidentiality) cho kịch bản Alice gửi thông điệp cho Bob.
    /// 
    /// NGUYÊN TẮC BẢO MẬT RSA:
    /// - Khi Alice muốn gửi thông điệp mật cho Bob, Alice PHẢI dùng KHÓA CÔNG KHAI (Public Key) của Bob để mã hóa.
    ///   Lý do: Khóa công khai của Bob mở cho mọi người, nhưng chỉ duy nhất Bob nắm giữ KHÓA BÍ MẬT (Private Key)
    ///   tương ứng. Do đó, chỉ duy nhất Bob mới có thể giải mã và đọc được văn bản gốc. Kể cả kẻ trung gian
    ///   hay chính Alice sau khi mã hóa cũng không thể giải mã nếu không có Private Key của Bob.
    /// 
    /// - Khi Bob nhận được bản mã, Bob PHẢI dùng KHÓA BÍ MẬT (Private Key) của Bob để giải mã.
    /// </summary>
    public static class ConfidentialityService
    {
        // Với khóa RSA 2048 bit (256 bytes) và cơ chế padding OAEP-SHA256:
        // Kích thước tối đa của 1 khối bản rõ = KeyBytes - 2 * HashBytes - 2 = 256 - 2 * 32 - 2 = 190 bytes.
        public const int MaxPlainChunkSize = 190;

        // Mỗi khối sau khi mã hóa bằng RSA 2048 bit luôn dài đúng 256 bytes.
        public const int CipherChunkSize = 256;

        /// <summary>
        /// Alice mã hóa văn bản plain text gửi cho Bob bằng KHÓA CÔNG KHAI (Public Key) của Bob.
        /// Tự động chia khối 190 byte nếu dữ liệu dài hơn giới hạn của OAEP-SHA256.
        /// </summary>
        /// <param name="plainText">Văn bản cần mã hóa (hỗ trợ UTF-8 tiếng Việt có dấu)</param>
        /// <param name="bobPublicKey">Khóa công khai của Bob (người nhận)</param>
        /// <returns>Chuỗi bản mã dạng Base64 (các khối ciphertext 256 bytes nối nhau)</returns>
        public static string EncryptForBob(string plainText, RSA bobPublicKey)
        {
            if (bobPublicKey == null)
                throw new ArgumentNullException(nameof(bobPublicKey), "Cần khóa công khai của Bob để mã hóa.");

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText ?? string.Empty);

            // Trường hợp văn bản rỗng
            if (plainBytes.Length == 0)
            {
                byte[] emptyCipher = bobPublicKey.Encrypt(Array.Empty<byte>(), RSAEncryptionPadding.OaepSHA256);
                return Convert.ToBase64String(emptyCipher);
            }

            using var memoryStream = new MemoryStream();
            int offset = 0;

            // Duyệt chia khối 190 byte
            while (offset < plainBytes.Length)
            {
                int chunkSize = Math.Min(MaxPlainChunkSize, plainBytes.Length - offset);
                byte[] chunk = new byte[chunkSize];
                Array.Copy(plainBytes, offset, chunk, 0, chunkSize);

                // DÙNG KHÓA CÔNG KHAI CỦA BOB ĐỂ MÃ HÓA
                // Padding chuẩn an toàn: OAEP-SHA256
                byte[] cipherChunk = bobPublicKey.Encrypt(chunk, RSAEncryptionPadding.OaepSHA256);

                // Ghi khối mã hóa (256 bytes) vào luồng kết quả
                memoryStream.Write(cipherChunk, 0, cipherChunk.Length);

                offset += chunkSize;
            }

            // Xuất toàn bộ các khối bản mã nối nhau sang dạng chuỗi Base64
            return Convert.ToBase64String(memoryStream.ToArray());
        }

        /// <summary>
        /// Bob giải mã bản mã nhận được bằng KHÓA BÍ MẬT (Private Key) của Bob.
        /// Đọc từng khối 256 byte, giải mã và ghép lại thành văn bản ban đầu.
        /// </summary>
        /// <param name="cipherBase64">Chuỗi bản mã Base64</param>
        /// <param name="bobPrivateKey">Khóa bí mật của Bob (chỉ Bob có)</param>
        /// <returns>Văn bản gốc ban đầu (UTF-8 tiếng Việt)</returns>
        public static string DecryptByBob(string cipherBase64, RSA bobPrivateKey)
        {
            if (bobPrivateKey == null)
                throw new ArgumentNullException(nameof(bobPrivateKey), "Cần khóa bí mật của Bob để giải mã.");

            if (string.IsNullOrWhiteSpace(cipherBase64))
                throw new ArgumentException("Bản mã không được để trống.", nameof(cipherBase64));

            byte[] cipherBytes;
            try
            {
                cipherBytes = Convert.FromBase64String(cipherBase64.Trim());
            }
            catch (FormatException ex)
            {
                throw new CryptographicException("Chuỗi bản mã không phải là định dạng Base64 hợp lệ.", ex);
            }

            if (cipherBytes.Length == 0 || cipherBytes.Length % CipherChunkSize != 0)
            {
                throw new CryptographicException(
                    $"Kích thước dữ liệu bản mã không hợp lệ ({cipherBytes.Length} bytes). " +
                    $"Độ dài phải là bội số của kích thước khối RSA 2048-bit ({CipherChunkSize} bytes).");
            }

            using var memoryStream = new MemoryStream();
            int offset = 0;

            // Đọc và giải mã từng khối 256 bytes
            while (offset < cipherBytes.Length)
            {
                byte[] cipherChunk = new byte[CipherChunkSize];
                Array.Copy(cipherBytes, offset, cipherChunk, 0, CipherChunkSize);

                // DÙNG KHÓA BÍ MẬT CỦA BOB ĐỂ GIẢI MÃ
                // Bắt buộc dùng đúng padding OAEP-SHA256 như lúc mã hóa
                byte[] plainChunk = bobPrivateKey.Decrypt(cipherChunk, RSAEncryptionPadding.OaepSHA256);

                memoryStream.Write(plainChunk, 0, plainChunk.Length);
                offset += CipherChunkSize;
            }

            // Chuyển mảng byte đã ghép hoàn chỉnh về chuỗi UTF-8 tiếng Việt
            return Encoding.UTF8.GetString(memoryStream.ToArray());
        }
    }
}
