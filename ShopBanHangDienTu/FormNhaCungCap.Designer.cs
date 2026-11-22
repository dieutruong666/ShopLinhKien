namespace ShopBanHangDienTu
{
    partial class FormNhaCungCap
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
            label1 = new Label();
            grpThongtinnhacc = new GroupBox();
            txtSdt = new TextBox();
            btnReset = new Button();
            groupBox1 = new GroupBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtDiachi = new TextBox();
            txtEmail = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtTenNCC = new TextBox();
            txtMaNCC = new TextBox();
            label4 = new Label();
            label3 = new Label();
            cboLoai = new ComboBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            grpDSSP = new GroupBox();
            dataGridView2 = new DataGridView();
            colMancc = new DataGridViewTextBoxColumn();
            colTenncc = new DataGridViewTextBoxColumn();
            colDiachi = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            grpThongtinnhacc.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpDSSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(283, 9);
            label1.Name = "label1";
            label1.Size = new Size(373, 45);
            label1.TabIndex = 4;
            label1.Text = "Thông tin nhà cung cấp";
            // 
            // grpThongtinnhacc
            // 
            grpThongtinnhacc.Controls.Add(txtSdt);
            grpThongtinnhacc.Controls.Add(btnReset);
            grpThongtinnhacc.Controls.Add(groupBox1);
            grpThongtinnhacc.Controls.Add(txtDiachi);
            grpThongtinnhacc.Controls.Add(txtEmail);
            grpThongtinnhacc.Controls.Add(label8);
            grpThongtinnhacc.Controls.Add(label7);
            grpThongtinnhacc.Controls.Add(label6);
            grpThongtinnhacc.Controls.Add(label5);
            grpThongtinnhacc.Controls.Add(txtTenNCC);
            grpThongtinnhacc.Controls.Add(txtMaNCC);
            grpThongtinnhacc.Controls.Add(label4);
            grpThongtinnhacc.Controls.Add(label3);
            grpThongtinnhacc.Controls.Add(cboLoai);
            grpThongtinnhacc.Controls.Add(label2);
            grpThongtinnhacc.Controls.Add(pictureBox1);
            grpThongtinnhacc.Location = new Point(12, 70);
            grpThongtinnhacc.Name = "grpThongtinnhacc";
            grpThongtinnhacc.Size = new Size(304, 415);
            grpThongtinnhacc.TabIndex = 5;
            grpThongtinnhacc.TabStop = false;
            grpThongtinnhacc.Text = "Thông tin nhà cung cấp";
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(114, 197);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(181, 23);
            txtSdt.TabIndex = 23;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(220, 291);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 6;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(67, 338);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(231, 71);
            groupBox1.TabIndex = 7;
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
            // txtDiachi
            // 
            txtDiachi.Location = new Point(114, 156);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(181, 23);
            txtDiachi.TabIndex = 22;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(114, 238);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(181, 23);
            txtEmail.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(69, 241);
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
            label6.Location = new Point(29, 200);
            label6.Name = "label6";
            label6.Size = new Size(79, 15);
            label6.TabIndex = 11;
            label6.Text = "Số điện thoại:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(62, 159);
            label5.Name = "label5";
            label5.Size = new Size(46, 15);
            label5.TabIndex = 9;
            label5.Text = "Địa chỉ:";
            // 
            // txtTenNCC
            // 
            txtTenNCC.Location = new Point(114, 120);
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(181, 23);
            txtTenNCC.TabIndex = 8;
            // 
            // txtMaNCC
            // 
            txtMaNCC.Location = new Point(114, 80);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(181, 23);
            txtMaNCC.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 123);
            label4.Name = "label4";
            label4.Size = new Size(103, 15);
            label4.TabIndex = 6;
            label4.Text = "Tên nhà cung cấp:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 83);
            label3.Name = "label3";
            label3.Size = new Size(102, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã nhà cung cấp:";
            // 
            // cboLoai
            // 
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(114, 38);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(181, 23);
            cboLoai.TabIndex = 3;
            cboLoai.SelectedIndexChanged += cboLoai_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 41);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 2;
            label2.Text = "Loại sản phẩm:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView2);
            grpDSSP.Location = new Point(322, 70);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(588, 522);
            grpDSSP.TabIndex = 8;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách nhà cung cấp";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { colMancc, colTenncc, colDiachi, colSDT, colEmail });
            dataGridView2.Location = new Point(6, 22);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowTemplate.Height = 25;
            dataGridView2.Size = new Size(572, 483);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // colMancc
            // 
            colMancc.HeaderText = "Mã nhà cung cấp";
            colMancc.Name = "colMancc";
            colMancc.Width = 60;
            // 
            // colTenncc
            // 
            colTenncc.HeaderText = "Tên nhà cung cấp";
            colTenncc.Name = "colTenncc";
            colTenncc.Width = 160;
            // 
            // colDiachi
            // 
            colDiachi.HeaderText = "Địa chỉ";
            colDiachi.Name = "colDiachi";
            // 
            // colSDT
            // 
            colSDT.HeaderText = "Số điện thoại";
            colSDT.Name = "colSDT";
            // 
            // colEmail
            // 
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            // 
            // FormNhaCungCap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 672);
            Controls.Add(grpDSSP);
            Controls.Add(grpThongtinnhacc);
            Controls.Add(label1);
            Name = "FormNhaCungCap";
            Text = "FormNhaCungCap";
            Load += FormNhaCungCap_Load;
            grpThongtinnhacc.ResumeLayout(false);
            grpThongtinnhacc.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpDSSP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpThongtinnhacc;
        private TextBox txtSdt;
        private TextBox txtDiachi;
        private TextBox txtEmail;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtTenNCC;
        private TextBox txtMaNCC;
        private Label label4;
        private Label label3;
        private ComboBox cboLoai;
        private Label label2;
        private PictureBox pictureBox1;
        private Button btnReset;
        private GroupBox groupBox1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private GroupBox grpDSSP;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn colMancc;
        private DataGridViewTextBoxColumn colTenncc;
        private DataGridViewTextBoxColumn colDiachi;
        private DataGridViewTextBoxColumn colSDT;
        private DataGridViewTextBoxColumn colEmail;
    }
}