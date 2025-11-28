namespace Qly_KhachSan.ListTable
{
    partial class Phong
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
            this.btnDeleteRoom = new System.Windows.Forms.Button();
            this.btnUpdateRoom = new System.Windows.Forms.Button();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.ccb_TinhTrang = new System.Windows.Forms.ComboBox();
            this.ccb_MaLoaiPhong = new System.Windows.Forms.ComboBox();
            this.txt_Gia = new System.Windows.Forms.TextBox();
            this.txt_TenPhong = new System.Windows.Forms.TextBox();
            this.txt_MaPhong = new System.Windows.Forms.TextBox();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblLoaiPhong = new System.Windows.Forms.Label();
            this.lblTenPhong = new System.Windows.Forms.Label();
            this.lblMaPhong = new System.Windows.Forms.Label();
            this.dataphong = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataphong)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDeleteRoom);
            this.panel1.Controls.Add(this.btnUpdateRoom);
            this.panel1.Controls.Add(this.btnAddRoom);
            this.panel1.Controls.Add(this.ccb_TinhTrang);
            this.panel1.Controls.Add(this.ccb_MaLoaiPhong);
            this.panel1.Controls.Add(this.txt_Gia);
            this.panel1.Controls.Add(this.txt_TenPhong);
            this.panel1.Controls.Add(this.txt_MaPhong);
            this.panel1.Controls.Add(this.lblTinhTrang);
            this.panel1.Controls.Add(this.lblGia);
            this.panel1.Controls.Add(this.lblLoaiPhong);
            this.panel1.Controls.Add(this.lblTenPhong);
            this.panel1.Controls.Add(this.lblMaPhong);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(782, 218);
            this.panel1.TabIndex = 12;
            // 
            // btnDeleteRoom
            // 
            this.btnDeleteRoom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteRoom.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnDeleteRoom.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btnDeleteRoom.Location = new System.Drawing.Point(660, 150);
            this.btnDeleteRoom.Name = "btnDeleteRoom";
            this.btnDeleteRoom.Size = new System.Drawing.Size(104, 23);
            this.btnDeleteRoom.TabIndex = 53;
            this.btnDeleteRoom.Text = "Xoá";
            this.btnDeleteRoom.UseVisualStyleBackColor = true;
            this.btnDeleteRoom.Click += new System.EventHandler(this.btnDeleteRoom_Click);
            // 
            // btnUpdateRoom
            // 
            this.btnUpdateRoom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnUpdateRoom.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnUpdateRoom.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btnUpdateRoom.Location = new System.Drawing.Point(660, 87);
            this.btnUpdateRoom.Name = "btnUpdateRoom";
            this.btnUpdateRoom.Size = new System.Drawing.Size(104, 23);
            this.btnUpdateRoom.TabIndex = 52;
            this.btnUpdateRoom.Text = "Sửa";
            this.btnUpdateRoom.UseVisualStyleBackColor = true;
            this.btnUpdateRoom.Click += new System.EventHandler(this.btnUpdateRoom_Click);
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnAddRoom.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btnAddRoom.Location = new System.Drawing.Point(660, 34);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(104, 23);
            this.btnAddRoom.TabIndex = 51;
            this.btnAddRoom.Text = "Thêm";
            this.btnAddRoom.UseVisualStyleBackColor = true;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // ccb_TinhTrang
            // 
            this.ccb_TinhTrang.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ccb_TinhTrang.FormattingEnabled = true;
            this.ccb_TinhTrang.Items.AddRange(new object[] {
            "Trống",
            "Đã Nhận",
            "Đã Đặt"});
            this.ccb_TinhTrang.Location = new System.Drawing.Point(436, 85);
            this.ccb_TinhTrang.Name = "ccb_TinhTrang";
            this.ccb_TinhTrang.Size = new System.Drawing.Size(158, 24);
            this.ccb_TinhTrang.TabIndex = 50;
            // 
            // ccb_MaLoaiPhong
            // 
            this.ccb_MaLoaiPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ccb_MaLoaiPhong.FormattingEnabled = true;
            this.ccb_MaLoaiPhong.Location = new System.Drawing.Point(152, 149);
            this.ccb_MaLoaiPhong.Name = "ccb_MaLoaiPhong";
            this.ccb_MaLoaiPhong.Size = new System.Drawing.Size(206, 24);
            this.ccb_MaLoaiPhong.TabIndex = 49;
            // 
            // txt_Gia
            // 
            this.txt_Gia.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_Gia.Location = new System.Drawing.Point(436, 35);
            this.txt_Gia.Name = "txt_Gia";
            this.txt_Gia.Size = new System.Drawing.Size(158, 22);
            this.txt_Gia.TabIndex = 48;
            // 
            // txt_TenPhong
            // 
            this.txt_TenPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_TenPhong.Location = new System.Drawing.Point(108, 87);
            this.txt_TenPhong.Name = "txt_TenPhong";
            this.txt_TenPhong.Size = new System.Drawing.Size(206, 22);
            this.txt_TenPhong.TabIndex = 47;
            // 
            // txt_MaPhong
            // 
            this.txt_MaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_MaPhong.Location = new System.Drawing.Point(108, 30);
            this.txt_MaPhong.Name = "txt_MaPhong";
            this.txt_MaPhong.Size = new System.Drawing.Size(206, 22);
            this.txt_MaPhong.TabIndex = 46;
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTinhTrang.AutoSize = true;
            this.lblTinhTrang.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lblTinhTrang.Location = new System.Drawing.Point(345, 91);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(85, 19);
            this.lblTinhTrang.TabIndex = 45;
            this.lblTinhTrang.Text = "Tình Trạng:";
            // 
            // lblGia
            // 
            this.lblGia.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lblGia.Location = new System.Drawing.Point(377, 34);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(38, 19);
            this.lblGia.TabIndex = 44;
            this.lblGia.Text = "Giá:";
            // 
            // lblLoaiPhong
            // 
            this.lblLoaiPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoaiPhong.AutoSize = true;
            this.lblLoaiPhong.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lblLoaiPhong.Location = new System.Drawing.Point(13, 154);
            this.lblLoaiPhong.Name = "lblLoaiPhong";
            this.lblLoaiPhong.Size = new System.Drawing.Size(118, 19);
            this.lblLoaiPhong.TabIndex = 43;
            this.lblLoaiPhong.Text = "Mã Loại Phòng:";
            // 
            // lblTenPhong
            // 
            this.lblTenPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTenPhong.AutoSize = true;
            this.lblTenPhong.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lblTenPhong.Location = new System.Drawing.Point(13, 90);
            this.lblTenPhong.Name = "lblTenPhong";
            this.lblTenPhong.Size = new System.Drawing.Size(86, 19);
            this.lblTenPhong.TabIndex = 42;
            this.lblTenPhong.Text = "Tên Phòng:";
            // 
            // lblMaPhong
            // 
            this.lblMaPhong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMaPhong.AutoSize = true;
            this.lblMaPhong.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lblMaPhong.Location = new System.Drawing.Point(13, 34);
            this.lblMaPhong.Name = "lblMaPhong";
            this.lblMaPhong.Size = new System.Drawing.Size(83, 19);
            this.lblMaPhong.TabIndex = 41;
            this.lblMaPhong.Text = "Mã Phòng:";
            // 
            // dataphong
            // 
            this.dataphong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataphong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataphong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataphong.Location = new System.Drawing.Point(0, 218);
            this.dataphong.Name = "dataphong";
            this.dataphong.RowHeadersWidth = 51;
            this.dataphong.RowTemplate.Height = 24;
            this.dataphong.Size = new System.Drawing.Size(782, 142);
            this.dataphong.TabIndex = 13;
            this.dataphong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataphong_CellContentClick);
            this.dataphong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataphong_CellContentClick);
            // 
            // Phong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 360);
            this.Controls.Add(this.dataphong);
            this.Controls.Add(this.panel1);
            this.Name = "Phong";
            this.Text = "Phong";
            this.Load += new System.EventHandler(this.Phong_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataphong)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDeleteRoom;
        private System.Windows.Forms.Button btnUpdateRoom;
        private System.Windows.Forms.Button btnAddRoom;
        private System.Windows.Forms.ComboBox ccb_TinhTrang;
        private System.Windows.Forms.ComboBox ccb_MaLoaiPhong;
        private System.Windows.Forms.TextBox txt_Gia;
        private System.Windows.Forms.TextBox txt_TenPhong;
        private System.Windows.Forms.TextBox txt_MaPhong;
        private System.Windows.Forms.Label lblTinhTrang;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Label lblLoaiPhong;
        private System.Windows.Forms.Label lblTenPhong;
        private System.Windows.Forms.Label lblMaPhong;
        private System.Windows.Forms.DataGridView dataphong;
    }
}