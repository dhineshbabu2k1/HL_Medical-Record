using System.Data;
using System.Data.SqlClient;
using System;

namespace MedicalRecord.Data_Access
{
    class QCManageDA
    {

        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();


        public void SaveQc(string CompanyCode, string RefNo, string Empid, DateTime year, bool general, bool lab1, bool lab2, bool systemic, bool family, string comment,bool urinine,bool status)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Compcode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@Refno", RefNo));
                cmd.Parameters.Add(new SqlParameter("@Empid", Empid));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@Generaldet", general));
                cmd.Parameters.Add(new SqlParameter("@Labrpt1", lab1));
                cmd.Parameters.Add(new SqlParameter("@Laprpt2", lab2));
                cmd.Parameters.Add(new SqlParameter("@Systemic", systemic));
                cmd.Parameters.Add(new SqlParameter("@Family", family));
                cmd.Parameters.Add(new SqlParameter("@Comment", comment));
                cmd.Parameters.Add(new SqlParameter("@Labrpt3", urinine));
                cmd.Parameters.Add(new SqlParameter("@Status", status));                
                cmd.Parameters.Add(new SqlParameter("@Staffid", Properties.Settings.Default.SId));
                cmd.Parameters.Add(new SqlParameter("@Task", "Insert"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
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

        public void UpdateQc(int id, string CompanyCode, string RefNo, string Empid, DateTime year, bool general, bool lab1, bool lab2, bool systemic, bool family, string comment, bool urinine,bool status)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", id));
                cmd.Parameters.Add(new SqlParameter("@Compcode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@Refno", RefNo));
                cmd.Parameters.Add(new SqlParameter("@Empid", Empid));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@Generaldet", general));
                cmd.Parameters.Add(new SqlParameter("@Labrpt1", lab1));
                cmd.Parameters.Add(new SqlParameter("@Laprpt2", lab2));
                cmd.Parameters.Add(new SqlParameter("@Systemic", systemic));
                cmd.Parameters.Add(new SqlParameter("@Family", family));
                cmd.Parameters.Add(new SqlParameter("@Comment", comment));
                cmd.Parameters.Add(new SqlParameter("@Labrpt3", urinine));
                cmd.Parameters.Add(new SqlParameter("@Status", status)); 
                cmd.Parameters.Add(new SqlParameter("@Staffid", Properties.Settings.Default.SId));
                cmd.Parameters.Add(new SqlParameter("@Task", "Update"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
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

        public DataTable GetQCDetailsDA(DateTime year, string Emp_id, string refno, string TaskName, string compcode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@Empid", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@Refno", refno));
                cmd.Parameters.Add(new SqlParameter("@Compcode", compcode));
                cmd.Parameters.Add(new SqlParameter("@Task", TaskName));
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

        public DataTable GetQCDetailscorrectionDA()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", "GetKotno"));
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
     
        public DataTable GetMissingRandomQCDA(string companycode,string task)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "MissingrecordranQC";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Companycode", companycode));
                cmd.Parameters.Add(new SqlParameter("@Task", task));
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

        public DataTable GetQCDetailsPrintDA(DateTime selectdt)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@QcDate", selectdt));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetPrintKotno"));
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

        public void UpdateQcStatus(int id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", id));
                cmd.Parameters.Add(new SqlParameter("@Task", "UpdateStatus"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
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

        public void UpdateQcPrintStatus(int id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "QCDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", id));
                cmd.Parameters.Add(new SqlParameter("@Task", "Updateprintstatus"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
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
    }
}
