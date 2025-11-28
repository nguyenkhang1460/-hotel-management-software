using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;


namespace Qly_KhachSan
{
    internal class function
    {
        //truy cập  dữ liệu
        protected SqlConnection GetSqlConnection()
        {
            SqlConnection con = new SqlConnection();
             con.ConnectionString = @"Data Source=LEE_G-PC\SQLEXPRESS; Initial Catalog=QLyKS ;User ID=sa;Password=123456";
            return con;
        }

        // đặt dữ liệu
        public DataSet GetData(String query) { 
            SqlConnection con = GetSqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        //update dữ liệu
        public void setData(String query, String message)
        {
            SqlConnection con = GetSqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show(message,"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public SqlDataReader getForCombo(String query) 
        { 
        SqlConnection con = GetSqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            cmd = new SqlCommand(query,con);
            SqlDataReader sqlDataReader = cmd.ExecuteReader();
            return sqlDataReader;
        }
    }
}
