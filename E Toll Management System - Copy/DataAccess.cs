using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Toll_Management_System
{
   public static class DataAccess
    {
        public static DataTable Data(String query)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-QT6QAPT;Initial Catalog=Toll_Management_System;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(ds);
            return ds.Tables[0];
        }

        public static void Execute(string query, string id)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-NJBKCUM\SQLEXPRESS;Initial Catalog=OOP2LDB;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        public static string ExecuteInsert(string query)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-NJBKCUM\SQLEXPRESS;Initial Catalog=OOP2LDB;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            query = "select SCOPE_IDENTITY() as 'ID';";
            cmd.CommandText = query;
            DataSet ds = new DataSet();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            return dt.Rows[0]["ID"].ToString();

        }
    }
}
