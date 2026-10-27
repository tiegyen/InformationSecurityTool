using System;
using System.Drawing;
using System.Numerics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RsaTool
{
    /// <summary>
    /// Form con để cấu hình và lựa chọn khóa RSA.
    /// Hỗ trợ cả hai chế độ: Mã hóa (cần N, E) và Giải mã (cần N, D).
    /// </summary>
    public class RsaKeyForm : Form
    {
        // Chế độ hoạt động: true = Mã hóa (cần N, E), false = Giải mã (cần N, D)
        private readonly bool _isEncryptMode;

        // Cờ đánh dấu tiến trình sinh khóa đang chạy
        private bool _isGenerating = false;

        // Các thuộc tính công khai lưu giá trị khóa đã chọn/sinh
        public BigInteger N { get; private set; } = BigInteger.Zero;
        public BigInteger E { get; private set; } = BigInteger.Zero;
        public BigInteger D { get; private set; } = BigInteger.Zero;

        // Các thành phần giao diện
        private Label lblMode = null!;
        private Label lblKeyLength = null!;
        private ComboBox cboKeyLength = null!;
        private Button btnGenerate = null!;
        private ProgressBar progressBar = null!;

        private Label lblN = null!;
        private TextBox txtN = null!;
        private Label lblE = null!;
        private TextBox txtE = null!;
        private Label lblD = null!;
        private TextBox txtD = null!;

        private Button btnSave = null!;
        private Button btnLoad = null!;
        private Button btnOk = null!;
        private Button btnCancel = null!;

        /// <summary>
        /// Khởi tạo form chọn khóa RSA.
        /// </summary>
        /// <param name="isEncryptMode">true nếu dùng cho mã hóa (cần N, E), false nếu dùng cho giải mã (cần N, D)</param>
        public RsaKeyForm(bool isEncryptMode)
        {
            _isEncryptMode = isEncryptMode;
            InitializeComponentManual();
            UpdateModeUi();
        }

        /// <summary>
        /// Overload constructor cho phép truyền khóa hiện tại vào nếu có sẵn.
        /// </summary>
        public RsaKeyForm(bool isEncryptMode, BigInteger initialN, BigInteger initialE, BigInteger initialD) : this(isEncryptMode)
        {
            if (initialN > 0)
            {
                N = initialN;
                txtN.Text = N.ToString("X");
            }
            if (initialE > 0)
            {
                E = initialE;
                txtE.Text = E.ToString("X");
            }
            if (initialD > 0)
            {
                D = initialD;
                txtD.Text = D.ToString("X");
            }
        }

        /// <summary>
        /// Khởi tạo giao diện form hoàn toàn bằng code C# (không cần file .Designer).
        /// </summary>
        private void InitializeComponentManual()
        {
            // Thiết lập thuộc tính cơ bản của Form
            this.Text = _isEncryptMode ? "Quản lý khóa RSA - Chế độ Mã hóa" : "Quản lý khóa RSA - Chế độ Giải mã";
            this.Size = new Size(680, 560);
            this.MinimumSize = new Size(600, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Font monospace cho hiển thị chuỗi Hex
            Font hexFont = new Font("Consolas", 9.25F, FontStyle.Regular, GraphicsUnit.Point);

            // 1. Nhãn thông báo chế độ hoạt động
            lblMode = new Label
            {
                Location = new Point(20, 15),
                Size = new Size(625, 25),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = _isEncryptMode ? Color.FromArgb(13, 110, 253) : Color.FromArgb(220, 53, 69)
            };

            // 2. Nhóm chọn độ dài khóa và nút sinh khóa
            lblKeyLength = new Label
            {
                Text = "Độ dài khóa:",
                Location = new Point(20, 52),
                Size = new Size(85, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            cboKeyLength = new ComboBox
            {
                Location = new Point(110, 51),
                Size = new Size(110, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboKeyLength.Items.AddRange(new object[] { "512 bits", "1024 bits" });
            cboKeyLength.SelectedIndex = 0; // Mặc định chọn 512 bit cho tốc độ nhanh

            btnGenerate = new Button
            {
                Text = "⚡ Sinh khóa mới",
                Location = new Point(235, 49),
                Size = new Size(130, 30),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGenerate.Click += async (s, e) => await OnGenerateKeysClickAsync();

            progressBar = new ProgressBar
            {
                Location = new Point(375, 52),
                Size = new Size(270, 24),
                Visible = false
            };

            // 3. TextBox hiển thị Modulus N (Hex)
            lblN = new Label
            {
                Location = new Point(20, 95),
                Size = new Size(625, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtN = new TextBox
            {
                Location = new Point(20, 118),
                Size = new Size(625, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = hexFont,
                BackColor = Color.White
            };

            // 4. TextBox hiển thị Public Exponent E (Hex)
            lblE = new Label
            {
                Location = new Point(20, 208),
                Size = new Size(625, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtE = new TextBox
            {
                Location = new Point(20, 230),
                Size = new Size(625, 45),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = hexFont,
                BackColor = Color.White
            };

            // 5. TextBox hiển thị Private Exponent D (Hex)
            lblD = new Label
            {
                Location = new Point(20, 285),
                Size = new Size(625, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtD = new TextBox
            {
                Location = new Point(20, 308),
                Size = new Size(625, 95),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = hexFont,
                BackColor = Color.White
            };

            // 6. Nhóm các nút hành động (Lưu khóa, Nạp khóa, OK, Hủy)
            btnSave = new Button
            {
                Text = "💾 Lưu khóa ra file",
                Location = new Point(20, 420),
                Size = new Size(140, 34),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.Click += OnSaveKeyClick;

            btnLoad = new Button
            {
                Text = "📂 Nạp khóa từ file",
                Location = new Point(170, 420),
                Size = new Size(140, 34),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLoad.Click += OnLoadKeyClick;

            btnOk = new Button
            {
                Text = "✔ OK",
                Location = new Point(415, 465),
                Size = new Size(110, 36),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOk.Click += OnOkClick;

            btnCancel = new Button
            {
                Text = "✖ Hủy bỏ",
                Location = new Point(535, 465),
                Size = new Size(110, 36),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.Click += (s, e) => this.Close();

            // Thêm các điều khiển vào Form
            this.Controls.Add(lblMode);
            this.Controls.Add(lblKeyLength);
            this.Controls.Add(cboKeyLength);
            this.Controls.Add(btnGenerate);
            this.Controls.Add(progressBar);
            this.Controls.Add(lblN);
            this.Controls.Add(txtN);
            this.Controls.Add(lblE);
            this.Controls.Add(txtE);
            this.Controls.Add(lblD);
            this.Controls.Add(txtD);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            // Gán nút mặc định khi nhấn Enter hoặc Escape
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        /// <summary>
        /// Cập nhật hiển thị nhãn và chỉ dẫn tùy theo chế độ Mã hóa hay Giải mã.
        /// </summary>
        private void UpdateModeUi()
        {
            if (_isEncryptMode)
            {
                lblMode.Text = "👉 CHẾ ĐỘ MÃ HÓA: Cần khóa công khai (N và E). Khóa bí mật D là tùy chọn.";
                lblN.Text = "Modulus N (Hex) - [BẮT BUỘC]:";
                lblE.Text = "Số mũ công khai E (Hex) - [BẮT BUỘC]:";
                lblD.Text = "Số mũ bí mật D (Hex) - (Tùy chọn khi mã hóa):";
            }
            else
            {
                lblMode.Text = "👉 CHẾ ĐỘ GIẢI MÃ: Cần khóa bí mật (N và D). Khóa công khai E là tùy chọn.";
                lblN.Text = "Modulus N (Hex) - [BẮT BUỘC]:";
                lblE.Text = "Số mũ công khai E (Hex) - (Tùy chọn khi giải mã):";
                lblD.Text = "Số mũ bí mật D (Hex) - [BẮT BUỘC]:";
            }
        }

        /// <summary>
        /// Xử lý sự kiện sinh khóa mới bất đồng bộ (async/Task) để tránh treo giao diện.
        /// </summary>
        private async Task OnGenerateKeysClickAsync()
        {
            int keyBits = cboKeyLength.SelectedIndex == 1 ? 1024 : 512;

            // Bật cờ và hiệu ứng ProgressBar marquee, khóa các nút tương tác
            _isGenerating = true;
            SetUiStateGenerating(true);

            try
            {
                // Chạy sinh khóa trên luồng nền (Task.Run) gọi RsaCustom.GenerateKeys
                RsaKeyPair keys = await Task.Run(() => RsaCustom.GenerateKeys(keyBits));

                // Cập nhật giá trị khóa
                N = keys.N;
                E = keys.E;
                D = keys.D;

                // Hiển thị dạng Hex lên các TextBox
                txtN.Text = N.ToString("X");
                txtE.Text = E.ToString("X");
                txtD.Text = D.ToString("X");

                MessageBox.Show(
                    $"Đã sinh thành công cặp khóa RSA {keyBits} bit!\n" +
                    $"- N: {N.GetBitLength()} bits\n" +
                    $"- E: {E}\n" +
                    $"- D: {D.GetBitLength()} bits",
                    "Sinh khóa thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Có lỗi xảy ra trong quá trình sinh khóa: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Trả lại trạng thái UI bình thường và tắt cờ đang sinh khóa
                _isGenerating = false;
                SetUiStateGenerating(false);
            }
        }

        /// <summary>
        /// Chuyển đổi trạng thái giao diện khi đang trong quá trình sinh khóa.
        /// Vô hiệu hóa btnCancel khi đang sinh khóa.
        /// </summary>
        private void SetUiStateGenerating(bool isGenerating)
        {
            if (isGenerating)
            {
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                progressBar.MarqueeAnimationSpeed = 30;

                btnGenerate.Enabled = false;
                btnLoad.Enabled = false;
                btnSave.Enabled = false;
                btnOk.Enabled = false;
                btnCancel.Enabled = false; // Vô hiệu hóa nút Cancel khi đang sinh khóa
                cboKeyLength.Enabled = false;
            }
            else
            {
                progressBar.Visible = false;
                progressBar.Style = ProgressBarStyle.Blocks;

                btnGenerate.Enabled = true;
                btnLoad.Enabled = true;
                btnSave.Enabled = true;
                btnOk.Enabled = true;
                btnCancel.Enabled = true; // Kích hoạt lại nút Cancel
                cboKeyLength.Enabled = true;
            }
        }

        /// <summary>
        /// Ngăn không cho đóng Form nếu tiến trình sinh khóa đang chạy.
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isGenerating)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Xử lý sự kiện lưu khóa ra file text dạng Hex thông qua SaveFileDialog.
        /// Nếu là chế độ mã hóa: chỉ lưu N và E (D = 0), tên mặc định "rsa_public_key.txt".
        /// Nếu là chế độ giải mã: lưu N, E, D, tên mặc định "rsa_private_key.txt".
        /// </summary>
        private void OnSaveKeyClick(object? sender, EventArgs e)
        {
            // Kiểm tra xem đã có khóa nào để lưu chưa
            if (N <= 0 || (E <= 0 && D <= 0))
            {
                MessageBox.Show(
                    "Chưa có thông tin khóa để lưu!\nVui lòng sinh khóa mới hoặc nạp khóa trước.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu file khóa RSA";
                sfd.Filter = "File khóa text (*.txt)|*.txt|Tất cả các file (*.*)|*.*";
                sfd.FileName = _isEncryptMode ? "rsa_public_key.txt" : "rsa_private_key.txt";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        if (_isEncryptMode)
                        {
                            // Chế độ mã hóa: chỉ lưu N và E, tuyệt đối không ghi D
                            RsaCustom.SaveKey(sfd.FileName, N, E, BigInteger.Zero);
                        }
                        else
                        {
                            // Chế độ giải mã: lưu đầy đủ N, E, D
                            RsaCustom.SaveKey(sfd.FileName, N, E, D);
                        }

                        MessageBox.Show(
                            $"Đã lưu khóa thành công vào file:\n{sfd.FileName}",
                            "Lưu khóa thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Không thể lưu file khóa: {ex.Message}",
                            "Lỗi lưu file",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Xử lý sự kiện nạp khóa từ file text dạng Hex thông qua OpenFileDialog.
        /// </summary>
        private void OnLoadKeyClick(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file khóa RSA dạng text (Hex)";
                ofd.Filter = "File khóa text (*.txt)|*.txt|Tất cả các file (*.*)|*.*";

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        // Gọi hàm RsaCustom.LoadKey đã có sẵn
                        var loaded = RsaCustom.LoadKey(ofd.FileName);

                        N = loaded.N;
                        E = loaded.E;
                        D = loaded.D;

                        txtN.Text = N > 0 ? N.ToString("X") : string.Empty;
                        txtE.Text = E > 0 ? E.ToString("X") : string.Empty;
                        txtD.Text = D > 0 ? D.ToString("X") : string.Empty;

                        MessageBox.Show(
                            "Đã nạp khóa thành công từ file!",
                            "Nạp khóa thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Không thể nạp khóa từ file được chọn: {ex.Message}",
                            "Lỗi nạp khóa",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // RsaKeyForm
            // 
            ClientSize = new Size(599, 253);
            Name = "RsaKeyForm";
            ResumeLayout(false);

        }

        /// <summary>
        /// Xử lý sự kiện khi người dùng bấm OK:
        /// - Kiểm tra khóa hợp lệ theo từng chế độ (mã hóa cần N, E; giải mã cần N, D).
        /// - Nếu cả N, E, D đều > 0 thì kiểm tra nhanh cặp khóa: ModPow(ModPow(m, E, N), D, N) == m.
        /// </summary>
        private void OnOkClick(object? sender, EventArgs e)
        {
            if (_isEncryptMode)
            {
                // Chế độ mã hóa: Cần N và E
                if (N <= 0 || E <= 0)
                {
                    MessageBox.Show(
                        "Chế độ mã hóa yêu cầu phải có khóa công khai đầy đủ (gồm N và E)!\n\n" +
                        "Vui lòng nhấn 'Sinh khóa mới' hoặc 'Nạp khóa từ file' trước khi tiếp tục.",
                        "Thiếu thông tin khóa mã hóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                // Chế độ giải mã: Cần N và D
                if (N <= 0 || D <= 0)
                {
                    MessageBox.Show(
                        "Chế độ giải mã yêu cầu phải có khóa bí mật đầy đủ (gồm N và D)!\n\n" +
                        "Vui lòng nhấn 'Sinh khóa mới' hoặc 'Nạp khóa từ file' trước khi tiếp tục.",
                        "Thiếu thông tin khóa giải mã",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            // Nếu cả N, E, D đều > 0 thì kiểm tra nhanh tính tương thích của cặp khóa
            if (N > 0 && E > 0 && D > 0)
            {
                BigInteger testMsg = N > 123456789 ? 123456789 : 12345;
                BigInteger cipher = RsaCustom.ModPow(testMsg, E, N);
                BigInteger decrypted = RsaCustom.ModPow(cipher, D, N);

                if (decrypted != testMsg)
                {
                    MessageBox.Show(
                        "Khóa không khớp nhau",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            // Khi khóa hợp lệ, đóng dialog và trả về OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
