using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace QLCTCN.DAO
{
    class Database
    {
        public SqlConnection cn;
        public SqlDataAdapter da;
        public Database()
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
            cn = new SqlConnection(connString);
        }
        public DataTable laydl(string sql)
        {
            da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public void ExcuteNonQuery(SqlCommand cmd)
        {
            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public string timkq(string sql)
        {
            object kq;
            SqlCommand cmd = new SqlCommand(sql, cn);
            cn.Open();
            kq = cmd.ExecuteScalar();
            cn.Close();
            return kq?.ToString() ?? "";
        }
    }
}
