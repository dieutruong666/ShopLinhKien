namespace ShopBanHangDienTu
{
    partial class FormKhachHang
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
            grpDSSP = new GroupBox();
            dataGridView1 = new DataGridView();
            colMakh = new DataGridViewTextBoxColumn();
            colHoten = new DataGridViewTextBoxColumn();
            colNgaysinh = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colDchi = new DataGridViewTextBoxColumn();
            label1 = new Label();
            grpThongtinsp = new GroupBox();
            dtBirth = new DateTimePicker();
            txtDchi = new TextBox();
            label2 = new Label();
            btnReset = new Button();
            txtSDT = new TextBox();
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
            txtMakh = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            txtsearch = new TextBox();
            btnSearch = new Button();
            grpDSSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            grpThongtinsp.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView1);
            grpDSSP.Location = new Point(318, 142);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(588, 518);
            grpDSSP.TabIndex = 26;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách khách hàng";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colMakh, colHoten, colNgaysinh, colSDT, colEmail, colDchi });
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(572, 483);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // colMakh
            // 
            colMakh.HeaderText = "Mã khách hàng";
            colMakh.Name = "colMakh";
            colMakh.Width = 80;
            // 
            // colHoten
            // 
            colHoten.HeaderText = "Họ tên";
            colHoten.Name = "colHoten";
            colHoten.Width = 160;
            // 
            // colNgaysinh
            // 
            colNgaysinh.HeaderText = "Ngày sinh";
            colNgaysinh.Name = "colNgaysinh";
            colNgaysinh.Width = 60;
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
            // colDchi
            // 
            colDchi.HeaderText = "Địa chỉ";
            colDchi.Name = "colDchi";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(231, 23);
            label1.Name = "label1";
            label1.Size = new Size(347, 45);
            label1.TabIndex = 25;
            label1.Text = "Thông tin khách hàng";
            // 
            // grpThongtinsp
            // 
            grpThongtinsp.Controls.Add(dtBirth);
            grpThongtinsp.Controls.Add(txtDchi);
            grpThongtinsp.Controls.Add(label2);
            grpThongtinsp.Controls.Add(btnReset);
            grpThongtinsp.Controls.Add(txtSDT);
            grpThongtinsp.Controls.Add(txtEmail);
            grpThongtinsp.Controls.Add(groupBox1);
            grpThongtinsp.Controls.Add(label8);
            grpThongtinsp.Controls.Add(label7);
            grpThongtinsp.Controls.Add(label6);
            grpThongtinsp.Controls.Add(label5);
            grpThongtinsp.Controls.Add(txtHoten);
            grpThongtinsp.Controls.Add(txtMakh);
            grpThongtinsp.Controls.Add(label4);
            grpThongtinsp.Controls.Add(label3);
            grpThongtinsp.Controls.Add(pictureBox1);
            grpThongtinsp.Location = new Point(8, 82);
            grpThongtinsp.Name = "grpThongtinsp";
            grpThongtinsp.Size = new Size(304, 424);
            grpThongtinsp.TabIndex = 24;
            grpThongtinsp.TabStop = false;
            grpThongtinsp.Text = "Thông tin khách hàng";
            // 
            // dtBirth
            // 
            dtBirth.Location = new Point(117, 126);
            dtBirth.Name = "dtBirth";
            dtBirth.Size = new Size(181, 23);
            dtBirth.TabIndex = 26;
            // 
            // txtDchi
            // 
            txtDchi.Location = new Point(117, 252);
            txtDchi.Name = "txtDchi";
            txtDchi.Size = new Size(181, 23);
            txtDchi.TabIndex = 25;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 255);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 24;
            label2.Text = "Địa chỉ:";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(223, 307);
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
            groupBox1.Location = new Point(67, 347);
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
            label8.Location = new Point(62, 212);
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
            label6.Location = new Point(29, 172);
            label6.Name = "label6";
            label6.Size = new Size(79, 15);
            label6.TabIndex = 11;
            label6.Text = "Số điện thoại:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 132);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 9;
            label5.Text = "Ngày sinh:";
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(117, 90);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(181, 23);
            txtHoten.TabIndex = 8;
            // 
            // txtMakh
            // 
            txtMakh.Location = new Point(117, 50);
            txtMakh.Name = "txtMakh";
            txtMakh.Size = new Size(181, 23);
            txtMakh.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 98);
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
            label3.Size = new Size(92, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã khách hàng:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSearch);
            groupBox2.Controls.Add(txtsearch);
            groupBox2.Location = new Point(318, 88);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(588, 50);
            groupBox2.TabIndex = 27;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tìm kiếm khách hàng";
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(6, 21);
            txtsearch.Name = "txtsearch";
            txtsearch.Size = new Size(254, 23);
            txtsearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(275, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // FormKhachHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 672);
            Controls.Add(groupBox2);
            Controls.Add(grpDSSP);
            Controls.Add(label1);
            Controls.Add(grpThongtinsp);
            Name = "FormKhachHang";
            Text = "FormKhachHang";
            Load += FormKhachHang_Load;
            grpDSSP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            grpThongtinsp.ResumeLayout(false);
            grpThongtinsp.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDSSP;
        private DataGridView dataGridView1;
        private Label label1;
        private GroupBox grpThongtinsp;
        private Button btnReset;
        private TextBox txtSDT;
        private TextBox txtEmail;
        private GroupBox groupBox1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtHoten;
        private TextBox txtMakh;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn colMakh;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colNgaysinh;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colDchi;
        private TextBox txtDchi;
        private Label label2;
        private DateTimePicker dtBirth;
        private GroupBox groupBox2;
        private Button btnSearch;
        private TextBox txtsearch;
    }
}