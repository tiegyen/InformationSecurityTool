using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RsaLibDemo
{
    internal class Program
    {
        // Các đường dẫn file PEM
        private const string AlicePublicPem = "alice_public.pem";
        private const string AlicePrivatePem = "alice_private.pem";
        private const string BobPublicPem = "bob_public.pem";
        private const string BobPrivatePem = "bob_private.pem";

        // Biến lưu trữ tạm thời bản mã và chữ ký để tiện thử nghiệm giữa các menu
        private static string _lastCipherText = string.Empty;
        private static string _lastSignedText = string.Empty;
        private static string _lastSignature = string.Empty;

        static void Main(string[] args)
        {
            // Thiết lập console hiển thị tiếng Việt UTF-8
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n==================================================================");
                Console.WriteLine("    HỆ THỐNG RSA ALICE & BOB (.NET System.Security.Cryptography)  ");
                Console.WriteLine("==================================================================");
                Console.WriteLine("1. Tạo khóa cho Alice và Bob (lưu file PEM)");
                Console.WriteLine("2. Alice mã hóa văn bản gửi Bob (dùng Bob Public Key)");
                Console.WriteLine("3. Bob giải mã (dùng Bob Private Key)");
                Console.WriteLine("4. Alice ký văn bản (dùng Alice Private Key)");
                Console.WriteLine("5. Xác nhận chữ ký (dùng Alice Public Key)");
                Console.WriteLine("6. Chạy demo tự động toàn bộ kịch bản");
                Console.WriteLine("0. Thoát");
                Console.WriteLine("------------------------------------------------------------------");
                Console.Write("Chọn chức năng (0-6): ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        HandleGenerateKeys();
                        break;
                    case "2":
                        HandleEncrypt();
                        break;
                    case "3":
                        HandleDecrypt();
                        break;
                    case "4":
                        HandleSign();
                        break;
                    case "5":
                        HandleVerify();
                        break;
                    case "6":
                        RunFullAutomatedDemo();
                        break;
                    case "0":
                        Console.WriteLine("Tạm biệt!");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng chọn từ 0 đến 6.");
                        break;
                }
            }
        }

        #region Xử lý từng chức năng của Menu

        /// <summary>
        /// Chức năng 1: Tạo cặp khóa 2048 bit cho Alice và Bob rồi lưu vào file PEM.
        /// </summary>
        private static void HandleGenerateKeys()
        {
            try
            {
                Console.WriteLine(">> Đang sinh 2 cặp khóa RSA 2048-bit cho Alice và Bob...");
                KeyManager.GenerateAliceAndBobKeys();

                Console.WriteLine("[+] Đã tạo và lưu thành công 4 file PEM:");
                Console.WriteLine($"    - Khóa công khai Alice: {AlicePublicPem}");
                Console.WriteLine($"    - Khóa bí mật Alice:    {AlicePrivatePem}");
                Console.WriteLine($"    - Khóa công khai Bob:   {BobPublicPem}");
                Console.WriteLine($"    - Khóa bí mật Bob:      {BobPrivatePem}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi khi sinh khóa: {ex.Message}");
            }
        }

        /// <summary>
        /// Chức năng 2: Alice mã hóa văn bản gửi cho Bob bằng Bob Public Key.
        /// </summary>
        private static void HandleEncrypt()
        {
            if (!File.Exists(BobPublicPem))
            {
                Console.WriteLine($"[!] Chưa có file khóa công khai của Bob ({BobPublicPem}). Vui lòng chọn chức năng 1 để tạo khóa trước.");
                return;
            }

            Console.Write("Nhập văn bản cần gửi (hỗ trợ tiếng Việt có dấu): ");
            string? text = Console.ReadLine();
            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("[!] Văn bản nhập vào không được để trống.");
                return;
            }

            try
            {
                // Alice dùng KHÓA CÔNG KHAI CỦA BOB để mã hóa
                using RSA bobPubKey = KeyManager.LoadKeyFromPem(BobPublicPem);
                string cipherBase64 = ConfidentialityService.EncryptForBob(text, bobPubKey);

                _lastCipherText = cipherBase64;

                Console.WriteLine("\n[+] ĐÃ MÃ HÓA THÀNH CÔNG (bằng Bob Public Key, OAEP-SHA256):");
                Console.WriteLine($"    Bản mã Base64:\n{cipherBase64}");
                Console.WriteLine("    (Đã tự động lưu bản mã này để dùng cho mục 3 - Bob giải mã)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi mã hóa: {ex.Message}");
            }
        }

        /// <summary>
        /// Chức năng 3: Bob giải mã bản mã bằng Bob Private Key.
        /// </summary>
        private static void HandleDecrypt()
        {
            if (!File.Exists(BobPrivatePem))
            {
                Console.WriteLine($"[!] Chưa có file khóa bí mật của Bob ({BobPrivatePem}). Vui lòng chọn chức năng 1 để tạo khóa trước.");
                return;
            }

            Console.WriteLine("Nhập chuỗi bản mã Base64 cần giải mã:");
            if (!string.IsNullOrEmpty(_lastCipherText))
            {
                Console.WriteLine("  (Nhấn Enter trực tiếp để sử dụng bản mã vừa tạo ở chức năng 2)");
            }
            Console.Write("> ");
            string? cipherInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cipherInput))
            {
                cipherInput = _lastCipherText;
            }

            if (string.IsNullOrWhiteSpace(cipherInput))
            {
                Console.WriteLine("[!] Bản mã không được để trống.");
                return;
            }

            try
            {
                // Bob dùng KHÓA BÍ MẬT CỦA CHÍNH MÌNH để giải mã
                using RSA bobPrivKey = KeyManager.LoadKeyFromPem(BobPrivatePem);
                string plainText = ConfidentialityService.DecryptByBob(cipherInput, bobPrivKey);

                Console.WriteLine("\n[+] GIẢI MÃ THÀNH CÔNG (bằng Bob Private Key):");
                Console.WriteLine($"    Nội dung gốc: \"{plainText}\"");
            }
            catch (CryptographicException ex)
            {
                Console.WriteLine($"[!] LỖI GIẢI MÃ: Bản mã không đúng, đã bị sửa đổi hoặc khóa bí mật không khớp! ({ex.Message})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi xử lý giải mã: {ex.Message}");
            }
        }

        /// <summary>
        /// Chức năng 4: Alice ký văn bản bằng Alice Private Key.
        /// </summary>
        private static void HandleSign()
        {
            if (!File.Exists(AlicePrivatePem))
            {
                Console.WriteLine($"[!] Chưa có file khóa bí mật của Alice ({AlicePrivatePem}). Vui lòng chọn chức năng 1 để tạo khóa trước.");
                return;
            }

            Console.Write("Nhập văn bản Alice cần ký: ");
            string? text = Console.ReadLine();
            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("[!] Văn bản không được để trống.");
                return;
            }

            try
            {
                // Alice dùng KHÓA BÍ MẬT CỦA ALICE để ký
                using RSA alicePrivKey = KeyManager.LoadKeyFromPem(AlicePrivatePem);
                string signature = SignatureService.SignByAlice(text, alicePrivKey);

                _lastSignedText = text;
                _lastSignature = signature;

                Console.WriteLine("\n[+] ĐÃ KÝ THÀNH CÔNG (bằng Alice Private Key, PSS-SHA256):");
                Console.WriteLine($"    Chữ ký số Base64:\n{signature}");
                Console.WriteLine("    (Đã tự động lưu chữ ký này để dùng cho mục 5 - Xác nhận chữ ký)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi khi tạo chữ ký số: {ex.Message}");
            }
        }

        /// <summary>
        /// Chức năng 5: Xác nhận chữ ký bằng Alice Public Key.
        /// </summary>
        private static void HandleVerify()
        {
            if (!File.Exists(AlicePublicPem))
            {
                Console.WriteLine($"[!] Chưa có file khóa công khai của Alice ({AlicePublicPem}). Vui lòng chọn chức năng 1 để tạo khóa trước.");
                return;
            }

            Console.WriteLine("Nhập văn bản cần kiểm tra:");
            if (!string.IsNullOrEmpty(_lastSignedText))
            {
                Console.WriteLine($"  (Nhấn Enter trực tiếp để dùng văn bản vừa ký: \"{_lastSignedText}\")");
            }
            Console.Write("> ");
            string? textInput = Console.ReadLine();
            if (string.IsNullOrEmpty(textInput))
            {
                textInput = _lastSignedText;
            }

            Console.WriteLine("Nhập chữ ký Base64:");
            if (!string.IsNullOrEmpty(_lastSignature))
            {
                Console.WriteLine("  (Nhấn Enter trực tiếp để dùng chữ ký vừa tạo ở chức năng 4)");
            }
            Console.Write("> ");
            string? sigInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(sigInput))
            {
                sigInput = _lastSignature;
            }

            if (string.IsNullOrEmpty(textInput) || string.IsNullOrWhiteSpace(sigInput))
            {
                Console.WriteLine("[!] Văn bản và chữ ký không được để trống.");
                return;
            }

            try
            {
                // Dùng KHÓA CÔNG KHAI CỦA ALICE để kiểm tra chữ ký
                using RSA alicePubKey = KeyManager.LoadKeyFromPem(AlicePublicPem);
                bool isValid = SignatureService.VerifyByAlicePublicKey(textInput, sigInput, alicePubKey);

                Console.WriteLine();
                if (isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("=> KẾT QUẢ: HỢP LỆ (Chữ ký chính xác do Alice ký, văn bản toàn vẹn 100%)");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("=> KẾT QUẢ: KHÔNG HỢP LỆ (Chữ ký sai, người ký không phải Alice hoặc văn bản đã bị sửa đổi)");
                }
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi xác thực chữ ký: {ex.Message}");
            }
        }

        #endregion

        #region Kịch bản Demo Tự Động Toàn Bộ

        /// <summary>
        /// Chức năng 6: Chạy demo tự động toàn bộ theo đúng yêu cầu đề bài:
        /// - Tạo khóa cho Alice và Bob.
        /// - Alice mã hóa văn bản dài (> 190 byte) gửi Bob.
        /// - Bob giải mã đúng.
        /// - Alice ký văn bản.
        /// - Xác nhận chữ ký đúng -> HỢP LỆ.
        /// - Sửa 1 ký tự của văn bản rồi xác nhận lại -> KHÔNG HỢP LỆ.
        /// - Thử xác nhận bằng public key của Bob -> KHÔNG HỢP LỆ.
        /// </summary>
        private static void RunFullAutomatedDemo()
        {
            Console.WriteLine("==================================================================");
            Console.WriteLine("            BẮT ĐẦU CHẠY DEMO TỰ ĐỘNG TOÀN BỘ KỊCH BẢN            ");
            Console.WriteLine("==================================================================");

            // BƯỚC 1: TẠO KHÓA
            Console.WriteLine("\n[BƯỚC 1] Tạo 2 cặp khóa RSA 2048-bit và lưu file PEM...");
            KeyManager.GenerateAliceAndBobKeys();
            Console.WriteLine("   -> Đã lưu: alice_public.pem, alice_private.pem, bob_public.pem, bob_private.pem");

            using RSA alicePubKey = KeyManager.LoadKeyFromPem(AlicePublicPem);
            using RSA alicePrivKey = KeyManager.LoadKeyFromPem(AlicePrivatePem);
            using RSA bobPubKey = KeyManager.LoadKeyFromPem(BobPublicPem);
            using RSA bobPrivKey = KeyManager.LoadKeyFromPem(BobPrivatePem);

            // BƯỚC 2: MÃ HÓA BẢO MẬT (Confidentiality)
            Console.WriteLine("\n[BƯỚC 2] Alice chuẩn bị gửi thông điệp mật dài hơn 190 bytes cho Bob...");
            // Văn bản mẫu tiếng Việt dài > 190 bytes để kích hoạt cơ chế chia khối OAEP
            string originalMessage =
                "Gửi anh Bob thân mến!\n" +
                "Đây là thông điệp bảo mật rất quan trọng về đồ án môn An toàn thông tin.\n" +
                "Văn bản này có độ dài lớn hơn giới hạn 190 bytes của chuẩn OAEP SHA-256 (RSA 2048-bit), " +
                "chứa đầy đủ các ký tự tiếng Việt có dấu: Â, Ă, Đ, Ê, Ô, Ơ, Ư, ắ, ằ, ỗ, ợ, ứ. " +
                "Hệ thống sẽ tự động chia khối 190 byte và nối các khối mã hóa lại với nhau.";

            byte[] msgBytes = Encoding.UTF8.GetBytes(originalMessage);
            Console.WriteLine($"   -> Kích thước văn bản gốc: {msgBytes.Length} bytes (vượt giới hạn 190 bytes)");
            Console.WriteLine("   -> Alice dùng PUBLIC KEY của Bob để mã hóa (chỉ Bob có Private Key mới giải mã được).");

            string cipherBase64 = ConfidentialityService.EncryptForBob(originalMessage, bobPubKey);
            Console.WriteLine($"   -> Bản mã Base64 tạo thành (độ dài {cipherBase64.Length} ký tự):\n{cipherBase64[..80]}... (đã rút gọn)");

            // BƯỚC 3: BOB GIẢI MÃ
            Console.WriteLine("\n[BƯỚC 3] Bob nhận bản mã và dùng PRIVATE KEY của Bob để giải mã...");
            string decryptedMessage = ConfidentialityService.DecryptByBob(cipherBase64, bobPrivKey);
            bool isDecryptCorrect = (decryptedMessage == originalMessage);
            Console.WriteLine($"   -> Kết quả so khớp với văn bản gốc: {(isDecryptCorrect ? "TRÙNG KHỚP HOÀN TOÀN" : "KHÔNG TRÙNG KHỚP")}");

            // Thử nghiệm giải mã sai: Alice thử dùng Private Key của chính Alice để giải mã thông điệp gửi cho Bob
            Console.WriteLine("   -> [Kiểm tra an toàn] Thử giải mã bằng Private Key của Alice (không phải của Bob):");
            try
            {
                ConfidentialityService.DecryptByBob(cipherBase64, alicePrivKey);
                Console.WriteLine("   -> LỖI BẤT THƯỜNG: Giải mã được bằng sai khóa!");
            }
            catch (CryptographicException)
            {
                Console.WriteLine("   -> CHÍNH XÁC: Ném lỗi giải mã khi dùng sai khóa bí mật!");
            }

            // BƯỚC 4: CHỮ KÝ SỐ (Digital Signature)
            Console.WriteLine("\n[BƯỚC 4] Alice ký văn bản để khẳng định quyền tác giả...");
            string documentToSign = "Hợp đồng chuyển nhượng quyền tác giả phần mềm RSA - Ký bởi tác giả Alice.";
            Console.WriteLine($"   -> Nội dung văn bản cần ký: \"{documentToSign}\"");
            Console.WriteLine("   -> Alice dùng PRIVATE KEY của Alice để ký (SHA256, PSS padding).");

            string signatureBase64 = SignatureService.SignByAlice(documentToSign, alicePrivKey);
            Console.WriteLine($"   -> Chữ ký số Base64 tạo thành:\n{signatureBase64}");

            // BƯỚC 5: XÁC NHẬN CHỮ KÝ ĐÚNG
            Console.WriteLine("\n[BƯỚC 5] Xác nhận chữ ký số bằng PUBLIC KEY của Alice trên văn bản nguyên vẹn...");
            bool verifyOriginal = SignatureService.VerifyByAlicePublicKey(documentToSign, signatureBase64, alicePubKey);
            Console.Write("   -> Trạng thái kiểm tra: ");
            PrintVerifyStatus(verifyOriginal);

            // BƯỚC 6: SỬA 1 KÝ TỰ CỦA VĂN BẢN VÀ XÁC NHẬN LẠI
            Console.WriteLine("\n[BƯỚC 6] Kẻ xấu can thiệp sửa 1 ký tự trong văn bản và kiểm tra lại chữ ký...");
            string tamperedDocument = "Hợp đồng chuyển nhượng quyền tác giả phần mềm RSA - Ký bởi tác giả Alicx."; // đổi e thành x
            Console.WriteLine($"   -> Văn bản bị sửa đổi: \"{tamperedDocument}\"");
            bool verifyTampered = SignatureService.VerifyByAlicePublicKey(tamperedDocument, signatureBase64, alicePubKey);
            Console.Write("   -> Trạng thái kiểm tra: ");
            PrintVerifyStatus(verifyTampered);

            // BƯỚC 7: THỬ XÁC NHẬN BẰNG PUBLIC KEY CỦA BOB
            Console.WriteLine("\n[BƯỚC 7] Thử xác nhận chữ ký của Alice nhưng dùng nhầm PUBLIC KEY của Bob...");
            bool verifyWithBobKey = SignatureService.VerifyByAlicePublicKey(documentToSign, signatureBase64, bobPubKey);
            Console.Write("   -> Trạng thái kiểm tra: ");
            PrintVerifyStatus(verifyWithBobKey);

            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                    HOÀN TẤT DEMO TỰ ĐỘNG!                       ");
            Console.WriteLine("==================================================================");
        }

        private static void PrintVerifyStatus(bool isValid)
        {
            if (isValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("HỢP LỆ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("KHÔNG HỢP LỆ");
            }
            Console.ResetColor();
        }

        #endregion
    }
}
