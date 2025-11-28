using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Qly_KhachSan.ListTable;

namespace Qly_KhachSan
{
    public partial class LeTan : Form
    {
       
        private string chucvu;
        public LeTan( string chucvu)
        {
            InitializeComponent(); 
            this.chucvu = chucvu;
        }
        

        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            pnlList.Controls.Clear();
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlList.Controls.Add(childForm);
            pnlList.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            //lblTitle.Text = childForm.Text;
        }

        private void btnBookRoom_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DangKyPhong());
        }

        private void btnAndGuest_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ThongTinKhachHang());
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DangKyDichVu());
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HoaDon());
        }

        private void btn_CTPhong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ChiTietPhong());
        }

        private void LeTan_Load(object sender, EventArgs e)
        {
            if (chucvu == "Lễ Tân")
            {
                btn_ListRoom.Visible = false;
                btn_ListService.Visible = false;
                btn_Listdata.Visible = false;
                btn_TaoTK.Visible = false;
            }
          
        }

        private void btn_ListRoom_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Phong());
        }

        private void btn_ListService_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ListTable.DichVu());
        }

        private void btn_Listdata_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ThongKe());
        }

        private void btn_TaoTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NhanVien());
        }
    }
}
