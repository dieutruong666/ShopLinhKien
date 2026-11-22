namespace ShopBanHangDienTu
{
    partial class FormChiTiet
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
            grpThongtinsp = new GroupBox();
            btnBack = new Button();
            textBox4 = new TextBox();
            label13 = new Label();
            textBox3 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label11 = new Label();
            grpThongtinsp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // grpThongtinsp
            // 
            grpThongtinsp.Controls.Add(btnBack);
            grpThongtinsp.Controls.Add(textBox4);
            grpThongtinsp.Controls.Add(label13);
            grpThongtinsp.Controls.Add(textBox3);
            grpThongtinsp.Controls.Add(label8);
            grpThongtinsp.Controls.Add(label7);
            grpThongtinsp.Controls.Add(textBox2);
            grpThongtinsp.Controls.Add(textBox1);
            grpThongtinsp.Controls.Add(label4);
            grpThongtinsp.Controls.Add(label3);
            grpThongtinsp.Controls.Add(pictureBox2);
            grpThongtinsp.Controls.Add(pictureBox1);
            grpThongtinsp.Location = new Point(64, 91);
            grpThongtinsp.Name = "grpThongtinsp";
            grpThongtinsp.Size = new Size(566, 569);
            grpThongtinsp.TabIndex = 5;
            grpThongtinsp.TabStop = false;
            grpThongtinsp.Text = "Thông tin sản phẩm";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(247, 455);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 55);
            btnBack.TabIndex = 22;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(115, 353);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(181, 23);
            textBox4.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(39, 356);
            label13.Name = "label13";
            label13.Size = new Size(57, 15);
            label13.TabIndex = 20;
            label13.Text = "Số lượng:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(115, 400);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(181, 23);
            textBox3.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(45, 403);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 14;
            label8.Text = "Đơn giá:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(597, 359);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 13;
            label7.Text = "label7";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(115, 301);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(403, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(115, 255);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(403, 23);
            textBox1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 304);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 6;
            label4.Text = "Tên sản phẩm:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 255);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã hóa đơn:";
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(78, 36);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(413, 184);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label11.Location = new Point(220, 21);
            label11.Name = "label11";
            label11.Size = new Size(260, 45);
            label11.TabIndex = 25;
            label11.Text = "Chi tiết hóa đơn";
            // 
            // FormChiTiet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(691, 672);
            Controls.Add(label11);
            Controls.Add(grpThongtinsp);
            Name = "FormChiTiet";
            Text = "FormChiTiet";
            Load += FormChiTiet_Load;
            grpThongtinsp.ResumeLayout(false);
            grpThongtinsp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongtinsp;
        private TextBox textBox5;
        private Button btnBack;
        private TextBox textBox4;
        private Label label13;
        private Label label10;
        private Label label9;
        private TextBox textBox3;
        private Label label8;
        private Label label7;
        private ComboBox comboBox3;
        private Label label6;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label11;
    }
}