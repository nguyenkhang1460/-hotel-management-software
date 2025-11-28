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
    public partial class fFormMainMenu : Form
    {
        //thông tin
        private string tennv;
        private string chucvu;
        public fFormMainMenu(string tennv, string chucvu)
        {
            InitializeComponent();
            this.tennv = tennv;
            this.chucvu = chucvu;
        }
        private void fFormMainMenu_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = tennv + " - " + chucvu;    
        }
        //FormChild
        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            pnlDesktop.Controls.Clear();
            currentFormChild = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlDesktop.Controls.Add(childForm);
            pnlDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void btnHeThong_Click(object sender, EventArgs e)
        {
            lblTitle.Text = btnHeThong.Text;
            OpenChildForm(new LeTan(chucvu));
           
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            lblTitle.Text = btnSearch.Text;
            OpenChildForm(new NhanVien());
            
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            fLogin fLogin = new fLogin();
            fLogin.Show();
        }
        private void btn_DoiMK_Click(object sender, EventArgs e)
        {
            lblTitle.Text = btn_DoiMK.Text;
            DoiMK doiMK = new DoiMK();
            doiMK.Show();
        }
       
        //Screen
        private bool isFullScreen=false;
        private bool isMinimized = false;
        private FormWindowState previosWindowState;
        private FormWindowState MiniWindowState;
        private void maximized_Click(object sender, EventArgs e)
        {
            if (!isFullScreen)
            {
                previosWindowState = this.WindowState;
                this.WindowState = FormWindowState.Maximized;
                isFullScreen = true;
            }
            else {
                this.WindowState = previosWindowState;
                isFullScreen=false;
            }  
        }
        private void minimize_Click(object sender, EventArgs e)
        {
            if (!isMinimized)
            {
                 MiniWindowState = this.WindowState;
                 this.WindowState=FormWindowState.Minimized;
                isMinimized = true;
            }
            else
            {
                isMinimized = false;
            }
        }
        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            lblTitle.Text = "HOME";
        }

        
    }
}
