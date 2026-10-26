using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InformationSecurityTool
{
    public partial class DesTripleDesForm : Form
    {
        public DesTripleDesForm()
        {
            InitializeComponent();
        }

        private void DesTripleDesForm_Load(object sender, EventArgs e)
        {
            cbAlgorithm.Items.Clear();
            cbAlgorithm.Items.Add("DES");
            cbAlgorithm.Items.Add("TripleDES");


            cbAlgorithm.SelectedIndex = 0;
        }

        private void cbAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string plainText = txtPlaintext1.Text;
                string key = txtKey.Text;
                string selectedAlgo = cbAlgorithm.SelectedItem?.ToString();
                string result = "";

                if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Plaintext và Key!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedAlgo == "DES")
                {
                    result = InformationSecurityTool.Member03.DESAlgorithm.Encrypt(plainText, key);
                }
                else if (selectedAlgo == "TripleDES")
                {
                    result = InformationSecurityTool.Member03.TripleDESAlgorithm.Encrypt(plainText, key);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn thuật toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mã hóa: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string cipherText = txtPlaintext1.Text; 
                string key = txtKey.Text;
                string selectedAlgo = cbAlgorithm.SelectedItem?.ToString();
                string result = "";

                if (string.IsNullOrEmpty(cipherText) || string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Vui lòng nhập Ciphertext và Key cần giải mã!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedAlgo == "DES")
                {
                    result = InformationSecurityTool.Member03.DESAlgorithm.Decrypt(cipherText, key);
                }
                else if (selectedAlgo == "TripleDES")
                {
                    result = InformationSecurityTool.Member03.TripleDESAlgorithm.Decrypt(cipherText, key);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn thuật toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi giải mã (Kiểm tra lại Key hoặc định dạng Base64): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DesTripleDesForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
