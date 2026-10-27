using System;
using System.Text;
using System.Security.Cryptography;
using System.IO; 

namespace InformationSecurityTool.Member03
{
    public class TripleDESAlgorithm
    {
        public static void Encrypt(string inputFilePath, string outputFilePath, string key)
        {
            byte[] plainBytes = File.ReadAllBytes(inputFilePath);

            byte[] keyBytes = Encoding.UTF8.GetBytes(key.PadRight(24, '0').Substring(0, 24));

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = keyBytes;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var encryptor = tdes.CreateEncryptor())
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    File.WriteAllBytes(outputFilePath, cipherBytes);
                }
            }
        }

        public static void Decrypt(string inputFilePath, string outputFilePath, string key)
        {
            byte[] cipherBytes = File.ReadAllBytes(inputFilePath);

            byte[] keyBytes = Encoding.UTF8.GetBytes(key.PadRight(24, '0').Substring(0, 24));

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = keyBytes;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var decryptor = tdes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                    File.WriteAllBytes(outputFilePath, plainBytes);
                }
            }
        }
    }
}