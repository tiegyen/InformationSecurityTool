using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace InformationSecurityTool.Member03
{
    public class TripleDESAlgorithm
    {
        private static byte[] DeriveKey24Bytes(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Khóa 3DES không được rỗng.");
            }

            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(key));
            byte[] keyBytes = new byte[24];
            Array.Copy(hash, 0, keyBytes, 0, 24);

            ReadOnlySpan<byte> k1 = keyBytes.AsSpan(0, 8);
            ReadOnlySpan<byte> k2 = keyBytes.AsSpan(8, 8);
            ReadOnlySpan<byte> k3 = keyBytes.AsSpan(16, 8);

            if (k1.SequenceEqual(k2) || k2.SequenceEqual(k3) || TripleDES.IsWeakKey(keyBytes))
            {
                throw new ArgumentException("Khóa 3DES không hợp lệ (khóa yếu: các khối khóa con K1, K2, K3 trùng nhau).");
            }

            return keyBytes;
        }

        public static string Encrypt(string plainText, string key)
        {
            byte[] keyBytes = DeriveKey24Bytes(key);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = keyBytes;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var encryptor = tdes.CreateEncryptor())
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                    return Convert.ToBase64String(cipherBytes);
                }
            }
        }

        public static string Decrypt(string cipherText, string key)
        {
            byte[] keyBytes = DeriveKey24Bytes(key);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = keyBytes;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var decryptor = tdes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }
    }
}
