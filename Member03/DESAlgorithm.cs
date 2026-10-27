using System;
using System.Text;
using System.Security.Cryptography;
using System.IO; 

namespace InformationSecurityTool.Member03
{
    public class DESAlgorithm
    {
        public static void Encrypt(string inputFilePath, string outputFilePath, string key)
        {
            if (string.IsNullOrEmpty(key) || key.Length < 8)
            {
                throw new ArgumentException("Khóa DES phải có ít nhất 8 ký tự.");
            }

            byte[] plainBytes = File.ReadAllBytes(inputFilePath);
            byte[] keyBytes = Encoding.UTF8.GetBytes(key.Substring(0, 8));

            using (var des = DES.Create())
            {
                des.Key = keyBytes;
                des.Mode = CipherMode.ECB;
                des.Padding = PaddingMode.PKCS7;

                using (var encryptor = des.CreateEncryptor())
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    File.WriteAllBytes(outputFilePath, cipherBytes);
                }
            }
        }

        public static void Decrypt(string inputFilePath, string outputFilePath, string key)
        {
            byte[] cipherBytes = File.ReadAllBytes(inputFilePath);

            byte[] keyBytes = Encoding.UTF8.GetBytes(key.Substring(0, 8));

            using (var des = DES.Create())
            {
                des.Key = keyBytes;
                des.Mode = CipherMode.ECB;
                des.Padding = PaddingMode.PKCS7;

                using (var decryptor = des.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                    File.WriteAllBytes(outputFilePath, plainBytes);
                }
            }
        }
    }
}