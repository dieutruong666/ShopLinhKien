namespace ShopBanHangDienTu
{
    partial class FormKho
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
            btnReset = new Button();
            groupBox1 = new GroupBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dataGridView2 = new DataGridView();
            colMakho = new DataGridViewTextBoxColumn();
            colTenkho = new DataGridViewTextBoxColumn();
            colDiachi = new DataGridViewTextBoxColumn();
            txtDiachi = new TextBox();
            label7 = new Label();
            grpDSSP = new GroupBox();
            label5 = new Label();
            txtMaKho = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            grpThongtinnhacc = new GroupBox();
            txtTenKho = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            grpDSSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpThongtinnhacc.SuspendLayout();
            SuspendLayout();
            // 
            // btnReset
            // 
            btnReset.Location = new Point(198, 150);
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
            groupBox1.Location = new Point(42, 190);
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
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { colMakho, colTenkho, colDiachi });
            dataGridView2.Location = new Point(6, 22);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowTemplate.Height = 25;
            dataGridView2.Size = new Size(374, 325);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // colMakho
            // 
            colMakho.HeaderText = "Mã kho";
            colMakho.Name = "colMakho";
            colMakho.Width = 60;
            // 
            // colTenkho
            // 
            colTenkho.HeaderText = "Tên kho";
            colTenkho.Name = "colTenkho";
            colTenkho.Width = 160;
            // 
            // colDiachi
            // 
            colDiachi.HeaderText = "Địa chỉ";
            colDiachi.Name = "colDiachi";
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(92, 109);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(181, 23);
            txtDiachi.TabIndex = 22;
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
            // grpDSSP
            // 
            grpDSSP.Controls.Add(dataGridView2);
            grpDSSP.Location = new Point(415, 106);
            grpDSSP.Name = "grpDSSP";
            grpDSSP.Size = new Size(401, 374);
            grpDSSP.TabIndex = 11;
            grpDSSP.TabStop = false;
            grpDSSP.Text = "Danh sách kho";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 112);
            label5.Name = "label5";
            label5.Size = new Size(46, 15);
            label5.TabIndex = 9;
            label5.Text = "Địa chỉ:";
            // 
            // txtMaKho
            // 
            txtMaKho.Location = new Point(92, 33);
            txtMaKho.Name = "txtMaKho";
            txtMaKho.Size = new Size(181, 23);
            txtMaKho.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 76);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 6;
            label4.Text = "Tên kho:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 36);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 4;
            label3.Text = "Mã kho:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(757, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // grpThongtinnhacc
            // 
            grpThongtinnhacc.Controls.Add(btnReset);
            grpThongtinnhacc.Controls.Add(groupBox1);
            grpThongtinnhacc.Controls.Add(txtDiachi);
            grpThongtinnhacc.Controls.Add(label7);
            grpThongtinnhacc.Controls.Add(label5);
            grpThongtinnhacc.Controls.Add(txtTenKho);
            grpThongtinnhacc.Controls.Add(txtMaKho);
            grpThongtinnhacc.Controls.Add(label4);
            grpThongtinnhacc.Controls.Add(label3);
            grpThongtinnhacc.Controls.Add(pictureBox1);
            grpThongtinnhacc.Location = new Point(105, 106);
            grpThongtinnhacc.Name = "grpThongtinnhacc";
            grpThongtinnhacc.Size = new Size(304, 285);
            grpThongtinnhacc.TabIndex = 10;
            grpThongtinnhacc.TabStop = false;
            grpThongtinnhacc.Text = "Thông tin kho";
            // 
            // txtTenKho
            // 
            txtTenKho.Location = new Point(92, 73);
            txtTenKho.Name = "txtTenKho";
            txtTenKho.Size = new Size(181, 23);
            txtTenKho.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(313, 26);
            label1.Name = "label1";
            label1.Size = new Size(232, 45);
            label1.TabIndex = 9;
            label1.Text = "Thông tin kho";
            // 
            // FormKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 526);
            Controls.Add(grpDSSP);
            Controls.Add(grpThongtinnhacc);
            Controls.Add(label1);
            Name = "FormKho";
            Load += FormKho_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            grpDSSP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpThongtinnhacc.ResumeLayout(false);
            grpThongtinnhacc.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnReset;
        private GroupBox groupBox1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dataGridView2;
        private TextBox txtDiachi;
        private Label label7;
        private GroupBox grpDSSP;
        private Label label5;
        private TextBox txtMaKho;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox1;
        private GroupBox grpThongtinnhacc;
        private TextBox txtTenKho;
        private Label label1;
        private DataGridViewTextBoxColumn colMakho;
        private DataGridViewTextBoxColumn colTenkho;
        private DataGridViewTextBoxColumn colDiachi;
    }
}