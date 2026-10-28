using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace InformationSecurityTool
{
    public partial class Bitcoin : Form
    {
        private bool isPrivateKeyVisible = true;
        private bool isGeneratingKey = false;

        // Lưu màu chữ ban đầu của Private Key
        private Color privateKeyOriginalColor;

        public Bitcoin()
        {
            InitializeComponent();

            privateKeyOriginalColor = rtbPriavteKey.ForeColor;

            // Ban đầu hiện Private Key
            ckbShowHide.Checked = true;
        }

        // Sao chép Private Key
        private void btnCopyPrivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbPriavteKey.Text))
            {
                MessageBox.Show(
                    "Vui lòng tạo hoặc nhập Private Key trước khi sao chép.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Clipboard.SetText(rtbPriavteKey.Text.Trim());

            MessageBox.Show(
                "Private Key copied successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Sao chép Public Key
        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show(
                    "Please generate a Public Key first.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Clipboard.SetText(richTextBox1.Text.Trim());

            MessageBox.Show(
                "Public Key copied successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Dẫn xuất Public Key và Address từ Private Key hiện tại
        private void btnDerive_Click(object sender, EventArgs e)
        {
            string privInput = rtbPriavteKey.Text.Trim();

            if (!BitcoinLogic.TryValidatePrivateKey(privInput, out _, out string errorMessage))
            {
                MessageBox.Show(
                    "Khóa bí mật không hợp lệ:\r\n" + errorMessage,
                    "Lỗi định dạng khóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            try
            {
                string publicKey = BitcoinLogic.DerivePublicKey(privInput);
                string address = BitcoinLogic.DeriveAddress(publicKey);

                richTextBox1.Text = publicKey;
                rtbBitAddress.Text = address;

                MessageBox.Show(
                    "Đã dẫn xuất Public Key và Bitcoin Address thành công!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể dẫn xuất khóa:\r\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void rtbPriavteKey_TextChanged(object sender, EventArgs e)
        {
            if (isGeneratingKey)
                return;

            string privInput = rtbPriavteKey.Text.Trim();
            if (BitcoinLogic.TryValidatePrivateKey(privInput, out _, out _))
            {
                try
                {
                    string pub = BitcoinLogic.DerivePublicKey(privInput);
                    string addr = BitcoinLogic.DeriveAddress(pub);
                    richTextBox1.Text = pub;
                    rtbBitAddress.Text = addr;
                }
                catch
                {
                }
            }
        }

        // Sinh Private Key, Public Key và Bitcoin Address
        private void btnGenerateKey_Click(object sender, EventArgs e)
        {
            try
            {
                isGeneratingKey = true;
                string privateKey = BitcoinLogic.GeneratePrivateKey();
                string publicKey = BitcoinLogic.DerivePublicKey(privateKey);
                string address = BitcoinLogic.DeriveAddress(publicKey);

                rtbPriavteKey.Text = privateKey;
                richTextBox1.Text = publicKey;
                rtbBitAddress.Text = address;

                // Áp dụng trạng thái Show/Hide hiện tại
                ApplyPrivateKeyVisibility();

                MessageBox.Show(
                    "Key generation completed!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error generating keys: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                isGeneratingKey = false;
            }
        }

        // Xuất thông tin ví ra file JSON
        private void btnDownloadJson_Click(object sender, EventArgs e)
        {
            string priv = rtbPriavteKey.Text.Trim();
            string pub = richTextBox1.Text.Trim();
            string addr = rtbBitAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(priv) || string.IsNullOrWhiteSpace(pub) || string.IsNullOrWhiteSpace(addr))
            {
                MessageBox.Show(
                    "Vui lòng tạo hoặc dẫn xuất đầy đủ khóa trước khi tải JSON.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using SaveFileDialog saveDialog = new SaveFileDialog
            {
                Title = "Save Bitcoin Wallet JSON",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = "json",
                FileName = "bitcoin_wallet.json",
                AddExtension = true
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                var walletObj = new
                {
                    privateKey = priv,
                    publicKey = pub,
                    address = addr
                };

                string json = JsonSerializer.Serialize(
                    walletObj,
                    new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(saveDialog.FileName, json, Encoding.UTF8);

                MessageBox.Show(
                    "Đã lưu thông tin ví ra file JSON thành công!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Xóa trắng cả 3 ô
        private void btnClear_Click(object sender, EventArgs e)
        {
            isGeneratingKey = true;
            try
            {
                rtbPriavteKey.Clear();
                richTextBox1.Clear();
                rtbBitAddress.Clear();
            }
            finally
            {
                isGeneratingKey = false;
            }
        }

        // Hiện hoặc ẩn Private Key
        private void ckbShowHide_CheckedChanged(
            object sender, EventArgs e)
        {
            isPrivateKeyVisible = ckbShowHide.Checked;

            ApplyPrivateKeyVisibility();
        }

        // Thay đổi màu chữ để mô phỏng chức năng ẩn
        private void ApplyPrivateKeyVisibility()
        {
            if (isPrivateKeyVisible)
            {
                rtbPriavteKey.ForeColor = privateKeyOriginalColor;
            }
            else
            {
                rtbPriavteKey.ForeColor =
                    rtbPriavteKey.BackColor;
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void rtbBitAddress_TextChanged(object sender, EventArgs e)
        {
        }

        // Sao chép Bitcoin Address
        private void btnCopyAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbBitAddress.Text))
            {
                MessageBox.Show(
                    "Please generate a Bitcoin Address first.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Clipboard.SetText(rtbBitAddress.Text.Trim());

            MessageBox.Show(
                "Bitcoin Address copied successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
