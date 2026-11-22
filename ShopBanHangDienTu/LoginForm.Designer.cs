namespace ShopBanHangDienTu
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            label1 = new Label();
            linkRegister = new LinkLabel();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtCaptcha = new TextBox();
            btnLogin = new Button();
            pictCaptcha = new PictureBox();
            lblError = new Label();
            timerLockout = new System.Windows.Forms.Timer(components);
            label2 = new Label();
            pictureBox1 = new PictureBox();
            btnRecaptcha = new Button();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictCaptcha).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(-5, -1);
            label1.Name = "label1";
            label1.Size = new Size(527, 55);
            label1.TabIndex = 0;
            label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // linkRegister
            // 
            linkRegister.AutoSize = true;
            linkRegister.Location = new Point(163, 388);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(229, 20);
            linkRegister.TabIndex = 1;
            linkRegister.TabStop = true;
            linkRegister.Text = "Chưa có tài khoản? Đăng ký ngay";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(134, 86);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(335, 34);
            txtEmail.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(134, 152);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(335, 36);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += textBox2_TextChanged;
            // 
            // txtCaptcha
            // 
            txtCaptcha.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCaptcha.Location = new Point(30, 244);
            txtCaptcha.Multiline = true;
            txtCaptcha.Name = "txtCaptcha";
            txtCaptcha.Size = new Size(243, 36);
            txtCaptcha.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(175, 312);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(208, 56);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng Nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // pictCaptcha
            // 
            pictCaptcha.BackgroundImageLayout = ImageLayout.Stretch;
            pictCaptcha.Location = new Point(279, 244);
            pictCaptcha.Name = "pictCaptcha";
            pictCaptcha.Size = new Size(125, 36);
            pictCaptcha.TabIndex = 6;
            pictCaptcha.TabStop = false;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(262, 425);
            lblError.Name = "lblError";
            lblError.Size = new Size(23, 20);
            lblError.TabIndex = 7;
            lblError.Text = "\"\"";
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerLockout
            // 
            timerLockout.Interval = 1000;
            // 
            // label2
            // 
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 203);
            label2.Name = "label2";
            label2.Size = new Size(166, 36);
            label2.TabIndex = 8;
            label2.Text = "Nhập CaptCha:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(475, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(428, 464);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // btnRecaptcha
            // 
            btnRecaptcha.BackgroundImage = (Image)resources.GetObject("btnRecaptcha.BackgroundImage");
            btnRecaptcha.BackgroundImageLayout = ImageLayout.Stretch;
            btnRecaptcha.ImageAlign = ContentAlignment.MiddleRight;
            btnRecaptcha.Location = new Point(409, 234);
            btnRecaptcha.Name = "btnRecaptcha";
            btnRecaptcha.Size = new Size(59, 53);
            btnRecaptcha.TabIndex = 10;
            btnRecaptcha.UseVisualStyleBackColor = true;
            btnRecaptcha.Click += btnRecaptcha_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 86);
            label3.Name = "label3";
            label3.Size = new Size(86, 34);
            label3.TabIndex = 11;
            label3.Text = "Email:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 154);
            label4.Name = "label4";
            label4.Size = new Size(107, 34);
            label4.TabIndex = 12;
            label4.Text = "Mật Khẩu:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 460);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnRecaptcha);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(lblError);
            Controls.Add(pictCaptcha);
            Controls.Add(btnLogin);
            Controls.Add(txtCaptcha);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(linkRegister);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)pictCaptcha).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private LinkLabel linkRegister;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtCaptcha;
        private Button btnLogin;
        private PictureBox pictCaptcha;
        private Label lblError;
        private System.Windows.Forms.Timer timerLockout;
        private Label label2;
        private PictureBox pictureBox1;
        private Button btnRecaptcha;
        private Label label3;
        private Label label4;
    }
}