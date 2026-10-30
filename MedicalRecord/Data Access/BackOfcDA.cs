using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{
    class BackOfcDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();

        public DataSet Getbackofc(int Id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Backoffice_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetBackOffice"));
                ds = new DataSet();
                Da.SelectCommand = cmd;
                Da.Fill(ds);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return ds;
        }
        public void Insbackofc(int ID, string OrgCode, string LipPro, string biocheblood, string biochechol, string LFT, string Urine, string phyex, string cheex, string micex, string stool)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Backoffice_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@ID", ID));
                cmd.Parameters.Add(new SqlParameter("@OrgCode", OrgCode));
                cmd.Parameters.Add(new SqlParameter("@LipPro", LipPro));
                cmd.Parameters.Add(new SqlParameter("@biocheblood", biocheblood));
                cmd.Parameters.Add(new SqlParameter("@biochechol", biochechol));
                cmd.Parameters.Add(new SqlParameter("@LFT", LFT));
                cmd.Parameters.Add(new SqlParameter("@Urine", Urine));
                cmd.Parameters.Add(new SqlParameter("@phyex", phyex));
                cmd.Parameters.Add(new SqlParameter("@cheex", cheex));
                cmd.Parameters.Add(new SqlParameter("@micex", micex));
                cmd.Parameters.Add(new SqlParameter("@stool", stool));               
                cmd.Parameters.Add(new SqlParameter("@Task", "Insert"));

                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                } cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void Editbackofc(int ID, string OrgCode, string LipPro, string biocheblood, string biochechol, string LFT, string Urine, string phyex, string cheex, string micex, string stool)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Backoffice_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@ID", ID));
                cmd.Parameters.Add(new SqlParameter("@OrgCode", OrgCode));
                cmd.Parameters.Add(new SqlParameter("@LipPro", LipPro));
                cmd.Parameters.Add(new SqlParameter("@biocheblood", biocheblood));
                cmd.Parameters.Add(new SqlParameter("@biochechol", biochechol));
                cmd.Parameters.Add(new SqlParameter("@LFT", LFT));
                cmd.Parameters.Add(new SqlParameter("@Urine", Urine));
                cmd.Parameters.Add(new SqlParameter("@phyex", phyex));
                cmd.Parameters.Add(new SqlParameter("@cheex", cheex));
                cmd.Parameters.Add(new SqlParameter("@micex", micex));
                cmd.Parameters.Add(new SqlParameter("@stool", stool));   
                cmd.Parameters.Add(new SqlParameter("@Task", "Update"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                } cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public DataTable Getdet(string OrgCode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Backoffice_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@OrgCode", OrgCode));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetails"));
                Da.SelectCommand = cmd;
                dt = new DataTable();
                Da.Fill(dt);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return dt;

        }
    }
}
