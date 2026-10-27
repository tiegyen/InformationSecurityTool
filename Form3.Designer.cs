namespace InformationSecurityTool
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKeyManagement = new Label();
            panel1 = new Panel();
            rtbAlicePrivate = new RichTextBox();
            rtbAlicePrivateKey = new Label();
            rtbAlicePublicKey = new RichTextBox();
            lblPublicKey = new Label();
            lblAlice = new Label();
            panel2 = new Panel();
            rtbBobPrivate = new RichTextBox();
            lblBobPrivate = new Label();
            rtbBobPublicKey = new RichTextBox();
            lblBobPublic = new Label();
            lblBob = new Label();
            btnGenerateKey = new Button();
            lblENDE = new Label();
            rtbPlaintext = new RichTextBox();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            lblDigitalSign = new Label();
            lblSign = new Label();
            rtbSign = new RichTextBox();
            btnSign = new Button();
            btnVerify = new Button();
            lblVerifyStatus = new Label();
            rtbVerifyStatus = new RichTextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblKeyManagement
            // 
            lblKeyManagement.AutoSize = true;
            lblKeyManagement.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKeyManagement.ForeColor = Color.White;
            lblKeyManagement.Location = new Point(12, 9);
            lblKeyManagement.Name = "lblKeyManagement";
            lblKeyManagement.Size = new Size(172, 28);
            lblKeyManagement.TabIndex = 0;
            lblKeyManagement.Text = "Key Management";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(24, 32, 46);
            panel1.Controls.Add(rtbAlicePrivate);
            panel1.Controls.Add(rtbAlicePrivateKey);
            panel1.Controls.Add(rtbAlicePublicKey);
            panel1.Controls.Add(lblPublicKey);
            panel1.Controls.Add(lblAlice);
            panel1.Location = new Point(12, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(353, 174);
            panel1.TabIndex = 1;
            // 
            // rtbAlicePrivate
            // 
            rtbAlicePrivate.Location = new Point(0, 130);
            rtbAlicePrivate.Name = "rtbAlicePrivate";
            rtbAlicePrivate.Size = new Size(344, 32);
            rtbAlicePrivate.TabIndex = 4;
            rtbAlicePrivate.Text = "";
            rtbAlicePrivate.TextChanged += rtbAlicePrivate_TextChanged;
            // 
            // rtbAlicePrivateKey
            // 
            rtbAlicePrivateKey.AutoSize = true;
            rtbAlicePrivateKey.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rtbAlicePrivateKey.ForeColor = Color.White;
            rtbAlicePrivateKey.Location = new Point(0, 99);
            rtbAlicePrivateKey.Name = "rtbAlicePrivateKey";
            rtbAlicePrivateKey.Size = new Size(113, 28);
            rtbAlicePrivateKey.TabIndex = 3;
            rtbAlicePrivateKey.Text = "Private Key";
            // 
            // rtbAlicePublicKey
            // 
            rtbAlicePublicKey.Location = new Point(3, 65);
            rtbAlicePublicKey.Name = "rtbAlicePublicKey";
            rtbAlicePublicKey.Size = new Size(344, 31);
            rtbAlicePublicKey.TabIndex = 2;
            rtbAlicePublicKey.Text = "";
            rtbAlicePublicKey.TextChanged += rtbAlicePublicKey_TextChanged;
            // 
            // lblPublicKey
            // 
            lblPublicKey.AutoSize = true;
            lblPublicKey.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPublicKey.ForeColor = Color.White;
            lblPublicKey.Location = new Point(3, 34);
            lblPublicKey.Name = "lblPublicKey";
            lblPublicKey.Size = new Size(106, 28);
            lblPublicKey.TabIndex = 1;
            lblPublicKey.Text = "Public Key";
            // 
            // lblAlice
            // 
            lblAlice.AutoSize = true;
            lblAlice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlice.ForeColor = Color.White;
            lblAlice.Location = new Point(145, 9);
            lblAlice.Name = "lblAlice";
            lblAlice.Size = new Size(55, 28);
            lblAlice.TabIndex = 0;
            lblAlice.Text = "Alice";
            lblAlice.Click += lblAlice_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(24, 32, 46);
            panel2.Controls.Add(rtbBobPrivate);
            panel2.Controls.Add(lblBobPrivate);
            panel2.Controls.Add(rtbBobPublicKey);
            panel2.Controls.Add(lblBobPublic);
            panel2.Controls.Add(lblBob);
            panel2.Location = new Point(435, 40);
            panel2.Name = "panel2";
            panel2.Size = new Size(353, 174);
            panel2.TabIndex = 2;
            // 
            // rtbBobPrivate
            // 
            rtbBobPrivate.Location = new Point(0, 130);
            rtbBobPrivate.Name = "rtbBobPrivate";
            rtbBobPrivate.Size = new Size(347, 32);
            rtbBobPrivate.TabIndex = 4;
            rtbBobPrivate.Text = "";
            rtbBobPrivate.TextChanged += rtbBobPrivate_TextChanged;
            // 
            // lblBobPrivate
            // 
            lblBobPrivate.AutoSize = true;
            lblBobPrivate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBobPrivate.ForeColor = Color.White;
            lblBobPrivate.Location = new Point(0, 99);
            lblBobPrivate.Name = "lblBobPrivate";
            lblBobPrivate.Size = new Size(113, 28);
            lblBobPrivate.TabIndex = 3;
            lblBobPrivate.Text = "Private Key";
            lblBobPrivate.Click += lblBobPrivate_Click;
            // 
            // rtbBobPublicKey
            // 
            rtbBobPublicKey.Location = new Point(3, 65);
            rtbBobPublicKey.Name = "rtbBobPublicKey";
            rtbBobPublicKey.Size = new Size(350, 31);
            rtbBobPublicKey.TabIndex = 2;
            rtbBobPublicKey.Text = "";
            rtbBobPublicKey.TextChanged += rtbBobPublicKey_TextChanged;
            // 
            // lblBobPublic
            // 
            lblBobPublic.AutoSize = true;
            lblBobPublic.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBobPublic.ForeColor = Color.White;
            lblBobPublic.Location = new Point(0, 34);
            lblBobPublic.Name = "lblBobPublic";
            lblBobPublic.Size = new Size(106, 28);
            lblBobPublic.TabIndex = 1;
            lblBobPublic.Text = "Public Key";
            // 
            // lblBob
            // 
            lblBob.AutoSize = true;
            lblBob.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBob.ForeColor = Color.White;
            lblBob.Location = new Point(153, 9);
            lblBob.Name = "lblBob";
            lblBob.RightToLeft = RightToLeft.Yes;
            lblBob.Size = new Size(48, 28);
            lblBob.TabIndex = 0;
            lblBob.Text = "Bob";
            // 
            // btnGenerateKey
            // 
            btnGenerateKey.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateKey.Location = new Point(268, 220);
            btnGenerateKey.Name = "btnGenerateKey";
            btnGenerateKey.Size = new Size(256, 40);
            btnGenerateKey.TabIndex = 3;
            btnGenerateKey.Text = "Generate Key";
            btnGenerateKey.UseVisualStyleBackColor = true;
            btnGenerateKey.Click += btnGenerateKey_Click;
            // 
            // lblENDE
            // 
            lblENDE.AutoSize = true;
            lblENDE.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblENDE.ForeColor = Color.White;
            lblENDE.Location = new Point(12, 259);
            lblENDE.Name = "lblENDE";
            lblENDE.Size = new Size(159, 28);
            lblENDE.TabIndex = 4;
            lblENDE.Text = "Encrypt/Decrypt";
            // 
            // rtbPlaintext
            // 
            rtbPlaintext.Location = new Point(15, 290);
            rtbPlaintext.Name = "rtbPlaintext";
            rtbPlaintext.Size = new Size(773, 39);
            rtbPlaintext.TabIndex = 5;
            rtbPlaintext.Text = "";
            rtbPlaintext.TextChanged += rtbPlaintext_TextChanged;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEncrypt.Location = new Point(213, 335);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(152, 35);
            btnEncrypt.TabIndex = 6;
            btnEncrypt.Text = "Encrypt";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDecrypt.Location = new Point(389, 335);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(152, 35);
            btnDecrypt.TabIndex = 7;
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // lblDigitalSign
            // 
            lblDigitalSign.AutoSize = true;
            lblDigitalSign.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDigitalSign.ForeColor = Color.White;
            lblDigitalSign.Location = new Point(12, 386);
            lblDigitalSign.Name = "lblDigitalSign";
            lblDigitalSign.Size = new Size(163, 28);
            lblDigitalSign.TabIndex = 8;
            lblDigitalSign.Text = "Digital Signature";
            // 
            // lblSign
            // 
            lblSign.AutoSize = true;
            lblSign.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSign.ForeColor = Color.White;
            lblSign.Location = new Point(15, 414);
            lblSign.Name = "lblSign";
            lblSign.Size = new Size(43, 23);
            lblSign.TabIndex = 9;
            lblSign.Text = "Sign";
            // 
            // rtbSign
            // 
            rtbSign.Location = new Point(12, 440);
            rtbSign.Name = "rtbSign";
            rtbSign.Size = new Size(381, 99);
            rtbSign.TabIndex = 10;
            rtbSign.Text = "";
            rtbSign.TextChanged += rtbSign_TextChanged;
            // 
            // btnSign
            // 
            btnSign.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSign.Location = new Point(399, 469);
            btnSign.Name = "btnSign";
            btnSign.Size = new Size(171, 42);
            btnSign.TabIndex = 11;
            btnSign.Text = "Sign";
            btnSign.UseVisualStyleBackColor = true;
            btnSign.Click += btnSign_Click;
            // 
            // btnVerify
            // 
            btnVerify.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerify.Location = new Point(580, 469);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new Size(171, 42);
            btnVerify.TabIndex = 14;
            btnVerify.Text = "Verify";
            btnVerify.UseVisualStyleBackColor = true;
            btnVerify.Click += btnVerify_Click;
            // 
            // lblVerifyStatus
            // 
            lblVerifyStatus.AutoSize = true;
            lblVerifyStatus.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVerifyStatus.ForeColor = Color.White;
            lblVerifyStatus.Location = new Point(12, 552);
            lblVerifyStatus.Name = "lblVerifyStatus";
            lblVerifyStatus.Size = new Size(175, 28);
            lblVerifyStatus.TabIndex = 12;
            lblVerifyStatus.Text = "Verification Status";
            // 
            // rtbVerifyStatus
            // 
            rtbVerifyStatus.Location = new Point(12, 583);
            rtbVerifyStatus.Name = "rtbVerifyStatus";
            rtbVerifyStatus.Size = new Size(378, 45);
            rtbVerifyStatus.TabIndex = 13;
            rtbVerifyStatus.Text = "";
            rtbVerifyStatus.TextChanged += rtbVerifyStatus_TextChanged;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 36, 48);
            ClientSize = new Size(1260, 751);
            Controls.Add(rtbVerifyStatus);
            Controls.Add(lblVerifyStatus);
            Controls.Add(btnVerify);
            Controls.Add(btnSign);
            Controls.Add(rtbSign);
            Controls.Add(lblSign);
            Controls.Add(lblDigitalSign);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Controls.Add(rtbPlaintext);
            Controls.Add(lblENDE);
            Controls.Add(btnGenerateKey);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblKeyManagement);
            Name = "Form3";
            Text = "RSA Encryption Tool";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKeyManagement;
        private Panel panel1;
        private Label lblAlice;
        private Label lblPublicKey;
        private Label rtbAlicePrivateKey;
        private RichTextBox rtbAlicePublicKey;
        private RichTextBox rtbAlicePrivate;
        private Panel panel2;
        private Label lblBob;
        private Label lblBobPublic;
        private RichTextBox rtbBobPublicKey;
        private Label lblBobPrivate;
        private RichTextBox rtbBobPrivate;
        private Button btnGenerateKey;
        private Label lblENDE;
        private RichTextBox rtbPlaintext;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private Label lblDigitalSign;
        private Label lblSign;
        private RichTextBox rtbSign;
        private Button btnSign;
        private Button btnVerify;
        private Label lblVerifyStatus;
        private RichTextBox rtbVerifyStatus;
    }
}
