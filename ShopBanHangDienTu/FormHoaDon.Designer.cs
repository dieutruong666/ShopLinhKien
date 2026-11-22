namespace ShopBanHangDienTu
{
    partial class FormHoaDon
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
            textBox5 = new TextBox();
            btnXemchitiet = new Button();
            txtSDT = new TextBox();
            label13 = new Label();
            label10 = new Label();
            dataGridView1 = new DataGridView();
            textBox3 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            btnThem = new Button();
            btnXoa = new Button();
            label5 = new Label();
            txtMahd = new TextBox();
            label4 = new Label();
            btnSua = new Button();
            label3 = new Label();
            btnReset = new Button();
            grpDSSP = new GroupBox();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            grpThongtinsp = new GroupBox();
            textBox4 = new TextBox();
            txtTenKH = new TextBox();
            label9 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            txtTongtien = new TextBox();
            dateTimePicker3 = new DateTimePicker();
            label1 = new Label();
            colMaHD = new DataGridViewTextBoxColumn();
            colNgaylap = new DataGridViewTextBoxColumn();
            colTongtien = new DataGridViewTextBoxColumn();
            colTenngnhan = new DataGridViewTextBoxColumn();
            colDchigh = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colGhichu = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            grpDSSP.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpThongtinsp.SuspendLayout();
            SuspendLayout();
            // 
            // textBox5
            // 
            textBox5.Location = new Point(107, 349);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.ScrollBars = ScrollBars.Vertical;
            textBox5.Size = new Size(181, 80);
            textBox5.TabIndex = 23;
            // 
            // btnXemchitiet
            // 
            btnXemchitiet.Location = new Point(119, 562);
            btnXemchitiet.Name = "btnXemchitiet";
            btnXemchitiet.Size = new Size(111, 22);
            btnXemchitiet.TabIndex = 22;
            btnXemchitiet.Text = "Xem chi tiết";
            btnXemchitiet.UseVisualStyleBackColor = true;
            btnXemchitiet.Click += btnXemchitiet_Click;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(107, 310);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(181, 23);
            txtSDT.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(11, 313);
            label13.Name = "label13";
            label13.Size = new Size(79, 15);
            label13.TabIndex = 20;
            label13.Text = "Số điện thoại:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(40, 349);
            label10.Name = "label10";
            label10.Size = new Size(54, 15);
            label10.TabIndex = 18;
            label10.Text = "Ghi chú: ";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colMaHD, colNgaylap, colTongtien, colTenngnhan, colDchigh, colSDT, colGhichu });
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(572, 575);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(107, 271);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(181, 23);
            textBox3.TabIndex = 15;

            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 274);
            label8.Name = "label8";
            label8.Size = new Size(72, 15);
            label8.TabIndex = 14;
            label8.Text = "Địa chỉ giao:";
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
            label6.Location = new Point(2, 233);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 11;
            label6.Text = "Tên người nhận:";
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 195);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 9;
            label5.Text = "Tổng tiền:";
            // 
            // txtMahd
            // 
            txtMahd.Location = new Point(107, 35);
            txtMahd.Name = "txtMahd";
            txtMahd.Size = new Size(181, 23);
            txtMahd.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 154);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 6;
            label4.Text = "Ngày lập:";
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 38);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã hóa đơn:";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(236, 562);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 22);
            btnReset.TabIndex = 10;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView1);
            grpDSSP.Location = new Point(318, 69);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(588, 609);
            grpDSSP.TabIndex = 9;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách hóa đơn";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(81, 608);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(231, 70);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tác vụ";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // grpThongtinsp
            // 
            grpThongtinsp.Controls.Add(textBox4);
            grpThongtinsp.Controls.Add(txtTenKH);
            grpThongtinsp.Controls.Add(label9);
            grpThongtinsp.Controls.Add(label2);
            grpThongtinsp.Controls.Add(textBox1);
            grpThongtinsp.Controls.Add(txtTongtien);
            grpThongtinsp.Controls.Add(dateTimePicker3);
            grpThongtinsp.Controls.Add(textBox5);
            grpThongtinsp.Controls.Add(txtSDT);
            grpThongtinsp.Controls.Add(label13);
            grpThongtinsp.Controls.Add(label10);
            grpThongtinsp.Controls.Add(textBox3);
            grpThongtinsp.Controls.Add(label8);
            grpThongtinsp.Controls.Add(label7);
            grpThongtinsp.Controls.Add(label6);
            grpThongtinsp.Controls.Add(label5);
            grpThongtinsp.Controls.Add(txtMahd);
            grpThongtinsp.Controls.Add(label4);
            grpThongtinsp.Controls.Add(label3);
            grpThongtinsp.Controls.Add(pictureBox1);
            grpThongtinsp.Location = new Point(8, 69);
            grpThongtinsp.Name = "grpThongtinsp";
            grpThongtinsp.Size = new Size(304, 487);
            grpThongtinsp.TabIndex = 8;
            grpThongtinsp.TabStop = false;
            grpThongtinsp.Text = "Thông tin hóa đơn";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(107, 111);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(181, 23);
            textBox4.TabIndex = 30;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(107, 72);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(181, 23);
            txtTenKH.TabIndex = 29;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 113);
            label9.Name = "label9";
            label9.Size = new Size(83, 15);
            label9.TabIndex = 28;
            label9.Text = "Tên nhân viên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 74);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 27;
            label2.Text = "Tên khách hàng:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(107, 230);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(181, 23);
            textBox1.TabIndex = 26;
            // 
            // txtTongtien
            // 
            txtTongtien.Location = new Point(107, 192);
            txtTongtien.Name = "txtTongtien";
            txtTongtien.Size = new Size(181, 23);
            txtTongtien.TabIndex = 25;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(107, 154);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(181, 23);
            dateTimePicker3.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(288, 6);
            label1.Name = "label1";
            label1.Size = new Size(299, 45);
            label1.TabIndex = 7;
            label1.Text = "Thông tin hóa đơn";
            // 
            // colMaHD
            // 
            colMaHD.HeaderText = "Mã hóa đơn";
            colMaHD.Name = "colMaHD";
            colMaHD.Width = 80;
            // 
            // colNgaylap
            // 
            colNgaylap.HeaderText = "Ngày lập";
            colNgaylap.Name = "colNgaylap";
            colNgaylap.Width = 80;
            // 
            // colTongtien
            // 
            colTongtien.HeaderText = "Tổng tiền";
            colTongtien.Name = "colTongtien";
            // 
            // colTenngnhan
            // 
            colTenngnhan.HeaderText = "Tên người nhận";
            colTenngnhan.Name = "colTenngnhan";
            colTenngnhan.Width = 120;
            // 
            // colDchigh
            // 
            colDchigh.HeaderText = "Địa chỉ giao hàng";
            colDchigh.Name = "colDchigh";
            // 
            // colSDT
            // 
            colSDT.HeaderText = "Số điện thoại";
            colSDT.Name = "colSDT";
            colSDT.Width = 120;
            // 
            // colGhichu
            // 
            colGhichu.HeaderText = "Ghi chú";
            colGhichu.Name = "colGhichu";
            colGhichu.Width = 40;
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 690);
            Controls.Add(groupBox1);
            Controls.Add(btnReset);
            Controls.Add(grpDSSP);
            Controls.Add(grpThongtinsp);
            Controls.Add(label1);
            Controls.Add(btnXemchitiet);
            Name = "FormHoaDon";
            Text = "FormHoaDon";
            Load += FormHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            grpDSSP.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpThongtinsp.ResumeLayout(false);
            grpThongtinsp.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox5;
        private Button btnXemchitiet;
        private TextBox txtSDT;
        private Label label13;
        private Label label10;
        private DataGridView dataGridView1;
        private TextBox textBox3;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button btnThem;
        private Button btnXoa;
        private Label label5;
        private TextBox txtMahd;
        private Label label4;
        private Button btnSua;
        private Label label3;
        private Button btnReset;
        private GroupBox grpDSSP;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private GroupBox grpThongtinsp;
        private Label label1;
        private DateTimePicker dateTimePicker3;
        private TextBox textBox1;
        private TextBox txtTongtien;
        private TextBox textBox4;
        private TextBox txtTenKH;
        private Label label9;
        private Label label2;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colNgaylap;
        private DataGridViewTextBoxColumn colTongtien;
        private DataGridViewTextBoxColumn colTenngnhan;
        private DataGridViewTextBoxColumn colDchigh;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colGhichu;
    }
}