using System;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord.Data_Access
{
    class RangeSettingsDA
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        public DataSet GetRangeDetailsDA(int Id, string TaskName)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetRangeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Id", Id));
                cmd.Parameters.Add(new SqlParameter("@CompanyId",Utilities.companycode));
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

        public void UpdateDA(string Id, string hb_malebelow28start, string hb_malebelow28end, string hb_maleabove28start, string hb_maleabove28end, string hb_femalestart, string hb_femaleend, string wbcstart, string wbcend, string neutrostart, string neutroend, string eosinostart, string eosinoend, string monocytestart, string monocyteend, string mchcstart, string mchcend, string esrstart, string esrend, string bloodsugarrandomstart, string bloodsugarrandomend, string serumstart, string serumend, string UREAstart, string UREAend, string totalcholestrolstart, string totalcholestrolend, string tglstart, string tglend, string hdlstart, string hdlend, string sbilirubinstart, string sbilirubinend, string sgotstart, string sgotend, string sgptstart, string sgptend, string sapstart, string sapend, string totalproteinstart, string totalproteinend, string albuminstart, string albuminend, string globuminstart, string globuminend, string agratiostart, string agratioend,string ldhstart,string ldhend,string gammagtstart,string gamagtend,string PlateletCountStart,string PlateletCountEnd,string thyroidprofilestart,string thyroidprofileend,string uricacidstart,string uricacidend,string PSAStart,string PSAEnd, string SerumSodiumStart = "0", string SerumSodiumEnd = "0", string SerumPotassiumStart = "0", string SerumPotassiumEnd = "0", string SerumChlorideStart = "0", string SerumChlorideEnd = "0", string SerumCalciumStart = "0", string SerumCalciumEnd = "0", string BUNStart = "0", string BUNEnd = "0", string VitaminDStart = "0", string VitaminDEnd = "0", string VitaminB12Start = "0", string VitaminB12End = "0")
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetRangeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@hb_malebelow28start", hb_malebelow28start));
                cmd.Parameters.Add(new SqlParameter("@hb_malebelow28end", hb_malebelow28end));
                cmd.Parameters.Add(new SqlParameter("@hb_maleabove28start", hb_maleabove28start));
                cmd.Parameters.Add(new SqlParameter("@hb_maleabove28end", hb_maleabove28end));
                cmd.Parameters.Add(new SqlParameter("@hb_femalestart", hb_femalestart));
                cmd.Parameters.Add(new SqlParameter("@hb_femaleend", hb_femaleend));
                cmd.Parameters.Add(new SqlParameter("@wbcstart", wbcstart));
                cmd.Parameters.Add(new SqlParameter("@wbcend", wbcend));
                cmd.Parameters.Add(new SqlParameter("@neutrostart", neutrostart));
                cmd.Parameters.Add(new SqlParameter("@neutroend", neutroend));
                cmd.Parameters.Add(new SqlParameter("@eosinostart", eosinostart));
                cmd.Parameters.Add(new SqlParameter("@eosinoend", eosinoend));
                cmd.Parameters.Add(new SqlParameter("@monocytestart", monocytestart));
                cmd.Parameters.Add(new SqlParameter("@monocyteend", monocyteend));
                cmd.Parameters.Add(new SqlParameter("@mchcstart", mchcstart));
                cmd.Parameters.Add(new SqlParameter("@mchcend", mchcend));
                cmd.Parameters.Add(new SqlParameter("@esrstart", esrstart));
                cmd.Parameters.Add(new SqlParameter("@esrend", esrend));
                cmd.Parameters.Add(new SqlParameter("@bloodsugarrandomstart", bloodsugarrandomstart));
                cmd.Parameters.Add(new SqlParameter("@bloodsugarrandomend", bloodsugarrandomend));
                cmd.Parameters.Add(new SqlParameter("@serumstart", serumstart));
                cmd.Parameters.Add(new SqlParameter("@serumend", serumend));
                cmd.Parameters.Add(new SqlParameter("@UREAstart", UREAstart));
                cmd.Parameters.Add(new SqlParameter("@UREAend", UREAend));
                cmd.Parameters.Add(new SqlParameter("@totalcholestrolstart", totalcholestrolstart));
                cmd.Parameters.Add(new SqlParameter("@totalcholestrolend", totalcholestrolend));
                cmd.Parameters.Add(new SqlParameter("@tglstart", tglstart));
                cmd.Parameters.Add(new SqlParameter("@tglend", tglend));
                cmd.Parameters.Add(new SqlParameter("@hdlstart", hdlstart));
                cmd.Parameters.Add(new SqlParameter("@hdlend", hdlend));
                cmd.Parameters.Add(new SqlParameter("@sbilirubinstart", sbilirubinstart));
                cmd.Parameters.Add(new SqlParameter("@sbilirubinend", sbilirubinend));
                cmd.Parameters.Add(new SqlParameter("@sgotstart", sgotstart));
                cmd.Parameters.Add(new SqlParameter("@sgotend", sgotend));
                cmd.Parameters.Add(new SqlParameter("@sgptstart", sgptstart));
                cmd.Parameters.Add(new SqlParameter("@sgptend", sgptend));
                cmd.Parameters.Add(new SqlParameter("@sapstart", sapstart));
                cmd.Parameters.Add(new SqlParameter("@sapend", sapend));
                cmd.Parameters.Add(new SqlParameter("@totalproteinstart", totalproteinstart));
                cmd.Parameters.Add(new SqlParameter("@totalproteinend", totalproteinend));
                cmd.Parameters.Add(new SqlParameter("@albuminstart", albuminstart));
                cmd.Parameters.Add(new SqlParameter("@albuminend", albuminend));
                cmd.Parameters.Add(new SqlParameter("@globuminstart", globuminstart));
                cmd.Parameters.Add(new SqlParameter("@globuminend", globuminend));
                cmd.Parameters.Add(new SqlParameter("@agratiostart", agratiostart));
                cmd.Parameters.Add(new SqlParameter("@agratioend", agratioend));
                cmd.Parameters.Add(new SqlParameter("@ldhstart", ldhstart));
                cmd.Parameters.Add(new SqlParameter("@ldhend", ldhend));
                cmd.Parameters.Add(new SqlParameter("@gammagtstart", gammagtstart));
                cmd.Parameters.Add(new SqlParameter("@gamagtend", gamagtend));
                cmd.Parameters.Add(new SqlParameter("@PlateletCountStart", PlateletCountStart));
                cmd.Parameters.Add(new SqlParameter("@PlateletCountEnd", PlateletCountEnd));
                cmd.Parameters.Add(new SqlParameter("@thyroidprofilestart", thyroidprofilestart));
                cmd.Parameters.Add(new SqlParameter("@thyroidprofileend", thyroidprofileend));
                cmd.Parameters.Add(new SqlParameter("@uricacidstart", uricacidstart));
                cmd.Parameters.Add(new SqlParameter("@uricacidend", uricacidend));
                cmd.Parameters.Add(new SqlParameter("@PSAStart", PSAStart));
                cmd.Parameters.Add(new SqlParameter("@PSAEnd", PSAEnd));
                cmd.Parameters.Add(new SqlParameter("@SerumSodiumStart", SerumSodiumStart));
                cmd.Parameters.Add(new SqlParameter("@SerumSodiumEnd", SerumSodiumEnd));
                cmd.Parameters.Add(new SqlParameter("@SerumPotassiumStart", SerumPotassiumStart));
                cmd.Parameters.Add(new SqlParameter("@SerumPotassiumEnd", SerumPotassiumEnd));
                cmd.Parameters.Add(new SqlParameter("@SerumChlorideStart", SerumChlorideStart));
                cmd.Parameters.Add(new SqlParameter("@SerumChlorideEnd", SerumChlorideEnd));
                cmd.Parameters.Add(new SqlParameter("@SerumCalciumStart", SerumCalciumStart));
                cmd.Parameters.Add(new SqlParameter("@SerumCalciumEnd", SerumCalciumEnd));
                cmd.Parameters.Add(new SqlParameter("@BUNStart", BUNStart));
                cmd.Parameters.Add(new SqlParameter("@BUNEnd", BUNEnd));
                cmd.Parameters.Add(new SqlParameter("@VitaminDStart", VitaminDStart));
                cmd.Parameters.Add(new SqlParameter("@VitaminDEnd", VitaminDEnd));
                cmd.Parameters.Add(new SqlParameter("@VitaminB12Start", VitaminB12Start));
                cmd.Parameters.Add(new SqlParameter("@VitaminB12End", VitaminB12End));
                cmd.Parameters.Add(new SqlParameter("@Companyid", Utilities.companycode));
                cmd.Parameters.Add(new SqlParameter("@id", Id));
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

    }
}
