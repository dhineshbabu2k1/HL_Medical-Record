using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;





namespace MedicalRecord.Data_Access
{
    class AbnormalReportDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        

        public DataSet getAbnormalData(string Companycode, string Presenting, string Ref_no, string Emp_id, string Year, string Month, string Bprate, string Bmi, string Age, string Hg, string Tgl, string totch, string Pft, string Aud, string Ref, string Color, string sbr, string Task, string Plant)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetReportDetails";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@CC", Companycode));
                cmd.Parameters.Add(new SqlParameter("@pres", Presenting));
                cmd.Parameters.Add(new SqlParameter("@Ref_no", Ref_no));
                cmd.Parameters.Add(new SqlParameter("@Emp_id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@Year", Year));
                cmd.Parameters.Add(new SqlParameter("@Month", Month));
                cmd.Parameters.Add(new SqlParameter("@Bprate", Bprate));
                cmd.Parameters.Add(new SqlParameter("@Bmi", Bmi));
                cmd.Parameters.Add(new SqlParameter("@Age", Age));
                cmd.Parameters.Add(new SqlParameter("@Hg", Hg));
                cmd.Parameters.Add(new SqlParameter("@Tgl", Tgl));
                cmd.Parameters.Add(new SqlParameter("@Totch", totch));
                cmd.Parameters.Add(new SqlParameter("@Pft", Pft));
                cmd.Parameters.Add(new SqlParameter("@Aud", Aud));
                cmd.Parameters.Add(new SqlParameter("@Ref", Ref));
                cmd.Parameters.Add(new SqlParameter("@Color", Color));
                cmd.Parameters.Add(new SqlParameter("@Sbr", sbr));
                cmd.Parameters.Add(new SqlParameter("@Plant", Plant));	
                cmd.Parameters.Add(new SqlParameter("@Task", Task));
                sda.SelectCommand = cmd;
                ds = new DataSet();
                sda.Fill(ds);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
            return ds;
        }

    }
}
