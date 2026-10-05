using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSecurityTool.AES
{
    internal class AesFileHelper
    {

        public static void EncryptFile(string inputPath, string outputPath, byte[] key)
        {
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            // 1. Pad data (PKCS7)
            // 2. Chia block 16 bytes và chạy AesCore.EncryptBlock
            // 3. File.WriteAllBytes(outputPath, encryptedBytes);
        }

        // Hàm giải mã file dành cho UI gọi
        public static void DecryptFile(string inputPath, string outputPath, byte[] key)
        {
            byte[] cipherBytes = File.ReadAllBytes(inputPath);
            // 1. Chia block 16 bytes và chạy AesCore.DecryptBlock
            // 2. Unpad data
            // 3. File.WriteAllBytes(outputPath, decryptedBytes);
        }

    }
}
