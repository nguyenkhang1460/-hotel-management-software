namespace Qly_KhachSan
{
    partial class Admin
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
            this.btn_TaoTK = new System.Windows.Forms.Button();
            this.btnListdata = new System.Windows.Forms.Button();
            this.btnListService = new System.Windows.Forms.Button();
            this.btnListRoom = new System.Windows.Forms.Button();
            this.pnlList = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.btn_TaoTK);
            this.panel1.Controls.Add(this.btnListdata);
            this.panel1.Controls.Add(this.btnListService);
            this.panel1.Controls.Add(this.btnListRoom);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 43);
            this.panel1.TabIndex = 0;
            // 
            // btn_TaoTK
            // 
            this.btn_TaoTK.BackColor = System.Drawing.Color.DarkGray;
            this.btn_TaoTK.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_TaoTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TaoTK.ForeColor = System.Drawing.Color.Black;
            this.btn_TaoTK.Location = new System.Drawing.Point(444, 0);
            this.btn_TaoTK.Name = "btn_TaoTK";
            this.btn_TaoTK.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btn_TaoTK.Size = new System.Drawing.Size(148, 43);
            this.btn_TaoTK.TabIndex = 3;
            this.btn_TaoTK.Text = "Tạo Tài Khoản";
            this.btn_TaoTK.UseVisualStyleBackColor = false;
            this.btn_TaoTK.Click += new System.EventHandler(this.btn_TaoTK_Click);
            // 
            // btnListdata
            // 
            this.btnListdata.BackColor = System.Drawing.Color.DarkGray;
            this.btnListdata.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnListdata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListdata.ForeColor = System.Drawing.Color.Black;
            this.btnListdata.Location = new System.Drawing.Point(296, 0);
            this.btnListdata.Name = "btnListdata";
            this.btnListdata.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnListdata.Size = new System.Drawing.Size(148, 43);
            this.btnListdata.TabIndex = 2;
            this.btnListdata.Text = "Thống Kê";
            this.btnListdata.UseVisualStyleBackColor = false;
            this.btnListdata.Click += new System.EventHandler(this.btnListdata_Click);
            // 
            // btnListService
            // 
            this.btnListService.BackColor = System.Drawing.Color.DarkGray;
            this.btnListService.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnListService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListService.ForeColor = System.Drawing.Color.Black;
            this.btnListService.Location = new System.Drawing.Point(148, 0);
            this.btnListService.Name = "btnListService";
            this.btnListService.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnListService.Size = new System.Drawing.Size(148, 43);
            this.btnListService.TabIndex = 1;
            this.btnListService.Text = "Dịch Vụ";
            this.btnListService.UseVisualStyleBackColor = false;
            this.btnListService.Click += new System.EventHandler(this.btnListService_Click);
            // 
            // btnListRoom
            // 
            this.btnListRoom.BackColor = System.Drawing.Color.DarkGray;
            this.btnListRoom.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnListRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListRoom.ForeColor = System.Drawing.Color.Black;
            this.btnListRoom.Location = new System.Drawing.Point(0, 0);
            this.btnListRoom.Name = "btnListRoom";
            this.btnListRoom.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnListRoom.Size = new System.Drawing.Size(148, 43);
            this.btnListRoom.TabIndex = 0;
            this.btnListRoom.Text = "Phòng";
            this.btnListRoom.UseVisualStyleBackColor = false;
            this.btnListRoom.Click += new System.EventHandler(this.btnListRoom_Click);
            // 
            // pnlList
            // 
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlList.Location = new System.Drawing.Point(0, 43);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(800, 407);
            this.pnlList.TabIndex = 1;
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.panel1);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnListRoom;
        private System.Windows.Forms.Button btnListdata;
        private System.Windows.Forms.Button btnListService;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Button btn_TaoTK;
    }
}