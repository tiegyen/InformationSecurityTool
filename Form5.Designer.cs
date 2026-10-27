namespace InformationSecurityTool
{
    partial class Bitcoin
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
            lblPrivateKey = new Label();
            rtbPriavteKey = new RichTextBox();
            btnGenerateKey = new Button();
            ckbShowHide = new CheckBox();
            lblPublicKey = new Label();
            richTextBox1 = new RichTextBox();
            btnCopy = new Button();
            lblBitAddress = new Label();
            rtbBitAddress = new RichTextBox();
            btnCopyAdd = new Button();
            SuspendLayout();
            // 
            // lblPrivateKey
            // 
            lblPrivateKey.AutoSize = true;
            lblPrivateKey.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrivateKey.ForeColor = Color.White;
            lblPrivateKey.Location = new Point(12, 9);
            lblPrivateKey.Name = "lblPrivateKey";
            lblPrivateKey.Size = new Size(113, 28);
            lblPrivateKey.TabIndex = 0;
            lblPrivateKey.Text = "Private Key";
            // 
            // rtbPriavteKey
            // 
            rtbPriavteKey.Location = new Point(12, 40);
            rtbPriavteKey.Name = "rtbPriavteKey";
            rtbPriavteKey.Size = new Size(697, 42);
            rtbPriavteKey.TabIndex = 1;
            rtbPriavteKey.Text = "";
            rtbPriavteKey.TextChanged += rtbPriavteKey_TextChanged;
            // 
            // btnGenerateKey
            // 
            btnGenerateKey.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateKey.Location = new Point(143, 98);
            btnGenerateKey.Name = "btnGenerateKey";
            btnGenerateKey.Size = new Size(157, 29);
            btnGenerateKey.TabIndex = 2;
            btnGenerateKey.Text = "Generate Key";
            btnGenerateKey.UseVisualStyleBackColor = true;
            btnGenerateKey.Click += btnGenerateKey_Click;
            // 
            // ckbShowHide
            // 
            ckbShowHide.AutoSize = true;
            ckbShowHide.BackColor = Color.White;
            ckbShowHide.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ckbShowHide.ForeColor = Color.Black;
            ckbShowHide.Location = new Point(369, 100);
            ckbShowHide.Name = "ckbShowHide";
            ckbShowHide.Size = new Size(117, 27);
            ckbShowHide.TabIndex = 3;
            ckbShowHide.Text = "Show/Hide";
            ckbShowHide.UseVisualStyleBackColor = false;
            ckbShowHide.CheckedChanged += ckbShowHide_CheckedChanged;
            // 
            // lblPublicKey
            // 
            lblPublicKey.AutoSize = true;
            lblPublicKey.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPublicKey.ForeColor = Color.White;
            lblPublicKey.Location = new Point(12, 136);
            lblPublicKey.Name = "lblPublicKey";
            lblPublicKey.Size = new Size(89, 23);
            lblPublicKey.TabIndex = 4;
            lblPublicKey.Text = "Public Key";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 162);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(360, 35);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(399, 168);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(182, 29);
            btnCopy.TabIndex = 6;
            btnCopy.Text = "Copy Public Key";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // lblBitAddress
            // 
            lblBitAddress.AutoSize = true;
            lblBitAddress.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBitAddress.ForeColor = Color.White;
            lblBitAddress.Location = new Point(12, 256);
            lblBitAddress.Name = "lblBitAddress";
            lblBitAddress.Size = new Size(127, 23);
            lblBitAddress.TabIndex = 7;
            lblBitAddress.Text = "Bitcoin Address";
            // 
            // rtbBitAddress
            // 
            rtbBitAddress.Location = new Point(12, 282);
            rtbBitAddress.Name = "rtbBitAddress";
            rtbBitAddress.Size = new Size(360, 39);
            rtbBitAddress.TabIndex = 8;
            rtbBitAddress.Text = "";
            rtbBitAddress.TextChanged += rtbBitAddress_TextChanged;
            // 
            // btnCopyAdd
            // 
            btnCopyAdd.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopyAdd.Location = new Point(399, 292);
            btnCopyAdd.Name = "btnCopyAdd";
            btnCopyAdd.Size = new Size(146, 29);
            btnCopyAdd.TabIndex = 9;
            btnCopyAdd.Text = "Copy Address";
            btnCopyAdd.UseVisualStyleBackColor = true;
            btnCopyAdd.Click += btnCopyAdd_Click;
            // 
            // Bitcoin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 36, 48);
            ClientSize = new Size(800, 450);
            Controls.Add(btnCopyAdd);
            Controls.Add(rtbBitAddress);
            Controls.Add(lblBitAddress);
            Controls.Add(btnCopy);
            Controls.Add(richTextBox1);
            Controls.Add(lblPublicKey);
            Controls.Add(ckbShowHide);
            Controls.Add(btnGenerateKey);
            Controls.Add(rtbPriavteKey);
            Controls.Add(lblPrivateKey);
            Name = "Bitcoin";
            Text = "Bitcoin ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrivateKey;
        private RichTextBox rtbPriavteKey;
        private Button btnGenerateKey;
        private CheckBox ckbShowHide;
        private Label lblPublicKey;
        private RichTextBox richTextBox1;
        private Button btnCopy;
        private Label lblBitAddress;
        private RichTextBox rtbBitAddress;
        private Button btnCopyAdd;
    }
}