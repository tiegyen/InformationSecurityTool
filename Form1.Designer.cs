namespace InformationSecurityTool
{
    partial class FormMain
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
            btnAes_Click = new Button();
            button2 = new Button();
            button3 = new Button();
            btnDes3Des_Click = new Button();
            SuspendLayout();
            // 
            // btnAes_Click
            // 
            btnAes_Click.Location = new Point(30, 27);
            btnAes_Click.Name = "btnAes_Click";
            btnAes_Click.Size = new Size(106, 59);
            btnAes_Click.TabIndex = 0;
            btnAes_Click.Text = "AES ";
            btnAes_Click.UseVisualStyleBackColor = true;
            btnAes_Click.Click += btnAes_Click_Click;
            // 
            // button2
            // 
            button2.Location = new Point(188, 92);
            button2.Name = "button2";
            button2.Size = new Size(137, 44);
            button2.TabIndex = 0;
            button2.Text = "Wallet & ECDSA";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(199, 27);
            button3.Name = "button3";
            button3.Size = new Size(106, 59);
            button3.TabIndex = 0;
            button3.Text = "RSA";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnDes3Des_Click
            // 
            btnDes3Des_Click.Location = new Point(12, 92);
            btnDes3Des_Click.Name = "btnDes3Des_Click";
            btnDes3Des_Click.Size = new Size(138, 42);
            btnDes3Des_Click.TabIndex = 0;
            btnDes3Des_Click.Text = "DES/TripleDES";
            btnDes3Des_Click.UseVisualStyleBackColor = true;
            btnDes3Des_Click.Click += btnDes3Des_Click_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 181);
            Controls.Add(btnDes3Des_Click);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnAes_Click);
            Name = "FormMain";
            Text = "Main Form";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAes_Click;
        private Button button2;
        private Button button3;
        private Button btnDes3Des_Click;
    }
}
