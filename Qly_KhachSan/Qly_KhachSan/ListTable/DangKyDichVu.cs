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
    public partial class DangKyDichVu : Form
    {
        public DangKyDichVu()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * From DICHVU";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataDKyDIchVu.DataSource = dt1;

                dataDKyDIchVu.Columns["madv"].HeaderText = "Mã Dịch Vụ";
                dataDKyDIchVu.Columns["tendv"].HeaderText = "Tên Dịch Vụ";
                dataDKyDIchVu.Columns["dongia"].HeaderText = "Đơn Giá";
                dataDKyDIchVu.Columns["donvitinh"].HeaderText = "Đơn Vị Tính";
                
            }
        }
        private void LoadComboBoxData()
        {
            //load dữ liệu chạy combobox mã Phòng
            string query = "SELECT mactdp, maphong FROM CTDATPHONG WHERE trangthai = N'Chờ Thanh Toán' ";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbb_MaPhong.DataSource = dt;
                cbb_MaPhong.DisplayMember = "maphong";       // Cột hiển thị
                cbb_MaPhong.ValueMember = "mactdp";    // Giá trị ngầm
                
            }
        }
        private void DangKyDichVu_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxData();
        }

        private void dataDKyDIchVu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //click chọn dataview hiện thông tin lên txt
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataDKyDIchVu.Rows[e.RowIndex];

                txt_Madv.Text = row.Cells["madv"].Value.ToString();
                txt_Tendv.Text = row.Cells["tendv"].Value.ToString();
                txt_DonGia.Text = row.Cells["dongia"].Value.ToString();
                
            }
        }

        private void btn_DangKyDv_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // đăng ký dịch vụ cho phòng
                conn.Open();
                string query1 = "INSERT INTO CTDICHVU (mactdp, madv, soluong) " +
                              "VALUES (@mactdp, @madv, @soluong)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@mactdp", Convert.ToInt32(cbb_MaPhong.SelectedValue)); //chuyển đổi combobox chuỗi về int
                cmd1.Parameters.AddWithValue("@madv", Convert.ToInt32(txt_Madv.Text));
                cmd1.Parameters.AddWithValue("@soluong", txt_SoLuong.Text.Trim());

                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Thêm dịch vụ thành công!", "Thông Báo!", MessageBoxButtons.OK);
                    
                    LoadData();
                    txt_Madv.Text = "";
                    txt_Tendv.Text = "";
                    txt_SoLuong.Text = "";
                    txt_DonGia.Text = "";
                    cbb_MaPhong.Text = "";
                }
                else
                {
                    MessageBox.Show("Thêm dịch vụ thất bại!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
