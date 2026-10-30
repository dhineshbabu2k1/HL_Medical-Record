using System;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{
    class OrganizationDetailDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();    

        public void SaveOrganizationDetails(int parentid,string OrgCode, string OrgName, string Address, string PlantName, string Mobileno)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@ParentId", parentid));
                cmd.Parameters.Add(new SqlParameter("@OrgCode", OrgCode));
                cmd.Parameters.Add(new SqlParameter("@OrgName", OrgName));
                cmd.Parameters.Add(new SqlParameter("@Address", Address));
                cmd.Parameters.Add(new SqlParameter("@PlantName", PlantName));
                cmd.Parameters.Add(new SqlParameter("@MobileNo", Mobileno));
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
        public void UpadteOrganizationDetails(int id,int parentid, string OrgCode, string OrgName, string Address, string PlantName, string Mobileno)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@ParentId", parentid));
                cmd.Parameters.Add(new SqlParameter("@OrgCode", OrgCode));
                cmd.Parameters.Add(new SqlParameter("@OrgName", OrgName));
                cmd.Parameters.Add(new SqlParameter("@Address", Address));
                cmd.Parameters.Add(new SqlParameter("@PlantName", PlantName));
                cmd.Parameters.Add(new SqlParameter("@MobileNo", Mobileno));                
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
        public DataTable getOrganizationDetails()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();       
                cmd.Parameters.Add(new SqlParameter("@Task", "GetMainDetail"));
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

        public DataTable getsubOrganizationDetails()
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", "GetSubDetails"));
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

        public DataTable getcombobindDetails(string task)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", task));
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
        public DataTable getcombobindDetails(string task,string compcode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@OrgCode", compcode));
                cmd.Parameters.Add(new SqlParameter("@Task", task));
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

        public DataTable getOrganizationDetailsbyid(int id)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetOrgMainDetailsById"));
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

        public DataTable getsubOrganizationDetailsbyid(int id,int parentid)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id",id));
                cmd.Parameters.Add(new SqlParameter("@ParentId", parentid));
                cmd.Parameters.Add(new SqlParameter("@Task", "GetOrgSubDetailsById"));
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

        public void DelOrgDetails(int id, int parentid)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetOrgdet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@ParentId", parentid));
                cmd.Parameters.Add(new SqlParameter("@Task", "Delete"));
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
