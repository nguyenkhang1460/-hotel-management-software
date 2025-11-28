namespace Qly_KhachSan.ListTable
{
    partial class ThongKe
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
            this.dataTime_out = new System.Windows.Forms.DateTimePicker();
            this.dateTime_In = new System.Windows.Forms.DateTimePicker();
            this.lbl_Out = new System.Windows.Forms.Label();
            this.lbl_IN = new System.Windows.Forms.Label();
            this.btn_LamMoi = new System.Windows.Forms.Button();
            this.btn_ThongKe = new System.Windows.Forms.Button();
            this.btn_InThongKe = new System.Windows.Forms.Button();
            this.txt_DoanhThu = new System.Windows.Forms.TextBox();
            this.lbl_TongDoanhThu = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataHoaDon = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataTime_out);
            this.panel1.Controls.Add(this.dateTime_In);
            this.panel1.Controls.Add(this.lbl_Out);
            this.panel1.Controls.Add(this.lbl_IN);
            this.panel1.Controls.Add(this.btn_LamMoi);
            this.panel1.Controls.Add(this.btn_ThongKe);
            this.panel1.Controls.Add(this.btn_InThongKe);
            this.panel1.Controls.Add(this.txt_DoanhThu);
            this.panel1.Controls.Add(this.lbl_TongDoanhThu);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 212);
            this.panel1.TabIndex = 57;
            // 
            // dataTime_out
            // 
            this.dataTime_out.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dataTime_out.Location = new System.Drawing.Point(196, 124);
            this.dataTime_out.Name = "dataTime_out";
            this.dataTime_out.Size = new System.Drawing.Size(275, 22);
            this.dataTime_out.TabIndex = 80;
            // 
            // dateTime_In
            // 
            this.dateTime_In.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dateTime_In.Location = new System.Drawing.Point(196, 77);
            this.dateTime_In.Name = "dateTime_In";
            this.dateTime_In.Size = new System.Drawing.Size(275, 22);
            this.dateTime_In.TabIndex = 79;
            // 
            // lbl_Out
            // 
            this.lbl_Out.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Out.AutoSize = true;
            this.lbl_Out.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lbl_Out.Location = new System.Drawing.Point(121, 124);
            this.lbl_Out.Name = "lbl_Out";
            this.lbl_Out.Size = new System.Drawing.Size(48, 22);
            this.lbl_Out.TabIndex = 78;
            this.lbl_Out.Text = "Đến:";
            // 
            // lbl_IN
            // 
            this.lbl_IN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_IN.AutoSize = true;
            this.lbl_IN.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lbl_IN.Location = new System.Drawing.Point(130, 78);
            this.lbl_IN.Name = "lbl_IN";
            this.lbl_IN.Size = new System.Drawing.Size(39, 22);
            this.lbl_IN.TabIndex = 77;
            this.lbl_IN.Text = "Từ:";
            // 
            // btn_LamMoi
            // 
            this.btn_LamMoi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_LamMoi.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_LamMoi.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_LamMoi.Location = new System.Drawing.Point(624, 170);
            this.btn_LamMoi.Name = "btn_LamMoi";
            this.btn_LamMoi.Size = new System.Drawing.Size(104, 23);
            this.btn_LamMoi.TabIndex = 76;
            this.btn_LamMoi.Text = "Làm Mới";
            this.btn_LamMoi.UseVisualStyleBackColor = true;
            // 
            // btn_ThongKe
            // 
            this.btn_ThongKe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_ThongKe.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_ThongKe.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongKe.Location = new System.Drawing.Point(624, 78);
            this.btn_ThongKe.Name = "btn_ThongKe";
            this.btn_ThongKe.Size = new System.Drawing.Size(104, 23);
            this.btn_ThongKe.TabIndex = 75;
            this.btn_ThongKe.Text = "Thống Kê";
            this.btn_ThongKe.UseVisualStyleBackColor = true;
            this.btn_ThongKe.Click += new System.EventHandler(this.btn_ThongKe_Click);
            // 
            // btn_InThongKe
            // 
            this.btn_InThongKe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_InThongKe.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_InThongKe.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.btn_InThongKe.Location = new System.Drawing.Point(624, 123);
            this.btn_InThongKe.Name = "btn_InThongKe";
            this.btn_InThongKe.Size = new System.Drawing.Size(104, 23);
            this.btn_InThongKe.TabIndex = 74;
            this.btn_InThongKe.Text = "In Thống Kê";
            this.btn_InThongKe.UseVisualStyleBackColor = true;
            // 
            // txt_DoanhThu
            // 
            this.txt_DoanhThu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_DoanhThu.Location = new System.Drawing.Point(196, 171);
            this.txt_DoanhThu.Name = "txt_DoanhThu";
            this.txt_DoanhThu.Size = new System.Drawing.Size(275, 22);
            this.txt_DoanhThu.TabIndex = 73;
            // 
            // lbl_TongDoanhThu
            // 
            this.lbl_TongDoanhThu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_TongDoanhThu.AutoSize = true;
            this.lbl_TongDoanhThu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TongDoanhThu.Location = new System.Drawing.Point(10, 171);
            this.lbl_TongDoanhThu.Name = "lbl_TongDoanhThu";
            this.lbl_TongDoanhThu.Size = new System.Drawing.Size(147, 22);
            this.lbl_TongDoanhThu.TabIndex = 72;
            this.lbl_TongDoanhThu.Text = "Tổng Doanh Thu:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(303, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 25);
            this.label1.TabIndex = 71;
            this.label1.Text = "THỐNG KÊ DOANH THU";
            // 
            // dataHoaDon
            // 
            this.dataHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataHoaDon.Location = new System.Drawing.Point(0, 212);
            this.dataHoaDon.Name = "dataHoaDon";
            this.dataHoaDon.RowHeadersWidth = 51;
            this.dataHoaDon.RowTemplate.Height = 24;
            this.dataHoaDon.Size = new System.Drawing.Size(800, 238);
            this.dataHoaDon.TabIndex = 58;
            // 
            // ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataHoaDon);
            this.Controls.Add(this.panel1);
            this.Name = "ThongKe";
            this.Text = "ThongKe";
            this.Load += new System.EventHandler(this.ThongKe_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataHoaDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dataTime_out;
        private System.Windows.Forms.DateTimePicker dateTime_In;
        private System.Windows.Forms.Label lbl_Out;
        private System.Windows.Forms.Label lbl_IN;
        private System.Windows.Forms.Button btn_LamMoi;
        private System.Windows.Forms.Button btn_ThongKe;
        private System.Windows.Forms.Button btn_InThongKe;
        private System.Windows.Forms.TextBox txt_DoanhThu;
        private System.Windows.Forms.Label lbl_TongDoanhThu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataHoaDon;
    }
}