using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InformationSecurityTool
{
    public partial class RsaForm : Form
    {
        // Biến lưu trữ khóa RSA hiện tại
        private BigInteger currentN = 0;
        private BigInteger currentE = 65537;
        private BigInteger currentD = 0;

        public RsaForm()
        {
            InitializeComponent();
        }

        private void RsaForm_Load(object sender, EventArgs e)
        {
            // Thiết lập giá trị mặc định cho NumericUpDown chọn số bit (nếu có trên form)
            if (cbKeyBits != null)
            {
                cbKeyBits.Items.Clear();
                cbKeyBits.Items.Add("512");
                cbKeyBits.Items.Add("1024");
                cbKeyBits.Items.Add("2048");
                cbKeyBits.SelectedIndex = 1; // Mặc định chọn 1024 
            }
        }


        private void btnGenerateKeys_Click(object sender, EventArgs e)
        {
            try
            {
                // Mặc định 1024 nếu có lỗi gì đó
                int bits = 1024;
                if (cbKeyBits != null && cbKeyBits.SelectedItem != null)
                {
                    int.TryParse(cbKeyBits.SelectedItem.ToString(), out bits);
                }

                // Gọi hàm sinh khóa từ class RsaCustom tự code
                var keyPair = RsaTool.RsaCustom.GenerateKeys(bits);

                currentN = keyPair.N;
                currentE = keyPair.E;
                currentD = keyPair.D;

                // Hiển thị thông tin lên ô TextBox chi tiết
                txtKeyDetails.Text = $"=== RSA KEY PAIR ({bits} bits) ===\r\n\r\n" +
                                     $"[N] Modulus:\r\n{currentN.ToString("X")}\r\n\r\n" +
                                     $"[E] Public Exponent:\r\n{currentE}\r\n\r\n" +
                                     $"[D] Private Exponent:\r\n{currentD.ToString("X")}";

                MessageBox.Show($"Sinh cặp khóa RSA {bits} bits thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sinh khóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseInput_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file cần mã hóa";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtInputFile1.Text = ofd.FileName;
                }
            }
        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu file bản mã";
                sfd.Filter = "Encrypted Files (*.enc)|*.enc|All Files (*.*)|*.*"; 
                sfd.DefaultExt = "enc"; 
                sfd.AddExtension = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    txtOutputFile.Text = sfd.FileName;
                }
            }
        }

        private void btnEncryptFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentN == 0)
                {
                    MessageBox.Show("Vui lòng bấm 'Generate Key Pair' trước khi mã hóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtInputFile1.Text) || string.IsNullOrWhiteSpace(txtOutputFile.Text))
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ file nguồn và file đích!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RsaTool.RsaCustom.EncryptFile(txtInputFile1.Text, txtOutputFile.Text, currentN, currentE);
                MessageBox.Show("Mã hóa file thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mã hóa file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseEncrypted_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file bản mã cần giải mã";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtEncryptedFile.Text = ofd.FileName;
                }
            }
        }

        private void btnBrowseDecrypted_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu file phục hồi sau giải mã";
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"; // Lọc sẵn file txt
                sfd.DefaultExt = "txt"; // Tự động thêm đuôi .txt
                sfd.AddExtension = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    txtDecryptedFile.Text = sfd.FileName;
                }
            }
        }

        private void btnDecryptFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentN == 0 || currentD == 0)
                {
                    MessageBox.Show("Chưa có khóa bí mật (Private Key) để giải mã!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEncryptedFile.Text) || string.IsNullOrWhiteSpace(txtDecryptedFile.Text))
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ file mã hóa và file đích!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RsaTool.RsaCustom.DecryptFile(txtEncryptedFile.Text, txtDecryptedFile.Text, currentN, currentD);
                MessageBox.Show("Giải mã file thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi giải mã file (Kiểm tra lại khóa): " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}