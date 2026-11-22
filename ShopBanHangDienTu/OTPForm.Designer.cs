namespace ShopBanHangDienTu
{
    partial class OTPForm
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            lblEmail = new Label();
            lblResend = new Label();
            txtOtp1 = new TextBox();
            timerResend = new System.Windows.Forms.Timer(components);
            lblError = new Label();
            txtOtp2 = new TextBox();
            txtOtp3 = new TextBox();
            txtOtp4 = new TextBox();
            txtOtp5 = new TextBox();
            txtOtp6 = new TextBox();
            btnVerify = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.LightSalmon;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(-1, -3);
            label1.Name = "label1";
            label1.Size = new Size(479, 52);
            label1.TabIndex = 0;
            label1.Text = "XÁC THỰC OTP";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(12, 65);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(206, 68);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "OTP đã gửi đến:\r\n user@gmail.com";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResend
            // 
            lblResend.AutoSize = true;
            lblResend.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResend.Location = new Point(109, 295);
            lblResend.Name = "lblResend";
            lblResend.Size = new Size(137, 22);
            lblResend.TabIndex = 2;
            lblResend.Text = "Gửi lại sau: 59s";
            // 
            // txtOtp1
            // 
            txtOtp1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp1.Location = new Point(25, 152);
            txtOtp1.Multiline = true;
            txtOtp1.Name = "txtOtp1";
            txtOtp1.Size = new Size(51, 54);
            txtOtp1.TabIndex = 4;
            // 
            // timerResend
            // 
            timerResend.Interval = 1000;
            timerResend.Tick += timerResend_Tick;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(220, 336);
            lblError.Name = "lblError";
            lblError.Size = new Size(26, 22);
            lblError.TabIndex = 8;
            lblError.Text = "\"\"";
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtOtp2
            // 
            txtOtp2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp2.Location = new Point(95, 152);
            txtOtp2.Multiline = true;
            txtOtp2.Name = "txtOtp2";
            txtOtp2.Size = new Size(51, 54);
            txtOtp2.TabIndex = 9;
            // 
            // txtOtp3
            // 
            txtOtp3.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp3.Location = new Point(167, 152);
            txtOtp3.Multiline = true;
            txtOtp3.Name = "txtOtp3";
            txtOtp3.Size = new Size(51, 54);
            txtOtp3.TabIndex = 10;
            // 
            // txtOtp4
            // 
            txtOtp4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp4.Location = new Point(233, 152);
            txtOtp4.Multiline = true;
            txtOtp4.Name = "txtOtp4";
            txtOtp4.Size = new Size(51, 54);
            txtOtp4.TabIndex = 11;
            // 
            // txtOtp5
            // 
            txtOtp5.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp5.Location = new Point(300, 152);
            txtOtp5.Multiline = true;
            txtOtp5.Name = "txtOtp5";
            txtOtp5.Size = new Size(51, 54);
            txtOtp5.TabIndex = 12;
            // 
            // txtOtp6
            // 
            txtOtp6.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtp6.Location = new Point(368, 152);
            txtOtp6.Multiline = true;
            txtOtp6.Name = "txtOtp6";
            txtOtp6.Size = new Size(51, 54);
            txtOtp6.TabIndex = 13;
            // 
            // btnVerify
            // 
            btnVerify.BackColor = Color.FromArgb(255, 128, 0);
            btnVerify.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVerify.Location = new Point(167, 224);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new Size(128, 52);
            btnVerify.TabIndex = 14;
            btnVerify.Text = "Xác Thực";
            btnVerify.UseVisualStyleBackColor = false;
            btnVerify.Click += btnVerify_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(252, 295);
            label2.Name = "label2";
            label2.Size = new Size(67, 22);
            label2.TabIndex = 15;
            label2.Text = "Gửi lại";
            label2.Click += label2_Click;
            // 
            // OTPForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 367);
            Controls.Add(label2);
            Controls.Add(btnVerify);
            Controls.Add(txtOtp6);
            Controls.Add(txtOtp5);
            Controls.Add(txtOtp4);
            Controls.Add(txtOtp3);
            Controls.Add(txtOtp2);
            Controls.Add(lblError);
            Controls.Add(txtOtp1);
            Controls.Add(lblResend);
            Controls.Add(lblEmail);
            Controls.Add(label1);
            Name = "OTPForm";
            Text = "OTPForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblEmail;
        private Label lblResend;
        private TextBox txtOtp1;
        private System.Windows.Forms.Timer timerResend;
        private Label lblError;
        private TextBox txtOtp2;
        private TextBox txtOtp3;
        private TextBox txtOtp4;
        private TextBox txtOtp5;
        private TextBox txtOtp6;
        private Button btnVerify;
        private Label label2;
    }
}