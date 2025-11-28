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
    public partial class DangKyPhong : Form
    {
        public DangKyPhong()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        
        private void LoadData()
        {
            //Hiển thị dữ liệu lên datagridview
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PHONG.maphong, PHONG.tenphong, PHONG.tinhtrang, LOAIPHONG.tenloai, LOAIPHONG.gia FROM PHONG " +
                    "JOIN  LOAIPHONG ON PHONG.maloai = LOAIPHONG.maloai";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataDatPhong.DataSource = dt1;

                dataDatPhong.Columns["maphong"].HeaderText = "Mã Phòng";
                dataDatPhong.Columns["tenphong"].HeaderText = "Tên Phòng";
                dataDatPhong.Columns["tinhtrang"].HeaderText = "Tình Trạng";
                dataDatPhong.Columns["tenloai"].HeaderText = "Tên Loại";
                dataDatPhong.Columns["gia"].HeaderText = "Giá";
                
            }
        }
        private void LoadComboBoxData()
        {
            //load dữ liệu chạy combobox mãKH
            string query = "SELECT makh FROM KHACHHANG";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbb_MaKH.DataSource = dt;
                cbb_MaKH.DisplayMember = "makh";       // Cột hiển thị
                cbb_MaKH.ValueMember = "makh";    // Giá trị ngầm

            }
        }
        private void DangKyPhong_Load(object sender, EventArgs e)
        {
            
            LoadData();
            LoadComboBoxData();
        }

        private void dataDatPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //sự kiện click chọn dataview hiện thông tin lên txt
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataDatPhong.Rows[e.RowIndex];

                txt_MaPhong.Text = row.Cells["maphong"].Value.ToString();
                txt_GiaPhong.Text = row.Cells["gia"].Value.ToString();
                txt_LoaiPhong.Text = row.Cells["tenloai"].Value.ToString();
                txt_TenPhong.Text = row.Cells["tenphong"].Value.ToString();
            }
        }

        private void btn_Book_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //đặt phòng trước và chờ khách đến nhận
                conn.Open();
                string query1 = "INSERT INTO CTDATPHONG (makh, maphong, ngaydat,ngayden,ngaydi,trangthai) " +
                              "VALUES (@makh, @maphong, @ngaydat, @ngayden, @ngaydi, @trangthai)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@makh", Convert.ToInt32(cbb_MaKH.SelectedValue)); //chuyển đổi combobox chuỗi về int
                cmd1.Parameters.AddWithValue("@maphong", Convert.ToInt32(txt_MaPhong.Text));
                cmd1.Parameters.AddWithValue("@ngaydat", dateTimeDat.Value);
                cmd1.Parameters.AddWithValue("@ngayden", dateTimeNhan.Value);
                cmd1.Parameters.AddWithValue("@ngaydi", dateTimeTra.Value);
                cmd1.Parameters.AddWithValue("@trangthai", "Chờ nhận");

                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Đặt phòng thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    //thay đổi tinh trạng phòng sau khi đặt phòng
                    string query2 = "UPDATE Phong SET tinhtrang = @tinhtrang " +
                               "WHERE maPhong = @maPhong";
                    SqlCommand cmd2 = new SqlCommand(query2, conn);

                    cmd2.Parameters.AddWithValue("@tinhtrang", "Đã đặt");
                    cmd2.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                    cmd2.ExecuteNonQuery();

                    LoadData();
                    txt_MaPhong.Text = "";
                    txt_GiaPhong.Text = "";
                    txt_LoaiPhong.Text = "";
                    txt_TenPhong.Text = "";
                    cbb_MaKH.Text = "";
                }
                else
                {
                    MessageBox.Show("Đặt phòng thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            txt_MaPhong.Text = "";
            txt_GiaPhong.Text = "";
            txt_LoaiPhong.Text = "";
            txt_TenPhong.Text = "";
            cbb_MaKH.Text = "";
        }

        private void btn_DangKy_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // đăng ký nhận phòng vào giao phòng
                conn.Open();
                string query1 = "INSERT INTO CTDATPHONG (makh, maphong, ngaydat,ngayden,ngaydi,trangthai) " +
                              "VALUES (@makh, @maphong, @ngaydat, @ngayden, @ngaydi, @trangthai)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@makh", Convert.ToInt32(cbb_MaKH.SelectedValue)); //chuyển đổi combobox chuỗi về int
                cmd1.Parameters.AddWithValue("@maphong", Convert.ToInt32(txt_MaPhong.Text));
                cmd1.Parameters.AddWithValue("@ngaydat", dateTimeDat.Value);
                cmd1.Parameters.AddWithValue("@ngayden", dateTimeNhan.Value);
                cmd1.Parameters.AddWithValue("@ngaydi", dateTimeTra.Value);
                cmd1.Parameters.AddWithValue("@trangthai", "Chờ Thanh Toán");

                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Đăng ký phòng thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    //thay đổi tinh trạng phòng  sau khi đăng ký giao nhận phòng
                    string query2 = "UPDATE Phong SET tinhtrang = @tinhtrang " +
                               "WHERE maPhong = @maPhong";
                    SqlCommand cmd2 = new SqlCommand(query2, conn);

                    cmd2.Parameters.AddWithValue("@tinhtrang", "Hết");
                    cmd2.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));
                    cmd2.ExecuteNonQuery();
                   
                    LoadData();
                    txt_MaPhong.Text = "";
                    txt_GiaPhong.Text = "";
                    txt_LoaiPhong.Text = "";
                    txt_TenPhong.Text = "";
                    cbb_MaKH.Text = "";
                }
                else
                {
                    MessageBox.Show("Đăng ký phòng thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // lọc theo tình trạng phòng
        private void LoadDataPhong(string tinhTrang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PHONG.maphong, PHONG.tenphong, PHONG.tinhtrang, " +
                               "LOAIPHONG.tenloai, LOAIPHONG.gia " +
                               "FROM PHONG " +
                               "JOIN LOAIPHONG ON PHONG.maloai = LOAIPHONG.maloai " +
                               "WHERE PHONG.tinhtrang = @TinhTrang";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@TinhTrang", tinhTrang);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataDatPhong.DataSource = dt1;
            }
        }
        private void btn_Trong_Click(object sender, EventArgs e)
        {
            LoadDataPhong("Trống");
        }

        
        private void btn_All_Click(object sender, EventArgs e)
        {
            LoadData();
           
        }

        private void btn_Dadat_Click(object sender, EventArgs e)
        {
            LoadDataPhong("Đã đặt");
        }

       
    }
}
