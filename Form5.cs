
using System;
using System.Drawing;
using System.Windows.Forms;

namespace InformationSecurityTool
{
    public partial class Bitcoin : Form
    {
        private bool isPrivateKeyVisible = true;

        // Lưu màu chữ ban đầu của Private Key
        private Color privateKeyOriginalColor;

        public Bitcoin()
        {
            InitializeComponent();

            privateKeyOriginalColor = rtbPriavteKey.ForeColor;

            // Ban đầu hiện Private Key
            ckbShowHide.Checked = true;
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

            Clipboard.SetText(richTextBox1.Text);

            MessageBox.Show(
                "Public Key copied successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void rtbPriavteKey_TextChanged(object sender, EventArgs e)
        {
        }

        // Sinh Private Key, Public Key và Bitcoin Address
        private void btnGenerateKey_Click(object sender, EventArgs e)
        {
            try
            {
                string privateKey = BitcoinLogic.GeneratePrivateKey();

                string publicKey =
                    BitcoinLogic.DerivePublicKey(privateKey);

                string address =
                    BitcoinLogic.DeriveAddress(publicKey);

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

            Clipboard.SetText(rtbBitAddress.Text);

            MessageBox.Show(
                "Bitcoin Address copied successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
