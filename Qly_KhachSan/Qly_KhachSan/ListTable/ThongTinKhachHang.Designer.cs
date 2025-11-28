namespace Qly_KhachSan.ListTable
{
    partial class ThongTinKhachHang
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
            this.btn_SuaKH = new System.Windows.Forms.Button();
            this.btn_AddKH = new System.Windows.Forms.Button();
            this.btn_DeleteKH = new System.Windows.Forms.Button();
            this.btn_search = new System.Windows.Forms.Button();
            this.txt_SDT = new System.Windows.Forms.TextBox();
            this.txt_TenKH = new System.Windows.Forms.TextBox();
            this.txt_CCCD = new System.Windows.Forms.TextBox();
            this.txt_MaKH = new System.Windows.Forms.TextBox();
            this.lbl_SDT = new System.Windows.Forms.Label();
            this.lbl_CCCD = new System.Windows.Forms.Label();
            this.lbl_TenKH = new System.Windows.Forms.Label();
            this.lbl_MaKH = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataTTKH = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataTTKH)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_SuaKH);
            this.panel1.Controls.Add(this.btn_AddKH);
            this.panel1.Controls.Add(this.btn_DeleteKH);
            this.panel1.Controls.Add(this.btn_search);
            this.panel1.Controls.Add(this.txt_SDT);
            this.panel1.Controls.Add(this.txt_TenKH);
            this.panel1.Controls.Add(this.txt_CCCD);
            this.panel1.Controls.Add(this.txt_MaKH);
            this.panel1.Controls.Add(this.lbl_SDT);
            this.panel1.Controls.Add(this.lbl_CCCD);
            this.panel1.Controls.Add(this.lbl_TenKH);
            this.panel1.Controls.Add(this.lbl_MaKH);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 201);
            this.panel1.TabIndex = 8;
            // 
            // btn_SuaKH
            // 
            this.btn_SuaKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_SuaKH.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_SuaKH.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_SuaKH.Location = new System.Drawing.Point(450, 146);
            this.btn_SuaKH.Name = "btn_SuaKH";
            this.btn_SuaKH.Size = new System.Drawing.Size(109, 23);
            this.btn_SuaKH.TabIndex = 28;
            this.btn_SuaKH.Text = "Sửa";
            this.btn_SuaKH.UseVisualStyleBackColor = true;
            this.btn_SuaKH.Click += new System.EventHandler(this.btn_SuaKH_Click);
            // 
            // btn_AddKH
            // 
            this.btn_AddKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_AddKH.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_AddKH.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_AddKH.Location = new System.Drawing.Point(314, 146);
            this.btn_AddKH.Name = "btn_AddKH";
            this.btn_AddKH.Size = new System.Drawing.Size(109, 23);
            this.btn_AddKH.TabIndex = 27;
            this.btn_AddKH.Text = "Thêm";
            this.btn_AddKH.UseVisualStyleBackColor = true;
            this.btn_AddKH.Click += new System.EventHandler(this.btn_AddKH_Click);
            // 
            // btn_DeleteKH
            // 
            this.btn_DeleteKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_DeleteKH.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_DeleteKH.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_DeleteKH.Location = new System.Drawing.Point(589, 146);
            this.btn_DeleteKH.Name = "btn_DeleteKH";
            this.btn_DeleteKH.Size = new System.Drawing.Size(109, 23);
            this.btn_DeleteKH.TabIndex = 26;
            this.btn_DeleteKH.Text = "Xoá";
            this.btn_DeleteKH.UseVisualStyleBackColor = true;
            this.btn_DeleteKH.Click += new System.EventHandler(this.btn_DeleteKH_Click);
            // 
            // btn_search
            // 
            this.btn_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_search.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_search.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_search.Location = new System.Drawing.Point(176, 146);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(109, 23);
            this.btn_search.TabIndex = 25;
            this.btn_search.Text = "Tìm Kiếm";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // txt_SDT
            // 
            this.txt_SDT.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_SDT.Location = new System.Drawing.Point(577, 101);
            this.txt_SDT.Name = "txt_SDT";
            this.txt_SDT.Size = new System.Drawing.Size(213, 22);
            this.txt_SDT.TabIndex = 24;
            // 
            // txt_TenKH
            // 
            this.txt_TenKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_TenKH.Location = new System.Drawing.Point(152, 101);
            this.txt_TenKH.Name = "txt_TenKH";
            this.txt_TenKH.Size = new System.Drawing.Size(261, 22);
            this.txt_TenKH.TabIndex = 23;
            // 
            // txt_CCCD
            // 
            this.txt_CCCD.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_CCCD.Location = new System.Drawing.Point(577, 64);
            this.txt_CCCD.Name = "txt_CCCD";
            this.txt_CCCD.Size = new System.Drawing.Size(213, 22);
            this.txt_CCCD.TabIndex = 22;
            // 
            // txt_MaKH
            // 
            this.txt_MaKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_MaKH.Location = new System.Drawing.Point(152, 64);
            this.txt_MaKH.Name = "txt_MaKH";
            this.txt_MaKH.Size = new System.Drawing.Size(261, 22);
            this.txt_MaKH.TabIndex = 21;
            // 
            // lbl_SDT
            // 
            this.lbl_SDT.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_SDT.AutoSize = true;
            this.lbl_SDT.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_SDT.Location = new System.Drawing.Point(446, 106);
            this.lbl_SDT.Name = "lbl_SDT";
            this.lbl_SDT.Size = new System.Drawing.Size(111, 19);
            this.lbl_SDT.TabIndex = 20;
            this.lbl_SDT.Text = "Số Điện Thoại:";
            // 
            // lbl_CCCD
            // 
            this.lbl_CCCD.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_CCCD.AutoSize = true;
            this.lbl_CCCD.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_CCCD.Location = new System.Drawing.Point(498, 65);
            this.lbl_CCCD.Name = "lbl_CCCD";
            this.lbl_CCCD.Size = new System.Drawing.Size(59, 19);
            this.lbl_CCCD.TabIndex = 19;
            this.lbl_CCCD.Text = "CCCD:";
            // 
            // lbl_TenKH
            // 
            this.lbl_TenKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_TenKH.AutoSize = true;
            this.lbl_TenKH.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_TenKH.Location = new System.Drawing.Point(14, 102);
            this.lbl_TenKH.Name = "lbl_TenKH";
            this.lbl_TenKH.Size = new System.Drawing.Size(125, 19);
            this.lbl_TenKH.TabIndex = 18;
            this.lbl_TenKH.Text = "Tên Khách Hàng:";
            // 
            // lbl_MaKH
            // 
            this.lbl_MaKH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_MaKH.AutoSize = true;
            this.lbl_MaKH.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.lbl_MaKH.Location = new System.Drawing.Point(14, 64);
            this.lbl_MaKH.Name = "lbl_MaKH";
            this.lbl_MaKH.Size = new System.Drawing.Size(122, 19);
            this.lbl_MaKH.TabIndex = 17;
            this.lbl_MaKH.Text = "Mã Khách Hàng:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(293, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 23);
            this.label1.TabIndex = 16;
            this.label1.Text = "THÔNG TIN KHÁCH HÀNG";
            // 
            // dataTTKH
            // 
            this.dataTTKH.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataTTKH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataTTKH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataTTKH.Location = new System.Drawing.Point(0, 201);
            this.dataTTKH.Name = "dataTTKH";
            this.dataTTKH.RowHeadersWidth = 51;
            this.dataTTKH.RowTemplate.Height = 24;
            this.dataTTKH.Size = new System.Drawing.Size(800, 249);
            this.dataTTKH.TabIndex = 9;
            this.dataTTKH.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataTTKH_CellContentClick);
            this.dataTTKH.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataTTKH_CellContentClick);
            // 
            // ThongTinKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataTTKH);
            this.Controls.Add(this.panel1);
            this.Name = "ThongTinKhachHang";
            this.Text = "ThongTinKhachHang";
            this.Load += new System.EventHandler(this.ThongTinKhachHang_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataTTKH)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_SuaKH;
        private System.Windows.Forms.Button btn_AddKH;
        private System.Windows.Forms.Button btn_DeleteKH;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.TextBox txt_SDT;
        private System.Windows.Forms.TextBox txt_TenKH;
        private System.Windows.Forms.TextBox txt_CCCD;
        private System.Windows.Forms.TextBox txt_MaKH;
        private System.Windows.Forms.Label lbl_SDT;
        private System.Windows.Forms.Label lbl_CCCD;
        private System.Windows.Forms.Label lbl_TenKH;
        private System.Windows.Forms.Label lbl_MaKH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataTTKH;
    }
}