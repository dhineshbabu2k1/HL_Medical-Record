using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{
    class ReportSettingDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        public bool UpdateReportSettings(string id,string CompanyName, string CompanyCode, string Header, byte[] Image, string Task)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UpdateReportSetting_Sp";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@Header", Header));
                cmd.Parameters.Add(new SqlParameter("@Image", Image));
                cmd.Parameters.Add(new SqlParameter("@Task", Task));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }               
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return false;
            }
        }

        public int getReportSettinguqid(string CompCode)
        {
            try
            {
                DataTable dt = new DataTable();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UpdateReportSetting_Sp";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();               
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompCode));
                cmd.Parameters.Add(new SqlParameter("@Task", "Select"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    return (int)dt.Rows[0][0];
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return -1;
            }
        }

        public DataTable getReportSettingDetails(string CompCode)
        {
            try
            {
                DataTable dt = new DataTable();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UpdateReportSetting_Sp";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompCode));
                cmd.Parameters.Add(new SqlParameter("@Task", "Select_all"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return new DataTable();
            }
        }

    }
}
