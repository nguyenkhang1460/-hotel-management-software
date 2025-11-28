using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Qly_KhachSan.ListTable;

namespace Qly_KhachSan
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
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

        private void btnListRoom_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Phong());
        }

        private void btnListService_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ListTable.DichVu());
        }

        private void btnListdata_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ThongKe());
        }

        private void btn_TaoTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NhanVien());
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }
    }
}
