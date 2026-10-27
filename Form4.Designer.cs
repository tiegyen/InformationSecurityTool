namespace InformationSecurityTool
{
    partial class Form4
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
            lblSelectFile = new Label();
            rtbInput = new RichTextBox();
            btnBrowse = new Button();
            lblSecretKey = new Label();
            rtbSecretKey = new RichTextBox();
            lblResult = new Label();
            richTextBox1 = new RichTextBox();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            SuspendLayout();
            // 
            // lblSelectFile
            // 
            lblSelectFile.AutoSize = true;
            lblSelectFile.ForeColor = Color.White;
            lblSelectFile.Location = new Point(12, 9);
            lblSelectFile.Name = "lblSelectFile";
            lblSelectFile.Size = new Size(158, 28);
            lblSelectFile.TabIndex = 0;
            lblSelectFile.Text = "Select Input File";
            // 
            // rtbInput
            // 
            rtbInput.Location = new Point(12, 40);
            rtbInput.Name = "rtbInput";
            rtbInput.Size = new Size(631, 44);
            rtbInput.TabIndex = 1;
            rtbInput.Text = "";
            rtbInput.TextChanged += rtbInput_TextChanged;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(663, 48);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(105, 36);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblSecretKey
            // 
            lblSecretKey.AutoSize = true;
            lblSecretKey.ForeColor = Color.White;
            lblSecretKey.Location = new Point(12, 102);
            lblSecretKey.Name = "lblSecretKey";
            lblSecretKey.Size = new Size(107, 28);
            lblSecretKey.TabIndex = 3;
            lblSecretKey.Text = "Secret Key";
            // 
            // rtbSecretKey
            // 
            rtbSecretKey.Location = new Point(12, 133);
            rtbSecretKey.Name = "rtbSecretKey";
            rtbSecretKey.Size = new Size(631, 42);
            rtbSecretKey.TabIndex = 4;
            rtbSecretKey.Text = "";
            rtbSecretKey.TextChanged += rtbSecretKey_TextChanged;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.ForeColor = Color.White;
            lblResult.Location = new Point(12, 278);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(67, 28);
            lblResult.TabIndex = 5;
            lblResult.Text = "Result";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 309);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(632, 76);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Location = new Point(118, 198);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(123, 57);
            btnEncrypt.TabIndex = 7;
            btnEncrypt.Text = "Encrypt";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(361, 198);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(123, 57);
            btnDecrypt.TabIndex = 8;
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 36, 48);
            ClientSize = new Size(1138, 781);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Controls.Add(richTextBox1);
            Controls.Add(lblResult);
            Controls.Add(rtbSecretKey);
            Controls.Add(lblSecretKey);
            Controls.Add(btnBrowse);
            Controls.Add(rtbInput);
            Controls.Add(lblSelectFile);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form4";
            Text = "Triple DES Encryption";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSelectFile;
        private RichTextBox rtbInput;
        private Button btnBrowse;
        private Label lblSecretKey;
        private RichTextBox rtbSecretKey;
        private Label lblResult;
        private RichTextBox richTextBox1;
        private Button btnEncrypt;
        private Button btnDecrypt;
    }
}