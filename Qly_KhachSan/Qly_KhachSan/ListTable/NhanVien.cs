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
using System.Text.RegularExpressions; 

namespace Qly_KhachSan.ListTable
{
    
    public partial class NhanVien : Form
    {
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        public NhanVien()
        {
            InitializeComponent();
           
        }
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * From NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataNhanVien.DataSource = dt1;

                dataNhanVien.Columns["manv"].HeaderText = "Mã Nhân Viên";
                dataNhanVien.Columns["tennv"].HeaderText = "Tên Nhân Viên";
                dataNhanVien.Columns["chucvu"].HeaderText = "Chức Vụ";
                dataNhanVien.Columns["sdt"].HeaderText = "Số Điện Thoại";
                dataNhanVien.Columns["cccd"].HeaderText = "CCCD";
                dataNhanVien.Columns["taikhoan"].HeaderText = "Tài Khoản";
                dataNhanVien.Columns["matkhau"].HeaderText = "Mật Khẩu";
            }
        }
        private void NhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            // Kiểm tra SDT và CCCD chỉ chứa số
            if (!Regex.IsMatch(txt_SDT.Text.Trim(), @"^\d{10}$"))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa số và đủ 10 số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(txt_CCCD.Text.Trim(), @"^\d{12}$"))
            {
                MessageBox.Show("CCCD chỉ được chứa số và đủ 12 số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = "INSERT INTO NhanVien (tennv,chucvu,sdt, cccd, taikhoan, matkhau ) " +
                              "VALUES (@tennv, @chucvu, @sdt, @cccd, @taikhoan, @matkhau )";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@tennv", txt_TenNV.Text.Trim());
                cmd1.Parameters.AddWithValue("@chucvu", txt_ChucVu.Text.Trim());
                cmd1.Parameters.AddWithValue("@sdt", txt_SDT.Text.Trim());
                cmd1.Parameters.AddWithValue("@cccd", txt_CCCD.Text.Trim());
                cmd1.Parameters.AddWithValue("@taikhoan", txt_UserName.Text.Trim());
                cmd1.Parameters.AddWithValue("@matkhau", txt_Password.Text.Trim());


                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Cấp tài khoản thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    LoadData();

                    txt_TenNV.Text = "";
                    txt_CCCD.Text = "";
                    txt_SDT.Text = "";
                    txt_ChucVu.Text = "";
                    txt_UserName.Text = "";
                    txt_Password.Text = "";

                }
                else
                {
                    MessageBox.Show("Cấp tài khoản thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            // Kiểm tra SDT và CCCD chỉ chứa số
            if (!Regex.IsMatch(txt_SDT.Text.Trim(), @"^\d{10}$"))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa số và đủ 10 số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(txt_CCCD.Text.Trim(), @"^\d{12}$"))
            {
                MessageBox.Show("CCCD chỉ được chứa số và đủ 12 số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = "UPDATE NhanVien SET  tennv=@tennv,chucvu =  @chucvu,sdt= @sdt, cccd=@cccd, taikhoan=@taikhoan, matkhau= @matkhau " +
                              "where manv =@manv";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@manv", txt_MaNV.Text);
                cmd1.Parameters.AddWithValue("@tennv", txt_TenNV.Text.Trim());
                cmd1.Parameters.AddWithValue("@chucvu", txt_ChucVu.Text.Trim());
                cmd1.Parameters.AddWithValue("@sdt", txt_SDT.Text.Trim());
                cmd1.Parameters.AddWithValue("@cccd", txt_CCCD.Text.Trim());
                cmd1.Parameters.AddWithValue("@taikhoan", txt_UserName.Text.Trim());
                cmd1.Parameters.AddWithValue("@matkhau", txt_Password.Text.Trim());
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Update thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    LoadData();
                    txt_MaNV.Text = "";
                    txt_TenNV.Text = "";
                    txt_CCCD.Text = "";
                    txt_SDT.Text = "";
                    txt_ChucVu.Text = "";
                    txt_UserName.Text = "";
                    txt_Password.Text = "";

                }
                else
                {
                    MessageBox.Show("Update thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Chắc chắn muốn xoá chứ?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE  FROM NhanVien WHERE manv = @manv";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@manv", Convert.ToInt32(txt_MaNV.Text.Trim()));// mãkh thuộc kiểu int nên phải chuyển về int
                    cmd.Parameters.AddWithValue("@tennv", txt_TenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@chucvu", txt_ChucVu.Text.Trim());
                    cmd.Parameters.AddWithValue("@sdt", txt_SDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@cccd", txt_CCCD.Text.Trim());
                    cmd.Parameters.AddWithValue("@taikhoan", txt_UserName.Text.Trim());
                    cmd.Parameters.AddWithValue("@matkhau", txt_Password.Text.Trim());
                    conn.Open();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Đã xoá thành công!", "Thông Báo!", MessageBoxButtons.OK);
                        LoadData();
                        txt_MaNV.Text = "";
                        txt_TenNV.Text = "";
                        txt_CCCD.Text = "";
                        txt_SDT.Text = "";
                        txt_ChucVu.Text = "";
                        txt_UserName.Text = "";
                        txt_Password.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin xoá!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //click hiện thông tin
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataNhanVien.Rows[e.RowIndex];

                txt_MaNV.Text = row.Cells["manv"].Value.ToString();
                txt_CCCD.Text = row.Cells["cccd"].Value.ToString();
                txt_ChucVu.Text = row.Cells["chucvu"].Value.ToString();
                txt_SDT.Text = row.Cells["sdt"].Value.ToString();
                txt_TenNV.Text = row.Cells["tennv"].Value.ToString();
                txt_UserName.Text = row.Cells["taikhoan"].Value.ToString();
                txt_Password.Text = row.Cells["matkhau"].Value.ToString();
            }
        }
    }
}
