using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace Qly_KhachSan.ListTable
{
    public partial class InHoaDon : Form
    {
        private int _mahd;
        private SqlConnection conn = new SqlConnection(@"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456");
        public InHoaDon(int mahd)
        {
            InitializeComponent();
            _mahd = mahd;
            LoadHoaDon();
        }
        void LoadHoaDon()
        {
            string query = @" SELECT hd.mahd, hd.ngaylap, hd.tongtien, hd.htthanhtoan,
                                   kh.tenkh, kh.sdt, p.tenphong,
                                   DATEDIFF(DAY, dp.ngayden, dp.ngaydi) * lp.gia AS tienphong
                            FROM HOADON hd
                            JOIN CTDATPHONG dp ON hd.mactdp = dp.mactdp
                            JOIN KHACHHANG kh ON dp.makh = kh.makh
                            JOIN PHONG p ON dp.maphong = p.maphong
                            JOIN LOAIPHONG lp ON p.maloai = lp.maloai
                            WHERE hd.mahd = @mahd";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@mahd", _mahd);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                lblMaHD.Text = reader["mahd"].ToString();
                lblNgayLap.Text = Convert.ToDateTime(reader["ngaylap"]).ToShortDateString();
                lblHTTT.Text = reader["htthanhtoan"].ToString();
                lblTenKH.Text = reader["tenkh"].ToString();
                lblPhong.Text = reader["tenphong"].ToString();
                lblTienPhong.Text = ((decimal)reader["tienphong"]).ToString("N0") + " VND";

                decimal tienPhong = (decimal)reader["tienphong"];
                decimal tongTien = (decimal)reader["tongtien"];
                lblTongTien.Text = tongTien.ToString("N0") + " VND";
                lblTienDV.Text = (tongTien - tienPhong).ToString("N0") + " VND";
            }
            reader.Close();

            // Load danh sách dịch vụ
            string queryDV = @"SELECT dv.tendv, dv.donvitinh, dv.dongia, ctdv.soluong,
                                       dv.dongia * ctdv.soluong AS thanhtien
                                FROM HOADON hd
                                JOIN CTDATPHONG dp ON hd.mactdp = dp.mactdp
                                JOIN CTDICHVU ctdv ON dp.mactdp = ctdv.mactdp
                                JOIN DICHVU dv ON ctdv.madv = dv.madv
                                WHERE hd.mahd = @mahd";

            SqlDataAdapter da = new SqlDataAdapter(queryDV, conn);
            da.SelectCommand.Parameters.AddWithValue("@mahd", _mahd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvDichVu.DataSource = dt;

            dgvDichVu.Columns["tendv"].HeaderText = "Tên Dịch Vụ";
            dgvDichVu.Columns["donvitinh"].HeaderText = "Đơn Vị Tính";
            dgvDichVu.Columns["dongia"].HeaderText = "Đơn Giá";
            dgvDichVu.Columns["soluong"].HeaderText = "Số Lượng";
            dgvDichVu.Columns["thanhtien"].HeaderText = "Thành Tiền";
            conn.Close();
        }

       

      

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng in đang được phát triển.", "Thông báo");
        }

        
    }
}
