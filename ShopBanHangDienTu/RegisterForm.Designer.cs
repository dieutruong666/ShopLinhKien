namespace ShopBanHangDienTu
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            lblError = new Label();
            btnRegister = new Button();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            linkLogin = new LinkLabel();
            label1 = new Label();
            txtConfirm = new TextBox();
            picLogo = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(269, 476);
            lblError.Name = "lblError";
            lblError.Size = new Size(26, 22);
            lblError.TabIndex = 14;
            lblError.Text = "\"\"";
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(172, 357);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(208, 56);
            btnRegister.TabIndex = 13;
            btnRegister.Text = "Đăng ký";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(195, 243);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(351, 38);
            txtPassword.TabIndex = 11;
            txtPassword.Text = "Mật khẩu:";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(195, 186);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(351, 37);
            txtEmail.TabIndex = 10;
            txtEmail.Text = "Email:";
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLogin.Location = new Point(161, 429);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(235, 22);
            linkLogin.TabIndex = 9;
            linkLogin.TabStop = true;
            linkLogin.Text = "Đẫ có tài khoản? Đăng Nhập";
            // 
            // label1
            // 
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1, -1);
            label1.Name = "label1";
            label1.Size = new Size(517, 55);
            label1.TabIndex = 8;
            label1.Text = "ĐĂNG KÝ TÀI KHOẢN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtConfirm
            // 
            txtConfirm.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConfirm.Location = new Point(195, 300);
            txtConfirm.Multiline = true;
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(351, 38);
            txtConfirm.TabIndex = 15;
            txtConfirm.Text = "Nhập lại mật khẩu:";
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // picLogo
            // 
            picLogo.BackgroundImage = (Image)resources.GetObject("picLogo.BackgroundImage");
            picLogo.BackgroundImageLayout = ImageLayout.Stretch;
            picLogo.Location = new Point(82, 94);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(94, 77);
            picLogo.TabIndex = 16;
            picLogo.TabStop = false;
            // 
            // label4
            // 
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(69, 243);
            label4.Name = "label4";
            label4.Size = new Size(107, 34);
            label4.TabIndex = 18;
            label4.Text = "Mật Khẩu:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(103, 189);
            label3.Name = "label3";
            label3.Size = new Size(86, 34);
            label3.TabIndex = 17;
            label3.Text = "Email:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(1, 295);
            label2.Name = "label2";
            label2.Size = new Size(188, 38);
            label2.TabIndex = 19;
            label2.Text = "Nhập lại mật khẩu:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 507);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(picLogo);
            Controls.Add(txtConfirm);
            Controls.Add(lblError);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(linkLogin);
            Controls.Add(label1);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblError;
        private Button btnRegister;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private LinkLabel linkLogin;
        private Label label1;
        private TextBox txtConfirm;
        private PictureBox picLogo;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}