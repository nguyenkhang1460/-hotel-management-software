using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Net.NetworkInformation;

namespace Qly_KhachSan
{
    public partial class fLogin : Form
    { 
        public fLogin()
        {
            InitializeComponent();
            this.txtUser.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUser_KeyDown);
            this.txtPass.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPass_KeyDown);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            // Kiểm tra nhập liệu rỗng
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", "Thông báo");
                return;
            }

            string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
            // cách 2: string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QLyKS;Integrated Security=True;";

            string query = "SELECT tennv,chucvu FROM NHANVIEN WHERE taikhoan = @taikhoan AND matkhau = @matkhau";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@taikhoan", username);
                    cmd.Parameters.AddWithValue("@matkhau", password);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //+thông tin
                        string tennv = reader["tennv"].ToString();
                        string chucvu = reader["chucvu"].ToString();
                        this.Hide();
                        //mo form chính
                        fFormMainMenu fFormMainMenu = new fFormMainMenu(tennv, chucvu);
                        fFormMainMenu.ShowDialog();

                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }
        private void fexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fLogin_Load(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = true;
        }
        // lệnh thao tác enter
        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                txtPass.Focus();
                e.Handled = true;
            }
        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick(); // Gọi hàm đăng nhập
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                txtUser.Focus();
                e.Handled = true;
            }
        }
        private void btn_Show_Click(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;

            // Thay đổi icon hoặc Text nút nếu muốn (tuỳ chọn)
            if (txtPass.UseSystemPasswordChar)
            {
                btn_Show.Text = "👁"; // Mắt đóng
            }
            else
            {
                btn_Show.Text = "🙈"; // Mắt mở
            }
        }
    }
}
