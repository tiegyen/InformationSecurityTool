using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace InformationSecurityTool
{
    public partial class Form3 : Form
    {
        // RSA key pairs are kept in memory while Form3 is open.
        private RSA? aliceRsa;
        private RSA? bobRsa;

        // Keep the original plaintext for signature verification,
        // even after the Encrypt/Decrypt textbox changes.
        private string? signedPlaintext;

        public Form3()
        {
            InitializeComponent();
        }

        // Export public key as Base64
        private string ExportPublicKey(RSA rsa)
        {
            return Convert.ToBase64String(
                rsa.ExportSubjectPublicKeyInfo());
        }

        // Export private key as Base64
        private string ExportPrivateKey(RSA rsa)
        {
            return Convert.ToBase64String(
                rsa.ExportPkcs8PrivateKey());
        }

        // Generate RSA key pairs for Alice and Bob
        private void btnGenerateKey_Click(object sender, EventArgs e)
        {
            try
            {
                btnGenerateKey.Enabled = false;
                rtbVerifyStatus.Text = "Generating RSA keys...";

                aliceRsa?.Dispose();
                bobRsa?.Dispose();

                aliceRsa = RSA.Create();
                aliceRsa.KeySize = 2048;

                bobRsa = RSA.Create();
                bobRsa.KeySize = 2048;

                rtbAlicePublicKey.Text =
                    ExportPublicKey(aliceRsa);

                rtbAlicePrivate.Text =
                    ExportPrivateKey(aliceRsa);

                rtbBobPublicKey.Text =
                    ExportPublicKey(bobRsa);

                rtbBobPrivate.Text =
                    ExportPrivateKey(bobRsa);

                signedPlaintext = null;
                rtbSign.Clear();

                rtbVerifyStatus.Text =
                    "RSA keys generated successfully.";

                MessageBox.Show(
                    "Đã tạo khóa RSA cho Alice và Bob.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo khóa RSA:\r\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateKey.Enabled = true;
            }
        }

        // Alice encrypts with Bob's public key
        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (bobRsa == null)
            {
                MessageBox.Show("Vui lòng nhấn Generate Key trước.");
                return;
            }

            string plainText = rtbPlaintext.Text;

            if (string.IsNullOrWhiteSpace(plainText))
            {
                MessageBox.Show("Vui lòng nhập văn bản cần mã hóa.");
                return;
            }

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(plainText);

                // RSA-OAEP-SHA256 with a 2048-bit key supports
                // up to 190 bytes per encryption operation.
                if (data.Length > 190)
                {
                    MessageBox.Show(
                        "Văn bản quá dài cho một lần mã hóa RSA-OAEP-SHA256. " +
                        "Vui lòng thử văn bản ngắn hơn 190 byte UTF-8.");
                    return;
                }

                byte[] cipher = bobRsa.Encrypt(
                    data, RSAEncryptionPadding.OaepSHA256);

                rtbPlaintext.Text =
                    Convert.ToBase64String(cipher);

                rtbVerifyStatus.Text = "Encryption successful.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Mã hóa thất bại:\r\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Bob decrypts with Bob's private key
        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (bobRsa == null)
            {
                MessageBox.Show("Vui lòng nhấn Generate Key trước.");
                return;
            }

            string cipherText = rtbPlaintext.Text.Trim();

            if (string.IsNullOrWhiteSpace(cipherText))
            {
                MessageBox.Show("Vui lòng nhập bản mã cần giải mã.");
                return;
            }

            try
            {
                byte[] cipher = Convert.FromBase64String(cipherText);

                byte[] plainData = bobRsa.Decrypt(
                    cipher, RSAEncryptionPadding.OaepSHA256);

                rtbPlaintext.Text = Encoding.UTF8.GetString(plainData);
                rtbVerifyStatus.Text = "Decryption successful.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giải mã thất bại. Hãy kiểm tra bản mã và khóa.\r\n"
                    + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Alice signs the current plaintext using Alice's private key.
        private void btnSign_Click(object sender, EventArgs e)
        {
            if (aliceRsa == null)
            {
                MessageBox.Show("Vui lòng nhấn Generate Key trước.");
                return;
            }

            string text = rtbPlaintext.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show(
                    "Vui lòng nhập văn bản gốc trước khi ký.");
                return;
            }

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text);

                byte[] signature = aliceRsa.SignData(
                    data,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);

                rtbSign.Text = Convert.ToBase64String(signature);
                signedPlaintext = text;

                rtbVerifyStatus.Text =
                    "Signature created. Click Verify to check it.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo chữ ký:\r\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Verify signature using Alice's public key (SHA256, PSS)
        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (aliceRsa == null)
            {
                MessageBox.Show("Vui lòng nhấn Generate Key trước.");
                return;
            }

            string text = rtbPlaintext.Text;
            string sigBase64 = rtbSign.Text.Trim();

            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(sigBase64))
            {
                MessageBox.Show("Vui lòng nhập văn bản và chữ ký cần kiểm tra.");
                return;
            }

            byte[] signatureBytes;
            try
            {
                signatureBytes = Convert.FromBase64String(sigBase64);
            }
            catch (FormatException)
            {
                rtbVerifyStatus.Text = "Chữ ký không hợp lệ (sai định dạng)";
                return;
            }

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text);

                using RSA alicePub = RSA.Create();
                alicePub.ImportSubjectPublicKeyInfo(aliceRsa.ExportSubjectPublicKeyInfo(), out _);

                bool isValid = alicePub.VerifyData(
                    data,
                    signatureBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);

                rtbVerifyStatus.Text = isValid ? "HỢP LỆ" : "KHÔNG HỢP LỆ";
            }
            catch (Exception)
            {
                rtbVerifyStatus.Text = "KHÔNG HỢP LỆ";
            }
        }

        // Existing Designer event handlers
        private void lblBobPrivate_Click(object sender, EventArgs e) { }
        private void lblAlice_Click(object sender, EventArgs e) { }
        private void rtbAlicePublicKey_TextChanged(object sender, EventArgs e) { }
        private void rtbAlicePrivate_TextChanged(object sender, EventArgs e) { }
        private void rtbBobPublicKey_TextChanged(object sender, EventArgs e) { }
        private void rtbBobPrivate_TextChanged(object sender, EventArgs e) { }
        private void rtbPlaintext_TextChanged(object sender, EventArgs e) { }
        private void Form3_Load(object sender, EventArgs e) { }
        private void rtbSign_TextChanged(object sender, EventArgs e) { }
        private void rtbVerifyStatus_TextChanged(object sender, EventArgs e) { }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            aliceRsa?.Dispose();
            bobRsa?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
