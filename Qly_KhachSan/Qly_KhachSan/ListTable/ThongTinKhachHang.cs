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
    public partial class ThongTinKhachHang : Form
    {
        public ThongTinKhachHang()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * From KHACHHANG";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataTTKH.DataSource = dt1;

                dataTTKH.Columns["makh"].HeaderText = "Mã Khách Hàng";
                dataTTKH.Columns["tenkh"].HeaderText = "Tên Khách Hàng";
                dataTTKH.Columns["sdt"].HeaderText = "Số Điện Thoại";
                dataTTKH.Columns["cccd"].HeaderText = "CCCD";
                
            }
        }
        private void ThongTinKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_AddKH_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = "INSERT INTO KHACHHANG (tenkh, cccd, sdt) " +
                              "VALUES (@tenkh, @cccd, @sdt)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@tenkh", txt_TenKH.Text.Trim());
                cmd1.Parameters.AddWithValue("@cccd", txt_CCCD.Text.Trim());
                cmd1.Parameters.AddWithValue("@sdt", txt_SDT.Text.Trim());


                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Thêm thông tin khách hàng thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    LoadData();

                    txt_TenKH.Text = "";
                    txt_CCCD.Text = "";
                    txt_SDT.Text = "";
                   
                }
                else
                {
                    MessageBox.Show("Thêm thông tin khách hàng thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_SuaKH_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE KHACHHANG SET tenkh = @tenkh, cccd = @cccd ,sdt = @sdt " +
                               "WHERE makh = @makh";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@makh", txt_MaKH.Text);
                cmd.Parameters.AddWithValue("@tenkh", txt_TenKH.Text.Trim());
                cmd.Parameters.AddWithValue("@cccd", txt_CCCD.Text.Trim());
                cmd.Parameters.AddWithValue("@sdt", txt_SDT.Text.Trim());

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    LoadData();
                    txt_MaKH.Text = "";
                    txt_TenKH.Text = "";
                    txt_CCCD.Text = "";
                    txt_SDT.Text = "";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng để cập nhật!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btn_DeleteKH_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE  FROM KHACHHANG WHERE makh = @makh";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@makh", Convert.ToInt32(txt_MaKH.Text.Trim()));// mãkh thuộc kiểu int nên phải chuyển về int

                    conn.Open();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Xoá khách hàng thành công!", "Thông Báo!", MessageBoxButtons.OK);
                        LoadData();
                        txt_MaKH.Text = "";
                        txt_TenKH.Text = "";
                        txt_CCCD.Text = "";
                        txt_SDT.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin khách hàng để xoá!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        // hàm hiển thị tìm kiếm mã kh
        private void SearchKH(int keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM KHACHHANG WHERE makh = @keyword";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@keyword",  keyword );

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dataTTKH.DataSource = dt;
                }
            }
        }
        private void btn_search_Click(object sender, EventArgs e)
        {
            int keyword = Convert.ToInt32(txt_MaKH.Text.Trim());
            SearchKH(keyword);
        }

        private void dataTTKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //click hiện thông tin
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataTTKH.Rows[e.RowIndex];

                txt_MaKH.Text = row.Cells["makh"].Value.ToString();
                txt_CCCD.Text = row.Cells["cccd"].Value.ToString();
                txt_TenKH.Text = row.Cells["tenkh"].Value.ToString();
                txt_SDT.Text = row.Cells["sdt"].Value.ToString();
            }
        }

        
    }
}
