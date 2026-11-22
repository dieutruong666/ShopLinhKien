namespace ShopBanHangDienTu
{
    partial class FormNhanVien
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
            btnReset = new Button();
            txtSDT = new TextBox();
            txtCV = new TextBox();
            txtEmail = new TextBox();
            groupBox1 = new GroupBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtHoten = new TextBox();
            txtManv = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            grpDSSP = new GroupBox();
            dataGridView1 = new DataGridView();
            colManv = new DataGridViewTextBoxColumn();
            colHoten = new DataGridViewTextBoxColumn();
            colCV = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            grpThongtinsp.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpDSSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // grpThongtinsp
            // 
            grpThongtinsp.Controls.Add(btnReset);
            grpThongtinsp.Controls.Add(txtSDT);
            grpThongtinsp.Controls.Add(txtCV);
            grpThongtinsp.Controls.Add(txtEmail);
            grpThongtinsp.Controls.Add(groupBox1);
            grpThongtinsp.Controls.Add(label8);
            grpThongtinsp.Controls.Add(label7);
            grpThongtinsp.Controls.Add(label6);
            grpThongtinsp.Controls.Add(label5);
            grpThongtinsp.Controls.Add(txtHoten);
            grpThongtinsp.Controls.Add(txtManv);
            grpThongtinsp.Controls.Add(label4);
            grpThongtinsp.Controls.Add(label3);
            grpThongtinsp.Controls.Add(pictureBox1);
            grpThongtinsp.Location = new Point(12, 68);
            grpThongtinsp.Name = "grpThongtinsp";
            grpThongtinsp.Size = new Size(304, 379);
            grpThongtinsp.TabIndex = 5;
            grpThongtinsp.TabStop = false;
            grpThongtinsp.Text = "Thông tin nhân viên";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(223, 248);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 7;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(117, 168);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(181, 23);
            txtSDT.TabIndex = 23;
            // 
            // txtCV
            // 
            txtCV.Location = new Point(117, 129);
            txtCV.Name = "txtCV";
            txtCV.Size = new Size(181, 23);
            txtCV.TabIndex = 22;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(117, 209);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(181, 23);
            txtEmail.TabIndex = 15;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(67, 289);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(231, 71);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tác vụ";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(146, 34);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(60, 23);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(80, 34);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(60, 23);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(14, 34);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(60, 23);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(59, 212);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 14;
            label8.Text = "Email:";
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 176);
            label6.Name = "label6";
            label6.Size = new Size(79, 15);
            label6.TabIndex = 11;
            label6.Text = "Số điện thoại:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 133);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 9;
            label5.Text = "Chức vụ:";
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(117, 90);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(181, 23);
            txtHoten.TabIndex = 8;
            // 
            // txtManv
            // 
            txtManv.Location = new Point(117, 50);
            txtManv.Name = "txtManv";
            txtManv.Size = new Size(181, 23);
            txtManv.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 96);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 6;
            label4.Text = "Họ tên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 53);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã nhân viên:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(256, 9);
            label1.Name = "label1";
            label1.Size = new Size(320, 45);
            label1.TabIndex = 22;
            label1.Text = "Thông tin nhân viên";
            // 
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView1);
            grpDSSP.Location = new Point(322, 68);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(588, 567);
            grpDSSP.TabIndex = 23;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách nhân viên";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colManv, colHoten, colCV, colSDT, colEmail });
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(572, 483);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // colManv
            // 
            colManv.HeaderText = "Mã nhân viên";
            colManv.Name = "colManv";
            colManv.Width = 80;
            // 
            // colHoten
            // 
            colHoten.HeaderText = "Họ tên";
            colHoten.Name = "colHoten";
            colHoten.Width = 160;
            // 
            // colCV
            // 
            colCV.HeaderText = "Chức vụ";
            colCV.Name = "colCV";
            colCV.Width = 60;
            // 
            // colSDT
            // 
            colSDT.HeaderText = "Số điện thoại";
            colSDT.Name = "colSDT";
            colSDT.Width = 60;
            // 
            // colEmail
            // 
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.Width = 120;
            // 
            // FormNhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 672);
            Controls.Add(grpDSSP);
            Controls.Add(label1);
            Controls.Add(grpThongtinsp);
            Name = "FormNhanVien";
            Text = "FormNhanVien";
            Load += FormNhanVien_Load;
            grpThongtinsp.ResumeLayout(false);
            grpThongtinsp.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpDSSP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongtinsp;
        private TextBox txtEmail;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtHoten;
        private TextBox txtManv;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label1;
        private GroupBox grpDSSP;
        private GroupBox groupBox1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dataGridView1;
        private Button btnReset;
        private DataGridViewTextBoxColumn colManv;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colCV;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colEmail;
        private TextBox txtSDT;
        private TextBox txtCV;
    }
}