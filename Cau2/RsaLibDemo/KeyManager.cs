using System;
using System.IO;
using System.Security.Cryptography;

namespace RsaLibDemo
{
    /// <summary>
    /// Lớp quản lý sinh khóa và lưu/nạp khóa định dạng PEM chuẩn theo yêu cầu câu a.
    /// </summary>
    public static class KeyManager
    {
        /// <summary>
        /// Sinh cặp khóa RSA mới với kích thước chỉ định (mặc định 2048 bit).
        /// </summary>
        public static RSA GenerateKeyPair(int keySize = 2048)
        {
            return RSA.Create(keySize);
        }

        /// <summary>
        /// Xuất khóa công khai ra file định dạng PEM (PKCS#1: -----BEGIN RSA PUBLIC KEY-----).
        /// </summary>
        public static void SavePublicKeyToPem(RSA rsa, string filePath)
        {
            string pem = rsa.ExportRSAPublicKeyPem();
            File.WriteAllText(filePath, pem);
        }

        /// <summary>
        /// Xuất khóa bí mật ra file định dạng PEM (PKCS#1: -----BEGIN RSA PRIVATE KEY-----).
        /// </summary>
        public static void SavePrivateKeyToPem(RSA rsa, string filePath)
        {
            string pem = rsa.ExportRSAPrivateKeyPem();
            File.WriteAllText(filePath, pem);
        }

        /// <summary>
        /// Lưu cả cặp khóa ra 2 file PEM tương ứng.
        /// </summary>
        public static void SaveKeyPairToPem(RSA rsa, string publicPath, string privatePath)
        {
            SavePublicKeyToPem(rsa, publicPath);
            SavePrivateKeyToPem(rsa, privatePath);
        }

        /// <summary>
        /// Nạp khóa (công khai hoặc bí mật) từ file PEM bằng RSA.ImportFromPem có sẵn trong .NET.
        /// </summary>
        public static RSA LoadKeyFromPem(string pemFilePath)
        {
            if (!File.Exists(pemFilePath))
            {
                throw new FileNotFoundException($"Không tìm thấy file PEM: {pemFilePath}");
            }

            string pemContent = File.ReadAllText(pemFilePath);
            RSA rsa = RSA.Create();
            rsa.ImportFromPem(pemContent);
            return rsa;
        }

        /// <summary>
        /// Tạo và lưu 2 cặp khóa cho Alice và Bob vào thư mục hiện tại:
        /// - alice_public.pem, alice_private.pem
        /// - bob_public.pem, bob_private.pem
        /// </summary>
        public static void GenerateAliceAndBobKeys()
        {
            // Tạo cặp khóa 2048 bit cho Alice
            using RSA aliceRsa = GenerateKeyPair(2048);
            SaveKeyPairToPem(aliceRsa, "alice_public.pem", "alice_private.pem");

            // Tạo cặp khóa 2048 bit cho Bob
            using RSA bobRsa = GenerateKeyPair(2048);
            SaveKeyPairToPem(bobRsa, "bob_public.pem", "bob_private.pem");
        }
    }
}
