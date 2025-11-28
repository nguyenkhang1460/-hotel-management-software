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
    public partial class ChiTietPhong : Form
    {
        public ChiTietPhong()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        private void LoadData()
        {
            //Hiển thị dữ liệu lên datagridview
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT makh, maphong, ngaydat, ngayden, ngaydi, trangthai FROM CTDATPHONG";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataCTPhong.DataSource = dt1;

                
                dataCTPhong.Columns["makh"].HeaderText = "Mã Khách Hàng";
                dataCTPhong.Columns["maphong"].HeaderText = "Mã Phòng";
                dataCTPhong.Columns["ngaydat"].HeaderText = "Ngày Đặt";
                dataCTPhong.Columns["ngayden"].HeaderText = "Ngày Đến";
                dataCTPhong.Columns["ngaydi"].HeaderText = "Ngày Đi";
                dataCTPhong.Columns["trangthai"].HeaderText = "Trạng Thái";
            }
        }
        private void ChiTietPhong_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void btn_Nhan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query2 = "UPDATE CTDATPHONG SET trangthai = @TrangThai " +
                               "WHERE maPhong = @maPhong";
                SqlCommand cmd2 = new SqlCommand(query2, conn);

                cmd2.Parameters.AddWithValue("@TrangThai", "Chờ Thanh Toán");
                cmd2.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                cmd2.ExecuteNonQuery();
                if (cmd2.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Đã nhận phòng!", "Thông Báo!", MessageBoxButtons.OK);
                    string query1 = "UPDATE Phong SET tinhtrang = @tinhtrang " +
                               "WHERE maPhong = @maPhong";
                    SqlCommand cmd1 = new SqlCommand(query1, conn);

                    cmd1.Parameters.AddWithValue("@tinhtrang", "Hết");
                    cmd1.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                    cmd1.ExecuteNonQuery();
                    LoadData();
                    txt_MaPhong.Text = "";
                    txt_MaKH.Text = "";
                    txt_TrangThai.Text = "";

                }
                else
                {
                    MessageBox.Show("Nhận phòng thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query2 = "UPDATE CTDATPHONG SET trangthai = @TrangThai " +
                               "WHERE maPhong = @maPhong";
                SqlCommand cmd2 = new SqlCommand(query2, conn);

                cmd2.Parameters.AddWithValue("@TrangThai", "Đã Huỷ");
                cmd2.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                cmd2.ExecuteNonQuery();
                if (cmd2.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Huỷ đặt phòng phòng!", "Thông Báo!", MessageBoxButtons.OK);
                    string query3 = "UPDATE Phong SET tinhtrang = @tinhtrang " +
                               "WHERE maPhong = @maPhong";
                    SqlCommand cmd3 = new SqlCommand(query3, conn);

                    cmd3.Parameters.AddWithValue("@tinhtrang", "Trống");
                    cmd3.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                    cmd3.ExecuteNonQuery();
                    LoadData();
                    txt_MaPhong.Text = "";
                    txt_MaKH.Text = "";
                    txt_TrangThai.Text = "";

                }
                else
                {
                    MessageBox.Show("Huỷ đặt phòng thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        private void dataCTPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //sự kiện click chọn dataview hiện thông tin lên txt
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataCTPhong.Rows[e.RowIndex];

                txt_MaKH.Text = row.Cells["makh"].Value.ToString();
                txt_MaPhong.Text = row.Cells["maphong"].Value.ToString();
                txt_TrangThai.Text = row.Cells["trangthai"].Value.ToString();
                
            }
        }

        // lọc theo tình trạng phòng
        private void LoadDataCTPhong(string TrangThai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT makh, maphong, ngaydat, ngayden, ngaydi, trangthai FROM CTDATPHONG " +
                               "WHERE trangthai = @TrangThai";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@TrangThai", TrangThai);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataCTPhong.DataSource = dt1;
            }
        }

        private void btn_ChoThanhToan_Click(object sender, EventArgs e)
        {
            LoadDataCTPhong("Chờ Thanh Toán");
        }

        private void btn_ChoNhan_Click(object sender, EventArgs e)
        {
            LoadDataCTPhong("Chờ nhận");
        }

        private void btn_DaHuy_Click(object sender, EventArgs e)
        {
            LoadDataCTPhong("Đã Huỷ");
        }

        private void btn_All_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
