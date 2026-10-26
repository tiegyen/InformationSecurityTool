using InformationSecurityTool.AES;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
namespace InformationSecurityTool
{
    public partial class AesTestUI : Form
    {
        public AesTestUI()
        {
            InitializeComponent();
        }

        private void btnBrowseInput_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "All Files (*.*)|*.*|Encrypted Files (*.enc)|*.enc";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtInputPath.Text = openFileDialog1.FileName;

                if (openFileDialog1.FileName.EndsWith(".enc"))
                {
                    txtOutputPath.Text = openFileDialog1.FileName.Substring(0, openFileDialog1.FileName.Length - 4);

                }
                else
                {
                    txtOutputPath.Text = openFileDialog1.FileName + ".enc";
                }
            }

        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "All Files (*.*)|*.*|Encrypted Files (*.enc)|*.enc";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtOutputPath.Text = saveFileDialog1.FileName;
            }

        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] keyBytes = ValidateAndGetKey();

                if (keyBytes == null)
                    return;

                string inputPath = txtInputPath.Text.Trim();
                string outputPath = txtOutputPath.Text.Trim();

                AesFileHelper.EncryptFile(inputPath, outputPath, keyBytes);

                MessageBox.Show("File encrypted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Encryption failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {

            try
            {
                byte[] keyBytes = ValidateAndGetKey();
                if (keyBytes == null) return;

                string inputPath = txtInputPath.Text.Trim();
                string outputPath = txtOutputPath.Text.Trim();

                AesFileHelper.DecryptFile(inputPath, outputPath, keyBytes);

                MessageBox.Show("File decrypted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowResultPreview(outputPath);

            }

            catch (Exception ex)
            {
                MessageBox.Show($"Decryption failed : {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private byte[] ValidateAndGetKey()
        {
            string keyText = txtKey.Text;

            if (string.IsNullOrEmpty(keyText))
            {
                MessageBox.Show("Please enter a Secret Key.", "Validate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            byte[] keyBytes = Encoding.UTF8.GetBytes(keyText);

            if (keyBytes.Length != 16 && keyBytes.Length != 24 && keyBytes.Length != 32)
            {
                MessageBox.Show($"Invalid Key length! Current size is {keyBytes.Length} bytes.\nKey must be exactly 16, 24, or 32 characters (bytes) long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return keyBytes;

        }

        private void txtResultPreview_TextChanged(object sender, EventArgs e)
        {

        }

        private void ShowResultPreview(string filePath)
        {

            try
            {
                if (!File.Exists(filePath)) return;

                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".txt" || extension == ".json" || extension == ".xml" || extension == ".log" || extension == ".cs")
                {
                    string content = File.ReadAllText(filePath, Encoding.UTF8);
                    txtResultPreview.Text = content;
                }
                else
                {
                    FileInfo fi = new FileInfo(filePath);
                    txtResultPreview.Text = $"[Binary File Detected: {fi.Extension.ToUpper()}]\n" +
                                            $"File Size: {fi.Length} bytes\n" +
                                            $"Location: {filePath}\n\n" +
                                            $"(Binary files cannot be previewed as plain text. Open directly from disk!)";
                }
            }
            catch (Exception ex)
            {
                txtResultPreview.Text = $"Could not load preview: {ex.Message}";
            }

        }

    }

}

