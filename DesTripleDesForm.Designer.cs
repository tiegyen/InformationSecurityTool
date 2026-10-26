namespace InformationSecurityTool
{
    partial class DesTripleDesForm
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
            cbAlgorithm = new ComboBox();
            txtPlaintext = new Label();
            txtPlaintext1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtKey = new TextBox();
            label3 = new Label();
            txtResult = new TextBox();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            SuspendLayout();
            // 
            // cbAlgorithm
            // 
            cbAlgorithm.FormattingEnabled = true;
            cbAlgorithm.Items.AddRange(new object[] { "DES", "TripleDES" });
            cbAlgorithm.Location = new Point(12, 167);
            cbAlgorithm.Name = "cbAlgorithm";
            cbAlgorithm.Size = new Size(151, 28);
            cbAlgorithm.TabIndex = 0;
            cbAlgorithm.Text = "Algorithm";
            cbAlgorithm.SelectedIndexChanged += cbAlgorithm_SelectedIndexChanged;
            // 
            // txtPlaintext
            // 
            txtPlaintext.AutoSize = true;
            txtPlaintext.Location = new Point(12, 32);
            txtPlaintext.Name = "txtPlaintext";
            txtPlaintext.Size = new Size(66, 20);
            txtPlaintext.TabIndex = 1;
            txtPlaintext.Text = "Plaintext";
            // 
            // txtPlaintext1
            // 
            txtPlaintext1.Location = new Point(104, 29);
            txtPlaintext1.Multiline = true;
            txtPlaintext1.Name = "txtPlaintext1";
            txtPlaintext1.Size = new Size(457, 34);
            txtPlaintext1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 3;
            label1.Text = "Secret Key ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 126);
            label2.Name = "label2";
            label2.Size = new Size(461, 20);
            label2.TabIndex = 4;
            label2.Text = "(DES requires >= 8 characters; 3DES handles padding automatically)";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(104, 75);
            txtKey.Multiline = true;
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(457, 34);
            txtKey.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(261, 175);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 6;
            label3.Text = "Result";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(261, 198);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(283, 178);
            txtResult.TabIndex = 7;
            // 
            // btnEncrypt
            // 
            btnEncrypt.Location = new Point(12, 347);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(94, 29);
            btnEncrypt.TabIndex = 8;
            btnEncrypt.Text = "Encrypt";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(127, 347);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(94, 29);
            btnDecrypt.TabIndex = 8;
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // DesTripleDesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(598, 388);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Controls.Add(txtResult);
            Controls.Add(label3);
            Controls.Add(txtKey);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPlaintext1);
            Controls.Add(txtPlaintext);
            Controls.Add(cbAlgorithm);
            Name = "DesTripleDesForm";
            Text = "DesTripleDesForm";
            Load += DesTripleDesForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbAlgorithm;
        private Label txtPlaintext;
        private TextBox txtPlaintext1;
        private Label label1;
        private Label label2;
        private TextBox txtKey;
        private Label label3;
        private TextBox txtResult;
        private Button btnEncrypt;
        private Button btnDecrypt;
    }
}