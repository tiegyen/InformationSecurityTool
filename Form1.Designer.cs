namespace InformationSecurityTool
{
    partial class Form1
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
            PanelHeader = new Panel();
            lblAppName = new Label();
            PanelContent1 = new Panel();
            lblAES = new Label();
            PanelContent2 = new Panel();
            lblRSA = new Label();
            PanelContent3 = new Panel();
            lblDES = new Label();
            PanelContent4 = new Panel();
            lblBitcoin = new Label();
            PanelHeader.SuspendLayout();
            PanelContent1.SuspendLayout();
            PanelContent2.SuspendLayout();
            PanelContent3.SuspendLayout();
            PanelContent4.SuspendLayout();
            SuspendLayout();
            // 
            // PanelHeader
            // 
            PanelHeader.BackColor = Color.FromArgb(24, 32, 46);
            PanelHeader.Controls.Add(lblAppName);
            PanelHeader.Dock = DockStyle.Top;
            PanelHeader.Location = new Point(0, 0);
            PanelHeader.Name = "PanelHeader";
            PanelHeader.Size = new Size(1182, 114);
            PanelHeader.TabIndex = 1;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.BackColor = Color.Transparent;
            lblAppName.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(363, 27);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(480, 54);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Information Security Tool";
            lblAppName.Click += lblAppName_Click;
            // 
            // PanelContent1
            // 
            PanelContent1.BackColor = Color.FromArgb(24, 32, 46);
            PanelContent1.Controls.Add(lblAES);
            PanelContent1.Location = new Point(119, 160);
            PanelContent1.Name = "PanelContent1";
            PanelContent1.Size = new Size(441, 186);
            PanelContent1.TabIndex = 2;
            PanelContent1.Paint += PanelContent1_Paint;
            // 
            // lblAES
            // 
            lblAES.AutoSize = true;
            lblAES.BackColor = Color.Transparent;
            lblAES.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAES.ForeColor = Color.White;
            lblAES.Location = new Point(136, 74);
            lblAES.Name = "lblAES";
            lblAES.Size = new Size(155, 46);
            lblAES.TabIndex = 0;
            lblAES.Text = "AES/DES";
            lblAES.Click += lblAES_Click;
            // 
            // PanelContent2
            // 
            PanelContent2.BackColor = Color.FromArgb(24, 32, 46);
            PanelContent2.Controls.Add(lblRSA);
            PanelContent2.Location = new Point(661, 160);
            PanelContent2.Name = "PanelContent2";
            PanelContent2.Size = new Size(441, 186);
            PanelContent2.TabIndex = 3;
            // 
            // lblRSA
            // 
            lblRSA.AutoSize = true;
            lblRSA.BackColor = Color.Transparent;
            lblRSA.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRSA.ForeColor = Color.White;
            lblRSA.Location = new Point(177, 74);
            lblRSA.Name = "lblRSA";
            lblRSA.Size = new Size(92, 46);
            lblRSA.TabIndex = 0;
            lblRSA.Text = "RSA ";
            // 
            // PanelContent3
            // 
            PanelContent3.BackColor = Color.FromArgb(24, 32, 46);
            PanelContent3.Controls.Add(lblDES);
            PanelContent3.Location = new Point(119, 414);
            PanelContent3.Name = "PanelContent3";
            PanelContent3.Size = new Size(441, 183);
            PanelContent3.TabIndex = 4;
            // 
            // lblDES
            // 
            lblDES.AutoSize = true;
            lblDES.BackColor = Color.Transparent;
            lblDES.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDES.ForeColor = Color.White;
            lblDES.Location = new Point(136, 73);
            lblDES.Name = "lblDES";
            lblDES.Size = new Size(175, 46);
            lblDES.TabIndex = 0;
            lblDES.Text = "Triple DES";
            lblDES.Click += lblDES_Click;
            // 
            // PanelContent4
            // 
            PanelContent4.BackColor = Color.FromArgb(24, 32, 46);
            PanelContent4.Controls.Add(lblBitcoin);
            PanelContent4.Location = new Point(661, 417);
            PanelContent4.Name = "PanelContent4";
            PanelContent4.Size = new Size(443, 180);
            PanelContent4.TabIndex = 5;
            // 
            // lblBitcoin
            // 
            lblBitcoin.AutoSize = true;
            lblBitcoin.BackColor = Color.Transparent;
            lblBitcoin.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBitcoin.ForeColor = Color.White;
            lblBitcoin.Location = new Point(123, 70);
            lblBitcoin.Name = "lblBitcoin";
            lblBitcoin.Size = new Size(216, 46);
            lblBitcoin.TabIndex = 0;
            lblBitcoin.Text = "Bitcoin Tools";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 36, 48);
            ClientSize = new Size(1182, 711);
            Controls.Add(PanelContent4);
            Controls.Add(PanelContent3);
            Controls.Add(PanelContent2);
            Controls.Add(PanelContent1);
            Controls.Add(PanelHeader);
            MinimumSize = new Size(1000, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Information Security Tool";
            PanelHeader.ResumeLayout(false);
            PanelHeader.PerformLayout();
            PanelContent1.ResumeLayout(false);
            PanelContent1.PerformLayout();
            PanelContent2.ResumeLayout(false);
            PanelContent2.PerformLayout();
            PanelContent3.ResumeLayout(false);
            PanelContent3.PerformLayout();
            PanelContent4.ResumeLayout(false);
            PanelContent4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel PanelHeader;
        private Panel PanelContent1;
        private Panel PanelContent2;
        private Panel PanelContent3;
        private Panel PanelContent4;
        private Label lblAppName;
        private Label lblAES;
        private Label lblRSA;
        private Label lblDES;
        private Label lblBitcoin;
    }
}
