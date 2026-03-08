namespace FlyHunter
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
            lblInfo = new Label();
            label1 = new Label();
            lblExit = new Label();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInfo.BackColor = Color.Transparent;
            lblInfo.Font = new Font("Showcard Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfo.ForeColor = Color.DarkGray;
            lblInfo.Location = new Point(181, 9);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(404, 33);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Mouse ile Sinekleri Avla";
            lblInfo.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gray;
            label1.Location = new Point(213, 424);
            label1.Name = "label1";
            label1.Size = new Size(303, 26);
            label1.TabIndex = 2;
            label1.Text = "Çıkmak için çıkıs butonuna çift tıkla";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblExit
            // 
            lblExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblExit.AutoSize = true;
            lblExit.BackColor = Color.Red;
            lblExit.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.ForeColor = Color.White;
            lblExit.Location = new Point(-1, 415);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(88, 35);
            lblExit.TabIndex = 3;
            lblExit.Text = "Çıkıs";
            lblExit.DoubleClick += lblExit_DoubleClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(lblExit);
            Controls.Add(label1);
            Controls.Add(lblInfo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInfo;
        private Label label1;
        private Label lblExit;
    }
}
