using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{
    class accessrightsDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();

        public DataSet GetStaffName(int Id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Accessrights_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetStaffNames"));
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

        public DataSet GetStaffAccess(int Id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Accessrights_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@StaffId", Id));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetails"));
                Da.SelectCommand = cmd;
                ds = new DataSet();
                Da.Fill(ds);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return ds;

        }

        public void InsAccessRights(int Id, string settings, string staffmngmt, string staffaccess, string orgmngmt, string empmngmt, string medmaster, string qcmngmt, string correction, string printmngmt, string workstatus, string reports)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Accessrights_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                
                cmd.Parameters.Add(new SqlParameter("@StaffId", Id));
                cmd.Parameters.Add(new SqlParameter("@settings", settings));
                cmd.Parameters.Add(new SqlParameter("@staffmngmt", staffmngmt));
                cmd.Parameters.Add(new SqlParameter("@staffaccess", staffaccess));
                cmd.Parameters.Add(new SqlParameter("@orgmngmt", orgmngmt));
                cmd.Parameters.Add(new SqlParameter("@empmngmt", empmngmt));
                cmd.Parameters.Add(new SqlParameter("@medmaster", medmaster));
                cmd.Parameters.Add(new SqlParameter("@qcmngmt", qcmngmt));
                cmd.Parameters.Add(new SqlParameter("@correction", correction));
                cmd.Parameters.Add(new SqlParameter("@printmngmt", printmngmt));
                cmd.Parameters.Add(new SqlParameter("@workstatus", workstatus));
                cmd.Parameters.Add(new SqlParameter("@reports", reports));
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

        public void EditAccessRights(int Id, string settings, string staffmngmt, string staffaccess, string orgmngmt, string empmngmt, string medmaster, string qcmngmt, string correction, string printmngmt, string workstatus, string reports)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Accessrights_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@StaffId", Id));
                cmd.Parameters.Add(new SqlParameter("@settings", settings));
                cmd.Parameters.Add(new SqlParameter("@staffmngmt", staffmngmt));
                cmd.Parameters.Add(new SqlParameter("@staffaccess", staffaccess));
                cmd.Parameters.Add(new SqlParameter("@orgmngmt", orgmngmt));
                cmd.Parameters.Add(new SqlParameter("@empmngmt", empmngmt));
                cmd.Parameters.Add(new SqlParameter("@medmaster", medmaster));
                cmd.Parameters.Add(new SqlParameter("@qcmngmt", qcmngmt));
                cmd.Parameters.Add(new SqlParameter("@correction", correction));
                cmd.Parameters.Add(new SqlParameter("@printmngmt", printmngmt));
                cmd.Parameters.Add(new SqlParameter("@workstatus", workstatus));
                cmd.Parameters.Add(new SqlParameter("@reports", reports));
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

        public DataTable GetStaffAccessRight()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetStaffMgmt";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", "GetStaffAccessRights"));
                cmd.Parameters.Add(new SqlParameter("@Id", Properties.Settings.Default.SId));
                dt = new DataTable();
                Da.SelectCommand = cmd;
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