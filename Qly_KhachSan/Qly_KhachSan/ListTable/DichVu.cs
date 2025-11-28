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
    public partial class DichVu : Form
    {
        
        public DichVu()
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
                dataDichVu.DataSource = dt1;

                dataDichVu.Columns["madv"].HeaderText = "Mã Dịch Vụ";
                dataDichVu.Columns["tendv"].HeaderText = "Tên Dịch Vụ";
                dataDichVu.Columns["dongia"].HeaderText = "Đơn Giá";
                dataDichVu.Columns["donvitinh"].HeaderText = "Đơn Vị Tính";
            }
        }
        private void DichVu_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_AddDichVu_Click(object sender, EventArgs e)
        {
            if (//string.IsNullOrWhiteSpace(txt_MaDichVu.Text) ||
               string.IsNullOrWhiteSpace(txt_TenDichVu.Text) ||
               string.IsNullOrWhiteSpace(txt_DonGia.Text) ||
               string.IsNullOrWhiteSpace(txt_DonViTinh.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi thêm dịch vụ!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO DICHVU ( tendv, dongia, donvitinh) " +
                              "VALUES ( @tendichvu, @dongia, @donvitinh)";
                SqlCommand cmd = new SqlCommand(query, conn);
               
                cmd.Parameters.AddWithValue("@tendichvu", txt_TenDichVu.Text.Trim());
                cmd.Parameters.AddWithValue("@dongia", txt_DonGia.Text.Trim());
                cmd.Parameters.AddWithValue("@donvitinh", txt_DonViTinh.Text.Trim());
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Đã thêm dịch vụ!","Thông báo!",MessageBoxButtons.OK);
                    LoadData();
                    txt_MaDichVu.Text = "";
                    txt_TenDichVu.Text = "";
                    txt_DonGia.Text = "";
                    txt_DonViTinh.Text = "";
                   
                }
                else
                {
                    MessageBox.Show("Thêm dịch vụ thất bại!","Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_DeleteDichVu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá dịch vụ này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM DICHVU WHERE madv = @madichvu";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@madichvu", txt_MaDichVu.Text.Trim());

                    conn.Open();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Đã xoá dịch vụ!","Thông báo!",MessageBoxButtons.OK);
                        LoadData();
                        txt_MaDichVu.Text = "";
                        txt_TenDichVu.Text = "";
                        txt_DonGia.Text = "";
                        txt_DonViTinh.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng để xóa!","Lỗi!",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_UpdateDichVu_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE DICHVU SET tendv = @tendichvu, dongia = @dongia, donvitinh =@donvitinh " +
                               "WHERE madv = @madichvu";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@madichvu", txt_MaDichVu.Text.Trim());
                cmd.Parameters.AddWithValue("@tendichvu", txt_TenDichVu.Text.Trim());
                cmd.Parameters.AddWithValue("@dongia", txt_DonGia.Text.Trim());
                cmd.Parameters.AddWithValue("@donvitinh", txt_DonViTinh.Text.Trim());

                conn.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Cập nhật dịch vụ thành công!","Thông Báo!",MessageBoxButtons.OK);
                    LoadData();
                    txt_MaDichVu.Text = "";
                    txt_TenDichVu.Text = "";
                    txt_DonGia.Text = "";
                    txt_DonViTinh.Text = "";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dịch vụ để cập nhật!", "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataDichVu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //click hiện thông tin
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataDichVu.Rows[e.RowIndex];

                txt_MaDichVu.Text = row.Cells["madv"].Value.ToString();
                txt_TenDichVu.Text = row.Cells["tendv"].Value.ToString();
                txt_DonGia.Text = row.Cells["dongia"].Value.ToString();
                txt_DonViTinh.Text = row.Cells["donvitinh"].Value.ToString();
            }
        }
    }
}
