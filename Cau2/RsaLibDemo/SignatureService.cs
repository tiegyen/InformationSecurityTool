using System;
using System.Security.Cryptography;
using System.Text;

namespace RsaLibDemo
{
    /// <summary>
    /// Lớp cung cấp dịch vụ Chữ ký số và Xác nhận bản quyền (Digital Signature).
    /// 
    /// NGUYÊN TẮC CHỮ KÝ SỐ RSA:
    /// - Khi Alice muốn ký văn bản để khẳng định quyền tác giả / tính toàn vẹn, Alice PHẢI dùng KHÓA BÍ MẬT (Private Key) của Alice.
    ///   Lý do: Khóa bí mật chỉ duy nhất Alice nắm giữ, không một ai khác có thể giả mạo được chữ ký này.
    ///   Bất kỳ thay đổi nào trên văn bản hay dùng khóa khác để ký đều sẽ làm sai lệch chữ ký.
    /// 
    /// - Bất kỳ ai (Bob hay bên thứ ba) muốn kiểm tra chữ ký PHẢI dùng KHÓA CÔNG KHAI (Public Key) của Alice.
    ///   Lý do: Khóa công khai của Alice được công bố rộng rãi để mọi người xác thực nguồn gốc văn bản đúng là do Alice tạo ra
    ///   và nội dung không bị sửa đổi trên đường truyền (tính toàn vẹn và chống chối bỏ).
    /// </summary>
    public static class SignatureService
    {
        /// <summary>
        /// Alice ký văn bản plain text bằng KHÓA BÍ MẬT (Private Key) của Alice.
        /// Sử dụng thuật toán băm SHA256 kết hợp cơ chế padding an toàn RSASignaturePadding.Pss.
        /// </summary>
        /// <param name="plainText">Nội dung văn bản cần ký</param>
        /// <param name="alicePrivateKey">Khóa bí mật của Alice (chỉ Alice có)</param>
        /// <returns>Chữ ký số biểu diễn dưới dạng chuỗi Base64</returns>
        public static string SignByAlice(string plainText, RSA alicePrivateKey)
        {
            if (alicePrivateKey == null)
                throw new ArgumentNullException(nameof(alicePrivateKey), "Cần khóa bí mật của Alice để tạo chữ ký.");

            byte[] dataBytes = Encoding.UTF8.GetBytes(plainText ?? string.Empty);

            // DÙNG KHÓA BÍ MẬT CỦA ALICE ĐỂ KÝ DỮ LIỆU
            // Sử dụng hàm băm SHA256 và cơ chế padding PSS hiện đại
            byte[] signatureBytes = alicePrivateKey.SignData(
                dataBytes,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pss);

            // Chuyển chữ ký số ra chuỗi Base64 để dễ dàng lưu trữ và truyền tải
            return Convert.ToBase64String(signatureBytes);
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của chữ ký số bằng KHÓA CÔNG KHAI (Public Key) của Alice.
        /// </summary>
        /// <param name="plainText">Nội dung văn bản cần xác minh</param>
        /// <param name="signatureBase64">Chữ ký số dạng Base64</param>
        /// <param name="alicePublicKey">Khóa công khai của Alice (công khai cho mọi người)</param>
        /// <returns>true nếu chữ ký hợp lệ (đúng người ký và văn bản nguyên vẹn), false nếu không hợp lệ</returns>
        public static bool VerifyByAlicePublicKey(string plainText, string signatureBase64, RSA alicePublicKey)
        {
            if (alicePublicKey == null)
                throw new ArgumentNullException(nameof(alicePublicKey), "Cần khóa công khai của Alice để xác thực chữ ký.");

            if (string.IsNullOrWhiteSpace(signatureBase64))
                return false;

            try
            {
                byte[] dataBytes = Encoding.UTF8.GetBytes(plainText ?? string.Empty);
                byte[] signatureBytes = Convert.FromBase64String(signatureBase64.Trim());

                // DÙNG KHÓA CÔNG KHAI CỦA ALICE ĐỂ XÁC THỰC
                // Kiểm tra xem chữ ký này có đúng do Private Key của Alice tạo ra trên nội dung dataBytes hay không
                return alicePublicKey.VerifyData(
                    dataBytes,
                    signatureBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);
            }
            catch (Exception)
            {
                // Bất kỳ lỗi parse Base64 hay lỗi định dạng dữ liệu đều kết luận chữ ký không hợp lệ
                return false;
            }
        }
    }
}
