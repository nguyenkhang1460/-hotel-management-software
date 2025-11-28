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
    public partial class HoaDon : Form
    {
        public HoaDon()
        {
            InitializeComponent();
            
        }
        string connectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=Qly_KSTU ;User ID=sa;Password=123456";
       
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * From HOADON";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                dataListHD.DataSource = dt1;

                dataListHD.Columns["Mahd"].HeaderText = "Mã Hoá Đơn";
                dataListHD.Columns["mactdp"].HeaderText = "Mã CT Phòng";
                dataListHD.Columns["ngaylap"].HeaderText = "Ngày Lập";
                dataListHD.Columns["tongtien"].HeaderText = "Tổng Tiền";
                dataListHD.Columns["htthanhtoan"].HeaderText = "HT Thanh Toán";
            }
        }
        private void LoadComboBoxData()
        {
            //load dữ liệu chạy combobox mã Phòng
            string query = "SELECT mactdp, maphong FROM CTDATPHONG WHERE trangthai = N'Chờ Thanh Toán'";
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
        private void HoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxData();
        }
        decimal TinhTienPhong(int mactdp)
        {
            //hàm tính tổng tiền phòng
            string query = @"SELECT DATEDIFF(DAY, ngayden, ngaydi) * lp.gia AS tienphong
                            FROM CTDATPHONG dp
                            JOIN PHONG p ON dp.maphong = p.maphong
                            JOIN LOAIPHONG lp ON p.maloai = lp.maloai
                            WHERE dp.mactdp = @mactdp";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mactdp", mactdp);

                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        decimal TinhTienDichVu(int mactdp)
        {
            //hàm tính tiền dịch vụ
            string query = @"SELECT SUM(dv.dongia * dv.soluong) 
                            FROM (
                                SELECT DICHVU.dongia, CTDICHVU.soluong
                                FROM CTDICHVU
                                JOIN DICHVU ON CTDICHVU.madv = DICHVU.madv
                                WHERE CTDICHVU.mactdp = @mactdp
                            ) AS dv";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mactdp", mactdp);

                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }
        }
        int TaoMoiHoaDon(int mactdp, string hinhThucThanhToan)
        {
            decimal tienPhong = TinhTienPhong(mactdp);
            decimal tienDichVu = TinhTienDichVu(mactdp);
            decimal tongTien = tienPhong + tienDichVu;

            string query = @"INSERT INTO HOADON (mactdp, ngaylap, tongtien, htthanhtoan)
                            VALUES (@mactdp, @ngaylap, @tongtien, @htthanhtoan);
                            SELECT SCOPE_IDENTITY();";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mactdp", mactdp);
                cmd.Parameters.AddWithValue("@ngaylap", DateTime.Now);
                cmd.Parameters.AddWithValue("@tongtien", tongTien);
                cmd.Parameters.AddWithValue("@htthanhtoan", hinhThucThanhToan);

                conn.Open();
                int mahd = Convert.ToInt32(cmd.ExecuteScalar());// cho biết mã hd vừa dc tự động tạo sau khi insert into
                conn.Close();

                // Cập nhật trạng thái đặt phòng về "Đã Thanh Toán"
                CapNhatTrangThaiDatPhong(mactdp);

                MessageBox.Show("Tạo hóa đơn thành công! Mã hóa đơn: " + mahd, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return mahd;
            }
        }
        void CapNhatTrangThaiDatPhong(int mactdp)
        {
            string queryGetMaPhong = "SELECT maphong FROM CTDATPHONG WHERE mactdp = @mactdp";
            string queryUpdateCTDP = "UPDATE CTDATPHONG SET trangthai = N'Đã Thanh Toán' WHERE mactdp = @mactdp";
            string queryUpdatePhong = "UPDATE PHONG SET tinhtrang = N'Trống' WHERE maphong = @maphong";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Lấy mã phòng từ mã chi tiết đặt phòng
                SqlCommand cmdGetMaPhong = new SqlCommand(queryGetMaPhong, conn);
                cmdGetMaPhong.Parameters.AddWithValue("@mactdp", mactdp);
                object result = cmdGetMaPhong.ExecuteScalar();

                if (result != null)
                {
                    string maPhong = result.ToString();

                    // Cập nhật CTDATPHONG: đã thanh toán
                    SqlCommand cmdUpdateCTDP = new SqlCommand(queryUpdateCTDP, conn);
                    cmdUpdateCTDP.Parameters.AddWithValue("@mactdp", mactdp);
                    cmdUpdateCTDP.ExecuteNonQuery();

                    // Cập nhật tình trạng phòng
                    SqlCommand cmdUpdatePhong = new SqlCommand(queryUpdatePhong, conn);
                    cmdUpdatePhong.Parameters.AddWithValue("@maphong", maPhong);
                    cmdUpdatePhong.ExecuteNonQuery();
                }

                conn.Close();
            }
        }
      
        private void btn_LapHoaDon_Click(object sender, EventArgs e)
        {
            if (cbb_MaPhong.SelectedValue == null || cbb_HTTToan.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn mã đặt phòng và hình thức thanh toán!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int mactdp = Convert.ToInt32(cbb_MaPhong.SelectedValue);
            string hinhThucTT = cbb_HTTToan.SelectedItem.ToString();

            int mahd = TaoMoiHoaDon(mactdp, hinhThucTT);
            //  lấy mã hd vừa tạo  chuyền đến và gọi form inhd
            InHoaDon frm = new InHoaDon(mahd);
            frm.ShowDialog();
        }

        
    }
}
