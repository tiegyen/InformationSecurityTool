using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace InformationSecurityTool.AES
{
    public static class AesFileHelper
    {
        private const int IvLengthBytes = 16;

        private static byte[] GenerateRandomIV()
        {
            byte[] iv = new byte[IvLengthBytes];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            return iv;
        }
        public static void EncryptFile(string inputFilePath, string outputFilePath, byte[] key)
        {
            if (!File.Exists(inputFilePath))
                throw new FileNotFoundException("Input file does not exist.", inputFilePath);

            byte[] iv = GenerateRandomIV();
            byte[] plainTextBytes = File.ReadAllBytes(inputFilePath);

            AesCipher cipher = new AesCipher(key);
            byte[] cipherTextBytes = cipher.EncryptCBC(plainTextBytes, iv);

            using(FileStream fs = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
            {
                fs.Write(iv, 0, iv.Length);
                fs.Write(cipherTextBytes, 0, cipherTextBytes.Length);
            }
            
        }

        public static void DecryptFile(string inputFilePath, string outputFilePath, byte[] key)
        {
            if (!File.Exists(inputFilePath))
                throw new FileNotFoundException("Input file does not exist.", inputFilePath);

            byte[] fileBytes = File.ReadAllBytes(inputFilePath);

            if (fileBytes.Length < IvLengthBytes)
                throw new InvalidDataException("Corrupted or invalid encrypted file format.");

            byte[] iv = new byte[IvLengthBytes];
            Array.Copy(fileBytes, 0, iv, 0, IvLengthBytes);

            int payloadLength = fileBytes.Length - IvLengthBytes;
            byte[] cipherTextBytes = new byte[payloadLength];
            Array.Copy(fileBytes, IvLengthBytes, cipherTextBytes, 0, payloadLength);

            AesCipher cipher = new AesCipher(key);
            byte[] decryptedBytes = cipher.DecryptCBC(cipherTextBytes, iv);

            File.WriteAllBytes(outputFilePath, decryptedBytes);
           
        }

    }
}
