
using System.Data;
using System.Data.SqlClient;
using System;
namespace MedicalRecord.Data_Access
{
    class CompanySettingsDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();

        public int ID;
        public string ShopId;
        public string Name;
        public string Address;
        public string City;
        public string Postcode;
        public string State;
        public string Country;
        public string Phone;
        public string Mobile;
        public string Fax;
        public string EmailId;
        public string Website;
        public string Location;
        public string User_Name;
        public string Password;
        public string GMailId;
        public string GMailPassword;
 

        public DataTable GetDetails()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "CompanySettings_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetails"));
                Da.SelectCommand = cmd;
                dt = new DataTable();
                Da.Fill(dt);
            }
            catch (Exception ex)
            {
               // WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return dt;
        }

        public void Update()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "CompanySettings_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Company_Id", ShopId));
                cmd.Parameters.Add(new SqlParameter("@Name", Name));
                cmd.Parameters.Add(new SqlParameter("@Address", Address));
                cmd.Parameters.Add(new SqlParameter("@City", City));
                cmd.Parameters.Add(new SqlParameter("@Postcode", Postcode));
                cmd.Parameters.Add(new SqlParameter("@State", State));
                cmd.Parameters.Add(new SqlParameter("@Country", Country));
                cmd.Parameters.Add(new SqlParameter("@Phone", Phone));
                cmd.Parameters.Add(new SqlParameter("@Mobile", Mobile));
                cmd.Parameters.Add(new SqlParameter("@Fax", Fax));
                cmd.Parameters.Add(new SqlParameter("@EmailId", EmailId));
                cmd.Parameters.Add(new SqlParameter("@Website", Website));
                cmd.Parameters.Add(new SqlParameter("@Location", Location));
                cmd.Parameters.Add(new SqlParameter("@User_Name", User_Name));
                cmd.Parameters.Add(new SqlParameter("@Password", Password));
                cmd.Parameters.Add(new SqlParameter("@GMailId", GMailId));
                cmd.Parameters.Add(new SqlParameter("@GMailPassword", GMailPassword));              
                cmd.Parameters.Add(new SqlParameter("@Id", ID));              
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
               // ClsProgram.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }
}
