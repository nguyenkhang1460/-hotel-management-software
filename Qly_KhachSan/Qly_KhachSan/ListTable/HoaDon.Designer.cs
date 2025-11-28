namespace Qly_KhachSan.ListTable
{
    partial class HoaDon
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_LapHoaDon = new System.Windows.Forms.Button();
            this.lbl_NgayLap = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txt_TongTien = new System.Windows.Forms.TextBox();
            this.lbl_Tong = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbb_HTTToan = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbb_MaPhong = new System.Windows.Forms.ComboBox();
            this.lbl_MaPhong = new System.Windows.Forms.Label();
            this.dataListHD = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataListHD)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(369, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "PHIẾU HOÁ ĐƠN";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Danh sách hoá đơn:";
            // 
            // btn_LapHoaDon
            // 
            this.btn_LapHoaDon.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_LapHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_LapHoaDon.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_LapHoaDon.Location = new System.Drawing.Point(532, 143);
            this.btn_LapHoaDon.Name = "btn_LapHoaDon";
            this.btn_LapHoaDon.Size = new System.Drawing.Size(114, 32);
            this.btn_LapHoaDon.TabIndex = 6;
            this.btn_LapHoaDon.Text = "Lập Hoá Đơn";
            this.btn_LapHoaDon.UseVisualStyleBackColor = true;
            this.btn_LapHoaDon.Click += new System.EventHandler(this.btn_LapHoaDon_Click);
            // 
            // lbl_NgayLap
            // 
            this.lbl_NgayLap.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_NgayLap.AutoSize = true;
            this.lbl_NgayLap.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_NgayLap.Location = new System.Drawing.Point(82, 109);
            this.lbl_NgayLap.Name = "lbl_NgayLap";
            this.lbl_NgayLap.Size = new System.Drawing.Size(78, 19);
            this.lbl_NgayLap.TabIndex = 11;
            this.lbl_NgayLap.Text = "Ngày Lập:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dateTimePicker1.Location = new System.Drawing.Point(180, 106);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // txt_TongTien
            // 
            this.txt_TongTien.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_TongTien.Location = new System.Drawing.Point(180, 153);
            this.txt_TongTien.Name = "txt_TongTien";
            this.txt_TongTien.Size = new System.Drawing.Size(200, 22);
            this.txt_TongTien.TabIndex = 14;
            // 
            // lbl_Tong
            // 
            this.lbl_Tong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Tong.AutoSize = true;
            this.lbl_Tong.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_Tong.Location = new System.Drawing.Point(81, 156);
            this.lbl_Tong.Name = "lbl_Tong";
            this.lbl_Tong.Size = new System.Drawing.Size(81, 19);
            this.lbl_Tong.TabIndex = 13;
            this.lbl_Tong.Text = "Tổng Tiền:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbb_HTTToan);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cbb_MaPhong);
            this.panel1.Controls.Add(this.lbl_MaPhong);
            this.panel1.Controls.Add(this.lbl_NgayLap);
            this.panel1.Controls.Add(this.txt_TongTien);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lbl_Tong);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.btn_LapHoaDon);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 223);
            this.panel1.TabIndex = 15;
            // 
            // cbb_HTTToan
            // 
            this.cbb_HTTToan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbb_HTTToan.FormattingEnabled = true;
            this.cbb_HTTToan.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cbb_HTTToan.Location = new System.Drawing.Point(532, 104);
            this.cbb_HTTToan.Name = "cbb_HTTToan";
            this.cbb_HTTToan.Size = new System.Drawing.Size(200, 24);
            this.cbb_HTTToan.TabIndex = 24;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.label9.Location = new System.Drawing.Point(528, 82);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(165, 19);
            this.label9.TabIndex = 23;
            this.label9.Text = "Hình Thức Thanh Toán:";
            // 
            // cbb_MaPhong
            // 
            this.cbb_MaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbb_MaPhong.FormattingEnabled = true;
            this.cbb_MaPhong.Location = new System.Drawing.Point(180, 64);
            this.cbb_MaPhong.Name = "cbb_MaPhong";
            this.cbb_MaPhong.Size = new System.Drawing.Size(200, 24);
            this.cbb_MaPhong.TabIndex = 22;
            // 
            // lbl_MaPhong
            // 
            this.lbl_MaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_MaPhong.AutoSize = true;
            this.lbl_MaPhong.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_MaPhong.Location = new System.Drawing.Point(79, 65);
            this.lbl_MaPhong.Name = "lbl_MaPhong";
            this.lbl_MaPhong.Size = new System.Drawing.Size(83, 19);
            this.lbl_MaPhong.TabIndex = 21;
            this.lbl_MaPhong.Text = "Mã Phòng:";
            // 
            // dataListHD
            // 
            this.dataListHD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataListHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataListHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataListHD.Location = new System.Drawing.Point(0, 223);
            this.dataListHD.Name = "dataListHD";
            this.dataListHD.RowHeadersWidth = 51;
            this.dataListHD.RowTemplate.Height = 24;
            this.dataListHD.Size = new System.Drawing.Size(800, 227);
            this.dataListHD.TabIndex = 16;
            // 
            // HoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataListHD);
            this.Controls.Add(this.panel1);
            this.Name = "HoaDon";
            this.Text = "HoaDon";
            this.Load += new System.EventHandler(this.HoaDon_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataListHD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_LapHoaDon;
        private System.Windows.Forms.Label lbl_NgayLap;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txt_TongTien;
        private System.Windows.Forms.Label lbl_Tong;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_MaPhong;
        private System.Windows.Forms.ComboBox cbb_MaPhong;
        private System.Windows.Forms.ComboBox cbb_HTTToan;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataListHD;
    }
}