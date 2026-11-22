namespace ShopBanHangDienTu
{
    partial class FormThanhToan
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
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dtBirth = new DateTimePicker();
            btnReset = new Button();
            grpDSSP = new GroupBox();
            dataGridView1 = new DataGridView();
            colMatt = new DataGridViewTextBoxColumn();
            colHt = new DataGridViewTextBoxColumn();
            colNgaytt = new DataGridViewTextBoxColumn();
            colSotien = new DataGridViewTextBoxColumn();
            grpThongtinsp = new GroupBox();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtHT = new TextBox();
            txtMatt = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtst = new TextBox();
            grpDSSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            grpThongtinsp.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            // dtBirth
            // 
            dtBirth.Location = new Point(117, 126);
            dtBirth.Name = "dtBirth";
            dtBirth.Size = new Size(181, 23);
            dtBirth.TabIndex = 26;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(223, 211);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 7;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView1);
            grpDSSP.Location = new Point(344, 77);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(588, 518);
            grpDSSP.TabIndex = 30;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách phương thức thanh toán";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colMatt, colHt, colNgaytt, colSotien });
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(516, 483);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // colMatt
            // 
            colMatt.HeaderText = "Mã thanh toán";
            colMatt.Name = "colMatt";
            colMatt.Width = 80;
            // 
            // colHt
            // 
            colHt.HeaderText = "Hình thức";
            colHt.Name = "colHt";
            colHt.Width = 160;
            // 
            // colNgaytt
            // 
            colNgaytt.HeaderText = "Ngày thanh toán";
            colNgaytt.Name = "colNgaytt";
            colNgaytt.Width = 120;
            // 
            // colSotien
            // 
            colSotien.HeaderText = "Số tiền";
            colSotien.Name = "colSotien";
            // 
            // grpThongtinsp
            // 
            grpThongtinsp.Controls.Add(txtst);
            grpThongtinsp.Controls.Add(dtBirth);
            grpThongtinsp.Controls.Add(btnReset);
            grpThongtinsp.Controls.Add(groupBox1);
            grpThongtinsp.Controls.Add(label7);
            grpThongtinsp.Controls.Add(label6);
            grpThongtinsp.Controls.Add(label5);
            grpThongtinsp.Controls.Add(txtHT);
            grpThongtinsp.Controls.Add(txtMatt);
            grpThongtinsp.Controls.Add(label4);
            grpThongtinsp.Controls.Add(label3);
            grpThongtinsp.Controls.Add(pictureBox1);
            grpThongtinsp.Location = new Point(34, 77);
            grpThongtinsp.Name = "grpThongtinsp";
            grpThongtinsp.Size = new Size(304, 424);
            grpThongtinsp.TabIndex = 28;
            grpThongtinsp.TabStop = false;
            grpThongtinsp.Text = "Thông tin phương thức";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(67, 258);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(231, 71);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tác vụ";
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
            label6.Location = new Point(62, 171);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 11;
            label6.Text = "Số tiền:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 129);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 9;
            label5.Text = "Ngày thanh toán:";
            // 
            // txtHT
            // 
            txtHT.Location = new Point(117, 90);
            txtHT.Name = "txtHT";
            txtHT.Size = new Size(181, 23);
            txtHT.TabIndex = 8;
            // 
            // txtMatt
            // 
            txtMatt.Location = new Point(117, 50);
            txtMatt.Name = "txtMatt";
            txtMatt.Size = new Size(181, 23);
            txtMatt.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 93);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 6;
            label4.Text = "Hình thức:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 53);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã thanh toán:";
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
            label1.Location = new Point(221, 9);
            label1.Name = "label1";
            label1.Size = new Size(387, 45);
            label1.TabIndex = 29;
            label1.Text = "Phương thức thanh toán";
            // 
            // txtst
            // 
            txtst.Location = new Point(117, 168);
            txtst.Name = "txtst";
            txtst.Size = new Size(181, 23);
            txtst.TabIndex = 27;
            // 
            // FormThanhToan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 672);
            Controls.Add(grpDSSP);
            Controls.Add(grpThongtinsp);
            Controls.Add(label1);
            Name = "FormThanhToan";
            Text = "FormThanhToan";
            Load += FormThanhToan_Load;
            grpDSSP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            grpThongtinsp.ResumeLayout(false);
            grpThongtinsp.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DateTimePicker dtBirth;
        private TextBox txtDchi;
        private Label label2;
        private Button btnReset;
        private TextBox txtSDT;
        private TextBox txtEmail;
        private GroupBox grpDSSP;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colMakh;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colNgaysinh;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colDchi;
        private GroupBox grpThongtinsp;
        private GroupBox groupBox1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtHT;
        private TextBox txtMatt;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridViewTextBoxColumn colMatt;
        private DataGridViewTextBoxColumn colHt;
        private DataGridViewTextBoxColumn colNgaytt;
        private DataGridViewTextBoxColumn colSotien;
        private TextBox txtst;
    }
}