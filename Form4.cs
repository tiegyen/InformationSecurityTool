
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using InformationSecurityTool.Member03;

namespace InformationSecurityTool
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void rtbInput_TextChanged(object sender, EventArgs e)
        {
        }

        // Chọn file văn bản đầu vào
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Input File";
                openFileDialog.Filter =
                    "Text files (*.txt)|*.txt|All files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtbInput.Text = File.ReadAllText(
                            openFileDialog.FileName,
                            Encoding.UTF8
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Cannot read file: " + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void rtbSecretKey_TextChanged(object sender, EventArgs e)
        {
        }

        // Mã hóa Triple DES
        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            string plainText = rtbInput.Text;
            string key = rtbSecretKey.Text;

            if (string.IsNullOrWhiteSpace(plainText))
            {
                MessageBox.Show("Please enter text or select an input file.");
                return;
            }

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Please enter the secret key.");
                return;
            }

            try
            {
                string cipherText =
                    TripleDESAlgorithm.Encrypt(plainText, key);

                richTextBox1.Text = cipherText;

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Save Encrypted File";
                    saveDialog.Filter = "Text files (*.txt)|*.txt";
                    saveDialog.FileName = "Encrypted.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(
                            saveDialog.FileName,
                            cipherText,
                            Encoding.UTF8
                        );

                        MessageBox.Show(
                            "Encryption successful!\nSaved to:\n" +
                            saveDialog.FileName,
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Encryption failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Giải mã Triple DES
        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            string cipherText = rtbInput.Text.Trim();
            string key = rtbSecretKey.Text;

            if (string.IsNullOrWhiteSpace(cipherText))
            {
                MessageBox.Show(
                    "Please select the encrypted file or enter ciphertext."
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Please enter the secret key.");
                return;
            }

            try
            {
                string plainText =
                    TripleDESAlgorithm.Decrypt(cipherText, key);

                richTextBox1.Text = plainText;

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Save Decrypted File";
                    saveDialog.Filter = "Text files (*.txt)|*.txt";
                    saveDialog.FileName = "Decrypted.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(
                            saveDialog.FileName,
                            plainText,
                            Encoding.UTF8
                        );

                        MessageBox.Show(
                            "Decryption successful!\nSaved to:\n" +
                            saveDialog.FileName,
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Invalid ciphertext. Please select a valid encrypted file.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (CryptographicException)
            {
                MessageBox.Show(
                    "Decryption failed. Check the secret key and ciphertext.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Decryption failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
