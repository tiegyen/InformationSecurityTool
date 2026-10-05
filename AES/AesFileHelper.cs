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
            
        }

        
        public static void DecryptFile(string inputPath, string outputPath, byte[] key)
        {
            byte[] cipherBytes = File.ReadAllBytes(inputPath);
           
        }

    }
}
