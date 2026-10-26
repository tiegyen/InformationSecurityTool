namespace InformationSecurityTool
{
    partial class RsaForm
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
            numKeyBits = new GroupBox();
            txtKeyDetails = new TextBox();
            label2 = new Label();
            btnGenerateKeys = new Button();
            label1 = new Label();
            cbKeyBits = new ComboBox();
            txtInputFile = new GroupBox();
            btnEncryptFile = new Button();
            btnBrowseOutput = new Button();
            txtOutputFile = new TextBox();
            label4 = new Label();
            label3 = new Label();
            btnBrowseInput = new Button();
            txtInputFile1 = new TextBox();
            groupBox1 = new GroupBox();
            btnDecryptFile = new Button();
            txtDecryptedFile = new TextBox();
            label6 = new Label();
            btnBrowseDecrypted = new Button();
            btnBrowseEncrypted = new Button();
            txtEncryptedFile = new TextBox();
            label5 = new Label();
            numKeyBits.SuspendLayout();
            txtInputFile.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // numKeyBits
            // 
            numKeyBits.Controls.Add(txtKeyDetails);
            numKeyBits.Controls.Add(label2);
            numKeyBits.Controls.Add(btnGenerateKeys);
            numKeyBits.Controls.Add(label1);
            numKeyBits.Controls.Add(cbKeyBits);
            numKeyBits.Location = new Point(12, 24);
            numKeyBits.Name = "numKeyBits";
            numKeyBits.Size = new Size(336, 302);
            numKeyBits.TabIndex = 0;
            numKeyBits.TabStop = false;
            numKeyBits.Text = "Key Management";
            // 
            // txtKeyDetails
            // 
            txtKeyDetails.Location = new Point(6, 133);
            txtKeyDetails.Multiline = true;
            txtKeyDetails.Name = "txtKeyDetails";
            txtKeyDetails.ReadOnly = true;
            txtKeyDetails.Size = new Size(311, 135);
            txtKeyDetails.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 99);
            label2.Name = "label2";
            label2.Size = new Size(144, 20);
            label2.TabIndex = 3;
            label2.Text = "Key Details (N, E, D):";
            // 
            // btnGenerateKeys
            // 
            btnGenerateKeys.Location = new Point(175, 56);
            btnGenerateKeys.Name = "btnGenerateKeys";
            btnGenerateKeys.Size = new Size(134, 29);
            btnGenerateKeys.TabIndex = 2;
            btnGenerateKeys.Text = "Generate Key Pair";
            btnGenerateKeys.UseVisualStyleBackColor = true;
            btnGenerateKeys.Click += btnGenerateKeys_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 31);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 1;
            label1.Text = "Key Bits";
            // 
            // cbKeyBits
            // 
            cbKeyBits.FormattingEnabled = true;
            cbKeyBits.Items.AddRange(new object[] { "512", "2048", "1024" });
            cbKeyBits.Location = new Point(6, 56);
            cbKeyBits.Name = "cbKeyBits";
            cbKeyBits.Size = new Size(151, 28);
            cbKeyBits.TabIndex = 0;
            cbKeyBits.Text = "1024";
            // 
            // txtInputFile
            // 
            txtInputFile.Controls.Add(btnEncryptFile);
            txtInputFile.Controls.Add(btnBrowseOutput);
            txtInputFile.Controls.Add(txtOutputFile);
            txtInputFile.Controls.Add(label4);
            txtInputFile.Controls.Add(label3);
            txtInputFile.Controls.Add(btnBrowseInput);
            txtInputFile.Controls.Add(txtInputFile1);
            txtInputFile.Location = new Point(354, 24);
            txtInputFile.Name = "txtInputFile";
            txtInputFile.Size = new Size(427, 158);
            txtInputFile.TabIndex = 1;
            txtInputFile.TabStop = false;
            txtInputFile.Text = "File Encryption";
            // 
            // btnEncryptFile
            // 
            btnEncryptFile.Location = new Point(161, 123);
            btnEncryptFile.Name = "btnEncryptFile";
            btnEncryptFile.Size = new Size(94, 29);
            btnEncryptFile.TabIndex = 6;
            btnEncryptFile.Text = "Encrypt File";
            btnEncryptFile.UseVisualStyleBackColor = true;
            btnEncryptFile.Click += btnEncryptFile_Click;
            // 
            // btnBrowseOutput
            // 
            btnBrowseOutput.Location = new Point(330, 74);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(91, 29);
            btnBrowseOutput.TabIndex = 5;
            btnBrowseOutput.Text = "Save As...";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;
            // 
            // txtOutputFile
            // 
            txtOutputFile.Location = new Point(107, 71);
            txtOutputFile.Name = "txtOutputFile";
            txtOutputFile.Size = new Size(199, 27);
            txtOutputFile.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 74);
            label4.Name = "label4";
            label4.Size = new Size(82, 20);
            label4.TabIndex = 2;
            label4.Text = "Output File";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 36);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 3;
            label3.Text = "Input File";
            // 
            // btnBrowseInput
            // 
            btnBrowseInput.Location = new Point(327, 32);
            btnBrowseInput.Name = "btnBrowseInput";
            btnBrowseInput.Size = new Size(94, 29);
            btnBrowseInput.TabIndex = 2;
            btnBrowseInput.Text = "Browse...";
            btnBrowseInput.UseVisualStyleBackColor = true;
            btnBrowseInput.Click += btnBrowseInput_Click;
            // 
            // txtInputFile1
            // 
            txtInputFile1.Location = new Point(107, 34);
            txtInputFile1.Name = "txtInputFile1";
            txtInputFile1.Size = new Size(199, 27);
            txtInputFile1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDecryptFile);
            groupBox1.Controls.Add(txtDecryptedFile);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnBrowseDecrypted);
            groupBox1.Controls.Add(btnBrowseEncrypted);
            groupBox1.Controls.Add(txtEncryptedFile);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(351, 184);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(430, 142);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "File Decryption";
            // 
            // btnDecryptFile
            // 
            btnDecryptFile.Location = new Point(164, 107);
            btnDecryptFile.Name = "btnDecryptFile";
            btnDecryptFile.Size = new Size(103, 29);
            btnDecryptFile.TabIndex = 9;
            btnDecryptFile.Text = "Decrypt File";
            btnDecryptFile.UseVisualStyleBackColor = true;
            btnDecryptFile.Click += btnDecryptFile_Click;
            // 
            // txtDecryptedFile
            // 
            txtDecryptedFile.Location = new Point(114, 70);
            txtDecryptedFile.Name = "txtDecryptedFile";
            txtDecryptedFile.Size = new Size(195, 27);
            txtDecryptedFile.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 68);
            label6.Name = "label6";
            label6.Size = new Size(105, 20);
            label6.TabIndex = 7;
            label6.Text = "Decrypted File";
            // 
            // btnBrowseDecrypted
            // 
            btnBrowseDecrypted.Location = new Point(333, 68);
            btnBrowseDecrypted.Name = "btnBrowseDecrypted";
            btnBrowseDecrypted.Size = new Size(94, 29);
            btnBrowseDecrypted.TabIndex = 6;
            btnBrowseDecrypted.Text = "Save As...";
            btnBrowseDecrypted.UseVisualStyleBackColor = true;
            btnBrowseDecrypted.Click += btnBrowseDecrypted_Click;
            // 
            // btnBrowseEncrypted
            // 
            btnBrowseEncrypted.Location = new Point(333, 20);
            btnBrowseEncrypted.Name = "btnBrowseEncrypted";
            btnBrowseEncrypted.Size = new Size(94, 29);
            btnBrowseEncrypted.TabIndex = 5;
            btnBrowseEncrypted.Text = "Browse...";
            btnBrowseEncrypted.UseVisualStyleBackColor = true;
            btnBrowseEncrypted.Click += btnBrowseEncrypted_Click;
            // 
            // txtEncryptedFile
            // 
            txtEncryptedFile.Location = new Point(114, 20);
            txtEncryptedFile.Name = "txtEncryptedFile";
            txtEncryptedFile.Size = new Size(195, 27);
            txtEncryptedFile.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 23);
            label5.Name = "label5";
            label5.Size = new Size(102, 20);
            label5.TabIndex = 3;
            label5.Text = "Encrypted File";
            // 
            // RsaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 348);
            Controls.Add(groupBox1);
            Controls.Add(txtInputFile);
            Controls.Add(numKeyBits);
            Name = "RsaForm";
            Text = "RsaForm";
            numKeyBits.ResumeLayout(false);
            numKeyBits.PerformLayout();
            txtInputFile.ResumeLayout(false);
            txtInputFile.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox numKeyBits;
        private ComboBox cbKeyBits;
        private TextBox txtKeyDetails;
        private Label label2;
        private Button btnGenerateKeys;
        private Label label1;
        private GroupBox txtInputFile;
        private TextBox txtInputFile1;
        private Label label3;
        private Button btnBrowseInput;
        private Label label4;
        private Button btnBrowseOutput;
        private TextBox txtOutputFile;
        private Button btnEncryptFile;
        private GroupBox groupBox1;
        private Button btnBrowseEncrypted;
        private TextBox txtEncryptedFile;
        private Label label5;
        private TextBox txtDecryptedFile;
        private Label label6;
        private Button btnBrowseDecrypted;
        private Button btnDecryptFile;
    }
}