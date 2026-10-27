using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InformationSecurityTool.AES;
using InformationSecurityTool.Member03;

namespace InformationSecurityTool
{
    public partial class AesForm : Form
    {
        public AesForm()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút
            //btnBrowse.Click += btnBrowse_Click;
            //btnDecrypt.Click += btnDecrypt_Click;
        }

        // Mã hóa
        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string inputPath = TxtSelectFile.Text;
            string key = txtEncryptionKey.Text;

            string? outputPath = ChooseOutputFile(
                rdoAES.Checked ? "aes" : "txt");

            if (outputPath == null)
                return;

            // Không cho ghi đè file đầu vào
            if (string.Equals(inputPath, outputPath,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Output file must be different from input file.");
                return;
            }

            try
            {
                if (rdoAES.Checked)
                {
                    // AES yêu cầu khóa 16, 24 hoặc 32 byte
                    byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                    if (keyBytes.Length != 16 &&
                        keyBytes.Length != 24 &&
                        keyBytes.Length != 32)
                    {
                        MessageBox.Show(
                            "AES key must be exactly 16, 24, or 32 bytes in UTF-8.");
                        return;
                    }

                    AesFileHelper.EncryptFile(
                        inputPath, outputPath, keyBytes);
                }
                else
                {
                    // DES hiện hỗ trợ nội dung dạng văn bản
                    string plainText = File.ReadAllText(inputPath);
                    string cipherText = DESAlgorithm.Encrypt(
                        plainText, key);

                    File.WriteAllText(outputPath, cipherText);
                }

                string resultText = File.ReadAllText(outputPath);

                richboxResult.Text =
                    "Encryption successful!\r\n" +
                    "Saved to: " + outputPath + "\r\n\r\n" +
                    "Encrypted content:\r\n" + resultText;

                MessageBox.Show("File encrypted successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Encryption failed:\r\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void richboxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void TxtSelectFile_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEncryptionKey_TextChanged(object sender, EventArgs e)
        {

        }

        private void rdoAES_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoDES_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string inputPath = TxtSelectFile.Text;
            string key = txtEncryptionKey.Text;

            string? outputPath = ChooseOutputFile("txt");

            if (outputPath == null)
                return;

            if (string.Equals(inputPath, outputPath,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Output file must be different from input file.");
                return;
            }

            try
            {
                if (rdoAES.Checked)
                {
                    byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                    if (keyBytes.Length != 16 &&
                        keyBytes.Length != 24 &&
                        keyBytes.Length != 32)
                    {
                        MessageBox.Show(
                            "AES key must be exactly 16, 24, or 32 bytes in UTF-8.");
                        return;
                    }

                    AesFileHelper.DecryptFile(
                        inputPath, outputPath, keyBytes);
                }
                else
                {
                    string cipherText = File.ReadAllText(inputPath).Trim();

                    string plainText = DESAlgorithm.Decrypt(
                        cipherText, key);

                    File.WriteAllText(outputPath, plainText);
                }

                richboxResult.Text = "Decryption successful!\r\nSaved to: "
                    + outputPath;

                MessageBox.Show("File decrypted successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Decryption failed. Check the selected file and key.\r\n"
                    + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // Chọn file đầu vào
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Select input file";
            dialog.Filter = "All files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                TxtSelectFile.Text = dialog.FileName;
                richboxResult.Clear();
            }
        }

        // Kiểm tra thông tin trước khi xử lý
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtSelectFile.Text) ||
                !File.Exists(TxtSelectFile.Text))
            {
                MessageBox.Show("Please select a valid input file.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEncryptionKey.Text))
            {
                MessageBox.Show("Please enter an encryption key.");
                txtEncryptionKey.Focus();
                return false;
            }

            if (!rdoAES.Checked && !rdoDES.Checked)
            {
                MessageBox.Show("Please select AES or DES.");
                return false;
            }

            return true;
        }

        // Chọn nơi lưu file kết quả
        private string? ChooseOutputFile(string extension)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Title = "Save output file";
            dialog.Filter = $"Output file (*.{extension})|*.{extension}|All files (*.*)|*.*";
            dialog.DefaultExt = extension;
            dialog.AddExtension = true;

            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.FileName;

            return null;
        }
    }
}
