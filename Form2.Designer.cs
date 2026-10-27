namespace InformationSecurityTool
{
    partial class AesForm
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
            label1 = new Label();
            lblSelectFile = new Label();
            TxtSelectFile = new TextBox();
            btnBrowse = new Button();
            lblEncryptionKey = new Label();
            txtEncryptionKey = new TextBox();
            lblOperation = new Label();
            rdoAES = new RadioButton();
            rdoDES = new RadioButton();
            lblActions = new Label();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            lblResult = new Label();
            richboxResult = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(155, 46);
            label1.TabIndex = 0;
            label1.Text = "AES/DES";
            // 
            // lblSelectFile
            // 
            lblSelectFile.AutoSize = true;
            lblSelectFile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectFile.Location = new Point(12, 67);
            lblSelectFile.Name = "lblSelectFile";
            lblSelectFile.Size = new Size(103, 28);
            lblSelectFile.TabIndex = 1;
            lblSelectFile.Text = "Select File";
            // 
            // TxtSelectFile
            // 
            TxtSelectFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtSelectFile.Location = new Point(12, 98);
            TxtSelectFile.Multiline = true;
            TxtSelectFile.Name = "TxtSelectFile";
            TxtSelectFile.Size = new Size(811, 49);
            TxtSelectFile.TabIndex = 2;
            TxtSelectFile.TextChanged += TxtSelectFile_TextChanged;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = Color.Black;
            btnBrowse.Location = new Point(829, 103);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(94, 29);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblEncryptionKey
            // 
            lblEncryptionKey.AutoSize = true;
            lblEncryptionKey.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEncryptionKey.Location = new Point(12, 150);
            lblEncryptionKey.Name = "lblEncryptionKey";
            lblEncryptionKey.Size = new Size(126, 23);
            lblEncryptionKey.TabIndex = 4;
            lblEncryptionKey.Text = "Encryption Key";
            // 
            // txtEncryptionKey
            // 
            txtEncryptionKey.Location = new Point(12, 176);
            txtEncryptionKey.Multiline = true;
            txtEncryptionKey.Name = "txtEncryptionKey";
            txtEncryptionKey.Size = new Size(811, 35);
            txtEncryptionKey.TabIndex = 5;
            txtEncryptionKey.TextChanged += txtEncryptionKey_TextChanged;
            // 
            // lblOperation
            // 
            lblOperation.AutoSize = true;
            lblOperation.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOperation.Location = new Point(12, 233);
            lblOperation.Name = "lblOperation";
            lblOperation.Size = new Size(177, 28);
            lblOperation.TabIndex = 6;
            lblOperation.Text = "Choose Operation";
            // 
            // rdoAES
            // 
            rdoAES.AutoSize = true;
            rdoAES.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoAES.Location = new Point(12, 264);
            rdoAES.Name = "rdoAES";
            rdoAES.Size = new Size(67, 32);
            rdoAES.TabIndex = 7;
            rdoAES.TabStop = true;
            rdoAES.Text = "AES";
            rdoAES.UseVisualStyleBackColor = true;
            rdoAES.CheckedChanged += rdoAES_CheckedChanged;
            // 
            // rdoDES
            // 
            rdoDES.AutoSize = true;
            rdoDES.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoDES.Location = new Point(11, 302);
            rdoDES.Name = "rdoDES";
            rdoDES.Size = new Size(68, 32);
            rdoDES.TabIndex = 8;
            rdoDES.TabStop = true;
            rdoDES.Text = "DES";
            rdoDES.UseVisualStyleBackColor = true;
            rdoDES.CheckedChanged += rdoDES_CheckedChanged;
            // 
            // lblActions
            // 
            lblActions.AutoSize = true;
            lblActions.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActions.Location = new Point(11, 355);
            lblActions.Name = "lblActions";
            lblActions.Size = new Size(79, 28);
            lblActions.TabIndex = 9;
            lblActions.Text = "Actions";
            // 
            // btnEncrypt
            // 
            btnEncrypt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEncrypt.ForeColor = Color.Black;
            btnEncrypt.Location = new Point(175, 404);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(162, 80);
            btnEncrypt.TabIndex = 10;
            btnEncrypt.Text = "Encrypt";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDecrypt.ForeColor = Color.Black;
            btnDecrypt.Location = new Point(478, 404);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(162, 80);
            btnDecrypt.TabIndex = 11;
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(11, 496);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(67, 28);
            lblResult.TabIndex = 12;
            lblResult.Text = "Result";
            lblResult.Click += lblResult_Click;
            // 
            // richboxResult
            // 
            richboxResult.Location = new Point(11, 527);
            richboxResult.Name = "richboxResult";
            richboxResult.Size = new Size(811, 49);
            richboxResult.TabIndex = 13;
            richboxResult.Text = "";
            richboxResult.TextChanged += richboxResult_TextChanged;
            // 
            // AesForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 36, 48);
            ClientSize = new Size(1262, 756);
            Controls.Add(richboxResult);
            Controls.Add(lblResult);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Controls.Add(lblActions);
            Controls.Add(rdoDES);
            Controls.Add(rdoAES);
            Controls.Add(lblOperation);
            Controls.Add(txtEncryptionKey);
            Controls.Add(lblEncryptionKey);
            Controls.Add(btnBrowse);
            Controls.Add(TxtSelectFile);
            Controls.Add(lblSelectFile);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            MinimumSize = new Size(1010, 683);
            Name = "AesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AES Encryption";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSelectFile;
        private TextBox TxtSelectFile;
        private Button btnBrowse;
        private Label lblEncryptionKey;
        private TextBox txtEncryptionKey;
        private Label lblOperation;
        private RadioButton rdoAES;
        private RadioButton rdoDES;
        private Label lblActions;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private Label lblResult;
        private RichTextBox richboxResult;
    }
}