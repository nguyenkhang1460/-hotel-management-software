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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Qly_KhachSan.ListTable
{
    public partial class Phong : Form
    {
       
        public Phong()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
       
        private void LoadData()
        {
            //load dữ liệu chạy datagridview
            using (SqlConnection conn = new SqlConnection(connectionString))
            {  
                string query = "SELECT PHONG.maphong, PHONG.tenphong, PHONG.tinhtrang, LOAIPHONG.tenloai, LOAIPHONG.gia FROM PHONG " +
                    "JOIN  LOAIPHONG ON PHONG.maloai = LOAIPHONG.maloai";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataphong.DataSource = dt;

                dataphong.Columns["maphong"].HeaderText = "Mã Phòng";
                dataphong.Columns["tenphong"].HeaderText = "Tên Phòng";
                dataphong.Columns["tinhtrang"].HeaderText = "Tình Trạng";
                dataphong.Columns["tenloai"].HeaderText = "Tên Loại";
                dataphong.Columns["gia"].HeaderText = "Giá";
                
            }
        }
        private void LoadComboBoxData()
        {
            //load dữ liệu chạy combobox mã loại phòng _tên phòng
            string query = "SELECT maloai, tenloai FROM LOAIPHONG";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ccb_MaLoaiPhong.DataSource = dt;
                ccb_MaLoaiPhong.DisplayMember = "tenloai";       // Cột hiển thị
                ccb_MaLoaiPhong.ValueMember = "maloai";    // Giá trị ngầm
               
            }
        }
        private void Phong_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxData();
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            //kiễm tra rỗng
            //if (//string.IsNullOrWhiteSpace(txt_MaPhong.Text) ||
            //   string.IsNullOrWhiteSpace(txt_TenPhong.Text) ||
            //    string.IsNullOrWhiteSpace(ccb_MaLoaiPhong.Text) ||
            //   // string.IsNullOrWhiteSpace(txt_Gia.Text) ||
            //   string.IsNullOrWhiteSpace(ccb_TinhTrang.Text))
            //{
            //    MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi thêm phòng!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = "INSERT INTO PHONG (tenphong, tinhtrang, maloai) " +
                              "VALUES (@tenphong, @tinhtrang, @maloai)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@maloai", Convert.ToInt32(ccb_MaLoaiPhong.SelectedValue)); //chuyển đổi combobox chuỗi về int
                cmd1.Parameters.AddWithValue("@tenphong", txt_TenPhong.Text.Trim());
                cmd1.Parameters.AddWithValue("@tinhtrang", ccb_TinhTrang.Text);

          
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Thêm phòng thành công!","Thông Báo!",MessageBoxButtons.OK);
                    LoadData();
                   
                    txt_TenPhong.Text = "";
                    ccb_TinhTrang.Text = "";
                     ccb_MaLoaiPhong.Text = "";
                    txt_Gia.Text = "";
                }
                else
                {
                    MessageBox.Show("Thêm phòng thất bại!","Lỗi!",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá phòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    
                    string query = "DELETE FROM Phong WHERE maPhong = @maPhong";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@maPhong", Convert.ToInt32(txt_MaPhong.Text));// mã phòng thuộc kiểu int nên phải chuyển về int
                    conn.Open();

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Xóa phòng thành công!");
                        LoadData();
                        txt_MaPhong.Text = "";
                        txt_TenPhong.Text = "";
                        ccb_TinhTrang.Text = "";
                        txt_Gia.Text = "";
                        ccb_MaLoaiPhong.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng để xóa!");
                    }
                }
            }
        }

        private void btnUpdateRoom_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Phong SET tenphong = @tenphong, maloai = @maloai ,tinhtrang = @tinhtrang " +
                               "WHERE maPhong = @maPhong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maphong", txt_MaPhong.Text);
                cmd.Parameters.AddWithValue("@tenphong", txt_TenPhong.Text.Trim());
                cmd.Parameters.AddWithValue("@maloai", Convert.ToInt32(ccb_MaLoaiPhong.SelectedValue));
                cmd.Parameters.AddWithValue("@tinhtrang", ccb_TinhTrang.Text);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Cập nhật phòng thành công!");
                    LoadData();
                    txt_MaPhong.Text = "";
                    txt_TenPhong.Text = "";
                    ccb_TinhTrang.Text = "";
                    txt_Gia.Text = "";
                    ccb_MaLoaiPhong.Text = "";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phòng để cập nhật!");
                }
            }
        }

        private void dataphong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //click hiện thông tin
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataphong.Rows[e.RowIndex];

                txt_Gia.Text = row.Cells["gia"].Value.ToString();
                txt_TenPhong.Text = row.Cells["tenphong"].Value.ToString();
                txt_MaPhong.Text = row.Cells["maphong"].Value.ToString();
            }
        }
    }
}
