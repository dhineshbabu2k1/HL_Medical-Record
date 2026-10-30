using System;
using System.Data.SqlClient;
using System.Data;

namespace MedicalRecord.Data_Access
{
    class StaffDetailsDA
    {
        //Utilities obj = new Utilities();

        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        public string StaffId;

        public DataTable GetStaffDetailsDA(int Id, string Staff_Id, string TaskName)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetStaffdetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@Staff_Id", Staff_Id));
                cmd.Parameters.Add(new SqlParameter("@Task", TaskName));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return dt;
        }      

        public void InsertDA(string StaffId, string FName, string LName, string Add1, string Add2, string City, string State, string Country, string Postcode, string Phone, string Mobile, string Sex, DateTime DOB, string Uname, string Pwd, string EmailId)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetStaffdetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Staff_Id", StaffId));
                cmd.Parameters.Add(new SqlParameter("@FName", FName));
                cmd.Parameters.Add(new SqlParameter("@SurName", LName));
                cmd.Parameters.Add(new SqlParameter("@Address1", Add1));
                cmd.Parameters.Add(new SqlParameter("@Address2", Add2));
                cmd.Parameters.Add(new SqlParameter("@City", City));
                cmd.Parameters.Add(new SqlParameter("@State", State));
                cmd.Parameters.Add(new SqlParameter("@Country", Country));
                cmd.Parameters.Add(new SqlParameter("@Postcode", Postcode));
                cmd.Parameters.Add(new SqlParameter("@TelNo", Phone));
                cmd.Parameters.Add(new SqlParameter("@MobNo", Mobile));
                cmd.Parameters.Add(new SqlParameter("@Sex", Sex));
                cmd.Parameters.Add(new SqlParameter("@EmailId", EmailId));
                cmd.Parameters.Add(new SqlParameter("@DOB", DOB));
                cmd.Parameters.Add(new SqlParameter("@User_Name", Uname));
                cmd.Parameters.Add(new SqlParameter("@Password", Pwd));
                cmd.Parameters.Add(new SqlParameter("@Created_On", DateTime.Now.Date));
               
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
        public void UpdateDA(int Id,string StaffId, string FName, string LName, string Add1, string Add2, string City, string State, string Country, string Postcode, string Phone, string Mobile, string Sex, DateTime DOB, string Uname, string Pwd, string EmailId)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetStaffdetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Staff_Id", StaffId));
                cmd.Parameters.Add(new SqlParameter("@FName", FName));
                cmd.Parameters.Add(new SqlParameter("@SurName", LName));
                cmd.Parameters.Add(new SqlParameter("@Address1", Add1));
                cmd.Parameters.Add(new SqlParameter("@Address2", Add2));
                cmd.Parameters.Add(new SqlParameter("@City", City));
                cmd.Parameters.Add(new SqlParameter("@State", State));
                cmd.Parameters.Add(new SqlParameter("@Country", Country));
                cmd.Parameters.Add(new SqlParameter("@Postcode", Postcode));
                cmd.Parameters.Add(new SqlParameter("@TelNo", Phone));
                cmd.Parameters.Add(new SqlParameter("@MobNo", Mobile));
                cmd.Parameters.Add(new SqlParameter("@Sex", Sex));
                cmd.Parameters.Add(new SqlParameter("@EmailId", EmailId));
                cmd.Parameters.Add(new SqlParameter("@DOB", DOB));
                cmd.Parameters.Add(new SqlParameter("@User_Name", Uname));
                cmd.Parameters.Add(new SqlParameter("@Password", Pwd));
                cmd.Parameters.Add(new SqlParameter("@Modified_On", DateTime.Now.Date));
               
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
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
        public void DeleteDA(int Id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetStaffdetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@Task", "Delete"));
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
        public DataSet CheckStaffIDDA(int Id, string Staff_Id, string TaskName)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetStaffdetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@Staff_Id", Staff_Id));
                cmd.Parameters.Add(new SqlParameter("@Task", TaskName));
                sda.SelectCommand = cmd;
                ds = new DataSet();
                sda.Fill(ds);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return ds;
        }

        public string GetLoginDetailsDA(string UName, string Pwd, string Task)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetLoginDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@UserName", UName));
                cmd.Parameters.Add(new SqlParameter("@Password", Pwd));
                cmd.Parameters.Add(new SqlParameter("Task", Task));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                StaffId = (string)cmd.ExecuteScalar().ToString();
                if (Conn.State == ConnectionState.Open)
                {                                                       
                    Conn.Close();
                }    
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                StaffId = "";
            }
            return StaffId;
        }
    }
}

