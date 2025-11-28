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

namespace Qly_KhachSan.ListTable
{
    public partial class DoiMK : Form
    {
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        public DoiMK()
        {
            InitializeComponent();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            string npw = txt_newPassword.Text;
            string npw1 = txt_newPassword1.Text;
            if (npw != npw1) 
            {
                MessageBox.Show("Mật khẩu mới không trùng khớp");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = "UPDATE NhanVien SET  taikhoan=@taikhoan, matkhau= @matkhau " +
                              "where taikhoan=@taikhoan";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                
                cmd1.Parameters.AddWithValue("@taikhoan", txt_UserName.Text.Trim());
                cmd1.Parameters.AddWithValue("@matkhau", txt_newPassword.Text.Trim());
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông Báo!", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Tài khoản mật khẩu không đúng!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


            this.Close();
            fLogin fLogin = new fLogin();
            fLogin.Show();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
