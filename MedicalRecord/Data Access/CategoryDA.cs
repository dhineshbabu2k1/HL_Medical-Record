using System;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{

    class CategoryDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();

        public DataSet GetCatDetailsDA(DateTime year,string Emp_id,string refno,string TaskName,string compcode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetCaterdoryReportDet_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Year", year));
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@Ref_No", refno));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", compcode));                
                cmd.Parameters.Add(new SqlParameter("@Task", TaskName));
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
    }
}
