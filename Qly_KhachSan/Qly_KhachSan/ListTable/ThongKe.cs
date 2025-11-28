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
    public partial class ThongKe : Form
    {
        public ThongKe()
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
                dataHoaDon.DataSource = dt1;

                dataHoaDon.Columns["Mahd"].HeaderText = "Mã Hoá Đơn";
                dataHoaDon.Columns["mactdp"].HeaderText = "Mã CT Phòng";
                dataHoaDon.Columns["ngaylap"].HeaderText = "Ngày Lập";
                dataHoaDon.Columns["tongtien"].HeaderText = "Tổng Tiền";
                dataHoaDon.Columns["htthanhtoan"].HeaderText = "HT Thanh Toán";
            }
        }
        private void ThongKe_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadThongKehoadon(DateTime fromDate, DateTime toDate)
        {
            string query = "SELECT mahd, mactdp, ngaylap, tongtien , htthanhtoan " +
                   "FROM Hoadon " +
                   "WHERE ngaylap >= @fromDate AND ngaylap <= @toDate";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@toDate", toDate.Date.AddDays(1).AddTicks(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataHoaDon.DataSource = dt;

                    // Đặt lại tên cột
                    //dataHoaDon.Columns["mahd"].HeaderText = "Mã hóa đơn";
                    //dataHoaDon.Columns["mactdp"].HeaderText = "Mã chi tiết đặt phòng";     
                    //dataHoaDon.Columns["ngaylap"].HeaderText = "Ngày lập hóa đơn";
                    //dataHoaDon.Columns["tongtien"].HeaderText = "Tổng tiền";
                    //dataHoaDon.Columns["htthanhtoan"].HeaderText = "Hình thức thanh toán";

                    // Tính tổng doanh thu
                    decimal tongDoanhThu = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["tongtien"] != DBNull.Value)
                            tongDoanhThu += Convert.ToDecimal(row["tongtien"]);
                    }

                    // Hiển thị vào TextBox
                    txt_DoanhThu.Text = tongDoanhThu.ToString("N0") + " VND";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTime_In.Value;
            DateTime toDate = dataTime_out.Value;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }

            LoadThongKehoadon(fromDate, toDate);
        }
    }
}
