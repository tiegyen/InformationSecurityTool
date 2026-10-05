using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSecurityTool.AES
{
    internal class AesCipher
    {
        private readonly byte[] key;

        public AesCipher(byte[] key)
        {
            if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                throw new ArgumentException("Key must have the length of 128, 192, or 256 bits (16, 24, 32 bytes)!");

            this.key = key;
        }

        //padding handling

        public static byte[] PadPKCS7(byte[] input)
        {
            int blockSize = 16;
            int paddingLength = blockSize - (input.Length % blockSize); 
            byte[] padded = new byte[input.Length + paddingLength];

            Array.Copy(input,0,padded,0,input.Length);

            for(int i = input.Length; i < padded.Length; i++)
            {
                padded[i] = (byte)paddingLength;
            }

            return padded;
        }

        public static byte[] UnpadPKCS7(byte[] input)
        {
            if (input.Length == 0 || input.Length % 16 != 0)
                throw new ArgumentException("Data need to Unpad is invalid!");

            int paddingLength = input[input.Length - 1];

            if (paddingLength < 1 || paddingLength > 16)
                throw new FormatException("The length of PKCS7 Padding is invalid!");

            for (int i = input.Length - paddingLength; i < input.Length; i++)
            {
                if (input[i] != paddingLength)
                    throw new FormatException("The data of Padding does not match the format.");
            }

            byte[] unpadded = new byte[input.Length - paddingLength];
            Array.Copy(input, 0, unpadded, 0, unpadded.Length);
            return unpadded;
        }

        //ECB Mode 

        public byte[] EncryptECB(byte[] plaintext)
        {
            byte[] paddedInput = PadPKCS7(plaintext);
            var (expandedKeys, _) = AesCore.KeyExpansion(key);
            byte[] cipherText = new byte[paddedInput.Length]; 

            for (int i = 0; i < paddedInput.Length; i += 16)
            {
                byte[] block = new byte[16];
                Array.Copy(paddedInput, i, block, 0, 16);

                byte[] encryptedBlock = AesCore.EncryptBlock(block, expandedKeys);
                Array.Copy(encryptedBlock, 0, cipherText, i, 16);
            }

            return cipherText;
        }

        public byte[] DecryptECB(byte[] cipherText)
        {
            if (cipherText.Length % 16 != 0)
                throw new ArgumentException("The length of Ciphertext ECB must be a multiple of 16!");

            var (expandedKeys, _) = AesCore.KeyExpansion(key);
            byte[] paddedPlaintext = new byte[cipherText.Length];

            for (int i = 0; i < cipherText.Length; i += 16)
            {
                byte[] block = new byte[16];
                Array.Copy(cipherText, i, block, 0, 16);

                byte[] decryptedBlock = AesCore.DecryptBlock(block, expandedKeys);
                Array.Copy(decryptedBlock, 0, paddedPlaintext, i, 16);
            }

            return UnpadPKCS7(paddedPlaintext);

        }

        //CBC Mode

        public byte[] EncryptCBC(byte[] plainText, byte[] iv)
        {
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must have exactly 16 bytes!");

            byte[] paddedInput = PadPKCS7(plainText);
            var (expandedKeys, _) = AesCore.KeyExpansion(key);
            byte[] cipherText = new byte[paddedInput.Length];
            byte[] previousBlock = (byte[])iv.Clone();

            for (int i = 0; i < paddedInput.Length; i+= 16)
            {
                byte[] block = new byte[16];
                Array.Copy(paddedInput,i,block,0,16);
                for (int j = 0; j < 16; j++)
                {
                    block[j] ^= previousBlock[j];
                }

                byte[] encryptedBlock = AesCore.EncryptBlock(block, expandedKeys);
                Array.Copy(encryptedBlock, 0, cipherText, i, 16);

                previousBlock = encryptedBlock;
            }

            return cipherText;
        }

        public byte[] DecryptCBC(byte[] cipherText, byte[] iv)
        {
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must have exactly 16 bytes!");
            if (cipherText.Length % 16 != 0)
                throw new ArgumentException("The length of Ciphertext CBC must be a multiple of 16!");
            
            var (expandedKeys, _) = AesCore.KeyExpansion(key);
            byte[] paddedPlaintext = new byte[cipherText.Length];
            byte[] previousBlock = (byte[])iv.Clone();

            for (int i = 0; i < cipherText.Length; i+= 16)
            {
                byte[] currentCipherBlock = new byte[16];
                Array.Copy(cipherText, i, currentCipherBlock, 0, 16);
                byte[] decryptedBlock = AesCore.DecryptBlock(currentCipherBlock, expandedKeys);

                for (int j = 0; j < 16; j++)
                {
                    decryptedBlock[j] ^= previousBlock[j];
                }

                Array.Copy(decryptedBlock, 0, paddedPlaintext, i, 16);
                previousBlock = currentCipherBlock;
            }

            return UnpadPKCS7(paddedPlaintext);

        }

    }
}
