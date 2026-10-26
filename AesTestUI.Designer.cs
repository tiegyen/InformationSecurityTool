namespace InformationSecurityTool
{
    partial class AesTestUI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInput = new Label();
            txtInputPath = new TextBox();
            btnBrowseInput = new Button();
            lblOutput = new Label();
            txtOutputPath = new TextBox();
            btnBrowseOutput = new Button();
            lblKey = new Label();
            txtKey = new TextBox();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            lblResult = new Label();
            txtResultPreview = new RichTextBox();
            SuspendLayout();
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(12, 31);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(73, 20);
            lblInput.TabIndex = 0;
            lblInput.Text = "Input File:";
            // 
            // txtInputPath
            // 
            txtInputPath.Location = new Point(103, 31);
            txtInputPath.Multiline = true;
            txtInputPath.Name = "txtInputPath";
            txtInputPath.ReadOnly = true;
            txtInputPath.Size = new Size(355, 30);
            txtInputPath.TabIndex = 1;
            // 
            // btnBrowseInput
            // 
            btnBrowseInput.Location = new Point(480, 31);
            btnBrowseInput.Name = "btnBrowseInput";
            btnBrowseInput.Size = new Size(94, 29);
            btnBrowseInput.TabIndex = 2;
            btnBrowseInput.Text = "Browse...";
            btnBrowseInput.UseVisualStyleBackColor = true;
            btnBrowseInput.Click += btnBrowseInput_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(12, 88);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(85, 20);
            lblOutput.TabIndex = 0;
            lblOutput.Text = "Output File:";
            // 
            // txtOutputPath
            // 
            txtOutputPath.Location = new Point(103, 88);
            txtOutputPath.Multiline = true;
            txtOutputPath.Name = "txtOutputPath";
            txtOutputPath.ReadOnly = true;
            txtOutputPath.Size = new Size(355, 29);
            txtOutputPath.TabIndex = 3;
            // 
            // btnBrowseOutput
            // 
            btnBrowseOutput.Location = new Point(480, 92);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(94, 29);
            btnBrowseOutput.TabIndex = 4;
            btnBrowseOutput.Text = "Save As...";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, 148);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(81, 20);
            lblKey.TabIndex = 5;
            lblKey.Text = "Secret Key:";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(103, 145);
            txtKey.Multiline = true;
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(355, 28);
            txtKey.TabIndex = 3;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Location = new Point(103, 213);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(94, 29);
            btnEncrypt.TabIndex = 4;
            btnEncrypt.Text = "Encrypt File";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(353, 213);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(105, 29);
            btnDecrypt.TabIndex = 4;
            btnDecrypt.Text = "Decrypt File";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(17, 262);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(180, 20);
            lblResult.TabIndex = 6;
            lblResult.Text = "Decrypted Result Preview:";
            // 
            // txtResultPreview
            // 
            txtResultPreview.Location = new Point(17, 299);
            txtResultPreview.Name = "txtResultPreview";
            txtResultPreview.ReadOnly = true;
            txtResultPreview.Size = new Size(550, 120);
            txtResultPreview.TabIndex = 7;
            txtResultPreview.Text = "";
            txtResultPreview.TextChanged += txtResultPreview_TextChanged;
            // 
            // AesTestUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 441);
            Controls.Add(txtResultPreview);
            Controls.Add(lblResult);
            Controls.Add(lblKey);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Controls.Add(btnBrowseOutput);
            Controls.Add(txtKey);
            Controls.Add(txtOutputPath);
            Controls.Add(btnBrowseInput);
            Controls.Add(txtInputPath);
            Controls.Add(lblOutput);
            Controls.Add(lblInput);
            Name = "AesTestUI";
            Text = "Aes Test UI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInput;
        private TextBox txtInputPath;
        private Button btnBrowseInput;
        private Label lblOutput;
        private TextBox txtOutputPath;
        private Button btnBrowseOutput;
        private Label lblKey;
        private TextBox txtKey;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private Label lblResult;
        private RichTextBox txtResultPreview;
    }
}
