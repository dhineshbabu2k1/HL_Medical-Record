using System;
using System.Data;
using System.Data.SqlClient;


namespace MedicalRecord.Data_Access
{
    class EmployeeMasterDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        public string StaffId;

        public void SaveEmployeeDetails(string CompanyName,string CompanyCode, string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age, 
            string Agent,byte[] img,DateTime dattim)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", ""));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@RefNo", RefNo));
                cmd.Parameters.Add(new SqlParameter("@Dept", Dept));
                cmd.Parameters.Add(new SqlParameter("@Name", Name));
                cmd.Parameters.Add(new SqlParameter("@Gender", Gender));
                cmd.Parameters.Add(new SqlParameter("@Plant", Plant));
                cmd.Parameters.Add(new SqlParameter("@Empid", Empid));
                cmd.Parameters.Add(new SqlParameter("@Grade", Grade));
                cmd.Parameters.Add(new SqlParameter("@Age", Age));
                cmd.Parameters.Add(new SqlParameter("@Agent", Agent));
                cmd.Parameters.Add(new SqlParameter("@Photo",img));
                cmd.Parameters.Add(new SqlParameter("@Joindate", dattim));              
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

        public DataTable getEmployeeDetailswithplant(int month, int year, string companycode,string plant)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Month", month));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", companycode));
                cmd.Parameters.Add(new SqlParameter("@plant", plant));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetailWithPlant"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
            return dt;
        }

        public void UpadteEmployeeDetails(string CompanyName,string id,string CompanyCode, string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age,
           string Agent, byte[] img, int month, int year)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@RefNo", RefNo));
                cmd.Parameters.Add(new SqlParameter("@Dept", Dept));
                cmd.Parameters.Add(new SqlParameter("@Name", Name));
                cmd.Parameters.Add(new SqlParameter("@Gender", Gender));
                cmd.Parameters.Add(new SqlParameter("@Plant", Plant));
                cmd.Parameters.Add(new SqlParameter("@Empid", Empid));
                cmd.Parameters.Add(new SqlParameter("@Grade", Grade));
                cmd.Parameters.Add(new SqlParameter("@Age", Age));
                cmd.Parameters.Add(new SqlParameter("@Agent", Agent));
                cmd.Parameters.Add(new SqlParameter("@Photo", img));
                cmd.Parameters.Add(new SqlParameter("@Month", month));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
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
        public DataTable getEmployeeDetails()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetail"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch(Exception ex)
            {
                return new DataTable();
            }
            return dt;
        }
        public DataTable getEmployeeDetails(int month,int year)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Month", month));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetailwithref"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
            return dt;
        }
        public DataTable getEmployeeDetails(int month, int year,string companycode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Month", month));
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", companycode));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetDetailwithrefcode"));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
            return dt;
        }
        public void DelEmployeeDetails(int id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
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
    }
}
