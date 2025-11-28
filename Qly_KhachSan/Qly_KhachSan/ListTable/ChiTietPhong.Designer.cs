namespace Qly_KhachSan.ListTable
{
    partial class ChiTietPhong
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_TrangThai = new System.Windows.Forms.TextBox();
            this.lbl_TrangThai = new System.Windows.Forms.Label();
            this.btn_Nhan = new System.Windows.Forms.Button();
            this.txt_MaPhong = new System.Windows.Forms.TextBox();
            this.txt_MaKH = new System.Windows.Forms.TextBox();
            this.lbl_MaPhong = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Huy = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataCTPhong = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_All = new System.Windows.Forms.Button();
            this.btn_DaHuy = new System.Windows.Forms.Button();
            this.btn_ChoNhan = new System.Windows.Forms.Button();
            this.btn_ChoThanhToan = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataCTPhong)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_TrangThai);
            this.panel1.Controls.Add(this.lbl_TrangThai);
            this.panel1.Controls.Add(this.btn_Nhan);
            this.panel1.Controls.Add(this.txt_MaPhong);
            this.panel1.Controls.Add(this.txt_MaKH);
            this.panel1.Controls.Add(this.lbl_MaPhong);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_Huy);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 170);
            this.panel1.TabIndex = 0;
            // 
            // txt_TrangThai
            // 
            this.txt_TrangThai.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_TrangThai.Location = new System.Drawing.Point(535, 63);
            this.txt_TrangThai.Name = "txt_TrangThai";
            this.txt_TrangThai.Size = new System.Drawing.Size(221, 22);
            this.txt_TrangThai.TabIndex = 7;
            // 
            // lbl_TrangThai
            // 
            this.lbl_TrangThai.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_TrangThai.AutoSize = true;
            this.lbl_TrangThai.Location = new System.Drawing.Point(447, 69);
            this.lbl_TrangThai.Name = "lbl_TrangThai";
            this.lbl_TrangThai.Size = new System.Drawing.Size(76, 16);
            this.lbl_TrangThai.TabIndex = 6;
            this.lbl_TrangThai.Text = "Trạng Thái:";
            // 
            // btn_Nhan
            // 
            this.btn_Nhan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Nhan.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_Nhan.Location = new System.Drawing.Point(535, 111);
            this.btn_Nhan.Name = "btn_Nhan";
            this.btn_Nhan.Size = new System.Drawing.Size(96, 30);
            this.btn_Nhan.TabIndex = 5;
            this.btn_Nhan.Text = "Nhận Phòng";
            this.btn_Nhan.UseVisualStyleBackColor = true;
            this.btn_Nhan.Click += new System.EventHandler(this.btn_Nhan_Click);
            // 
            // txt_MaPhong
            // 
            this.txt_MaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_MaPhong.Location = new System.Drawing.Point(149, 112);
            this.txt_MaPhong.Name = "txt_MaPhong";
            this.txt_MaPhong.Size = new System.Drawing.Size(221, 22);
            this.txt_MaPhong.TabIndex = 4;
            // 
            // txt_MaKH
            // 
            this.txt_MaKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_MaKH.Location = new System.Drawing.Point(149, 63);
            this.txt_MaKH.Name = "txt_MaKH";
            this.txt_MaKH.Size = new System.Drawing.Size(221, 22);
            this.txt_MaKH.TabIndex = 3;
            // 
            // lbl_MaPhong
            // 
            this.lbl_MaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_MaPhong.AutoSize = true;
            this.lbl_MaPhong.Location = new System.Drawing.Point(51, 118);
            this.lbl_MaPhong.Name = "lbl_MaPhong";
            this.lbl_MaPhong.Size = new System.Drawing.Size(71, 16);
            this.lbl_MaPhong.TabIndex = 2;
            this.lbl_MaPhong.Text = "Mã Phòng:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã Khách Hàng:";
            // 
            // btn_Huy
            // 
            this.btn_Huy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Huy.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_Huy.Location = new System.Drawing.Point(659, 111);
            this.btn_Huy.Name = "btn_Huy";
            this.btn_Huy.Size = new System.Drawing.Size(96, 30);
            this.btn_Huy.TabIndex = 0;
            this.btn_Huy.Text = "Huỷ Đặt";
            this.btn_Huy.UseVisualStyleBackColor = true;
            this.btn_Huy.Click += new System.EventHandler(this.btn_Huy_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataCTPhong);
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 170);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 280);
            this.panel3.TabIndex = 2;
            // 
            // dataCTPhong
            // 
            this.dataCTPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataCTPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataCTPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataCTPhong.Location = new System.Drawing.Point(151, 0);
            this.dataCTPhong.Name = "dataCTPhong";
            this.dataCTPhong.RowHeadersWidth = 51;
            this.dataCTPhong.RowTemplate.Height = 24;
            this.dataCTPhong.Size = new System.Drawing.Size(649, 280);
            this.dataCTPhong.TabIndex = 1;
            this.dataCTPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataCTPhong_CellContentClick);
            this.dataCTPhong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataCTPhong_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_All);
            this.panel2.Controls.Add(this.btn_DaHuy);
            this.panel2.Controls.Add(this.btn_ChoNhan);
            this.panel2.Controls.Add(this.btn_ChoThanhToan);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(151, 280);
            this.panel2.TabIndex = 0;
            // 
            // btn_All
            // 
            this.btn_All.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_All.Location = new System.Drawing.Point(0, 210);
            this.btn_All.Name = "btn_All";
            this.btn_All.Size = new System.Drawing.Size(151, 70);
            this.btn_All.TabIndex = 3;
            this.btn_All.Text = "Tất Cả";
            this.btn_All.UseVisualStyleBackColor = true;
            this.btn_All.Click += new System.EventHandler(this.btn_All_Click);
            // 
            // btn_DaHuy
            // 
            this.btn_DaHuy.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_DaHuy.Location = new System.Drawing.Point(0, 140);
            this.btn_DaHuy.Name = "btn_DaHuy";
            this.btn_DaHuy.Size = new System.Drawing.Size(151, 70);
            this.btn_DaHuy.TabIndex = 2;
            this.btn_DaHuy.Text = "Đã Huỷ";
            this.btn_DaHuy.UseVisualStyleBackColor = true;
            this.btn_DaHuy.Click += new System.EventHandler(this.btn_DaHuy_Click);
            // 
            // btn_ChoNhan
            // 
            this.btn_ChoNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ChoNhan.Location = new System.Drawing.Point(0, 70);
            this.btn_ChoNhan.Name = "btn_ChoNhan";
            this.btn_ChoNhan.Size = new System.Drawing.Size(151, 70);
            this.btn_ChoNhan.TabIndex = 1;
            this.btn_ChoNhan.Text = "Chờ Nhận";
            this.btn_ChoNhan.UseVisualStyleBackColor = true;
            this.btn_ChoNhan.Click += new System.EventHandler(this.btn_ChoNhan_Click);
            // 
            // btn_ChoThanhToan
            // 
            this.btn_ChoThanhToan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ChoThanhToan.Location = new System.Drawing.Point(0, 0);
            this.btn_ChoThanhToan.Name = "btn_ChoThanhToan";
            this.btn_ChoThanhToan.Size = new System.Drawing.Size(151, 70);
            this.btn_ChoThanhToan.TabIndex = 0;
            this.btn_ChoThanhToan.Text = "Chờ Thanh Toán";
            this.btn_ChoThanhToan.UseVisualStyleBackColor = true;
            this.btn_ChoThanhToan.Click += new System.EventHandler(this.btn_ChoThanhToan_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(345, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "Chi Tiết Phòng";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // ChiTietPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "ChiTietPhong";
            this.Text = "ChiTietPhong";
            this.Load += new System.EventHandler(this.ChiTietPhong_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataCTPhong)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_DaHuy;
        private System.Windows.Forms.Button btn_ChoNhan;
        private System.Windows.Forms.Button btn_ChoThanhToan;
        private System.Windows.Forms.Button btn_Huy;
        private System.Windows.Forms.TextBox txt_MaPhong;
        private System.Windows.Forms.TextBox txt_MaKH;
        private System.Windows.Forms.Label lbl_MaPhong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Nhan;
        private System.Windows.Forms.DataGridView dataCTPhong;
        private System.Windows.Forms.TextBox txt_TrangThai;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.Button btn_All;
        private System.Windows.Forms.Label label2;
    }
}