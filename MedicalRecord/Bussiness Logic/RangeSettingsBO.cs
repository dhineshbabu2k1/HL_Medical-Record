using System;
using System.Data;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    class RangeSettingsBO
    {

        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        RangeSettingsDA ObjRangeSettingsDA = new RangeSettingsDA();

        public void UpdateBA(string Id, string hb_malebelow28start, string hb_malebelow28end, string hb_maleabove28start, string hb_maleabove28end, string hb_femalestart, string hb_femaleend, string wbcstart, string wbcend, string neutrostart, string neutroend, string eosinostart, string eosinoend, string monocytestart, string monocyteend, string mchcstart, string mchcend, string esrstart, string esrend, string bloodsugarrandomstart, string bloodsugarrandomend, string serumstart, string serumend, string UREAstart, string UREAend, string totalcholestrolstart, string totalcholestrolend, string tglstart, string tglend, string hdlstart, string hdlend, string sbilirubinstart, string sbilirubinend, string sgotstart, string sgotend, string sgptstart, string sgptend, string sapstart, string sapend, string totalproteinstart, string totalproteinend, string albuminstart, string albuminend, string globuminstart, string globuminend, string agratiostart, string agratioend, string ldhstart, string ldhend,string gammagtstart,string gamagtend,string PlateletCountStart,string PlateletCountEnd,string thyroidprofilestart,string thyroidprofileend,string uricacidstart,string uricacidend,string PSAStart,string PSAEnd, string SerumSodiumStart = "0", string SerumSodiumEnd = "0", string SerumPotassiumStart = "0", string SerumPotassiumEnd = "0", string SerumChlorideStart = "0", string SerumChlorideEnd = "0", string SerumCalciumStart = "0", string SerumCalciumEnd = "0", string BUNStart = "0", string BUNEnd = "0", string VitaminDStart = "0", string VitaminDEnd = "0", string VitaminB12Start = "0", string VitaminB12End = "0")
        {
            try
            {
                ObjRangeSettingsDA.UpdateDA(Id,hb_malebelow28start,hb_malebelow28end,hb_maleabove28start,hb_maleabove28end,hb_femalestart,hb_femaleend,wbcstart,wbcend,neutrostart, neutroend,eosinostart,eosinoend, monocytestart, monocyteend,mchcstart,mchcend,esrstart,esrend,bloodsugarrandomstart,bloodsugarrandomend,serumstart,serumend,UREAstart,UREAend,totalcholestrolstart,totalcholestrolend,tglstart,tglend,hdlstart,hdlend,sbilirubinstart,sbilirubinend,sgotstart,sgotend,sgptstart,sgptend,sapstart,sapend,totalproteinstart,totalproteinend,albuminstart,albuminend,globuminstart,globuminend,agratiostart,agratioend, ldhstart, ldhend, gammagtstart, gamagtend, PlateletCountStart, PlateletCountEnd, thyroidprofilestart, thyroidprofileend, uricacidstart, uricacidend, PSAStart, PSAEnd, SerumSodiumStart, SerumSodiumEnd, SerumPotassiumStart, SerumPotassiumEnd, SerumChlorideStart, SerumChlorideEnd, SerumCalciumStart, SerumCalciumEnd, BUNStart, BUNEnd, VitaminDStart, VitaminDEnd, VitaminB12Start, VitaminB12End);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public DataSet GetRangeDetailsBO(int Id, string TaskName)
        {
            try
            {
                return ObjRangeSettingsDA.GetRangeDetailsDA(Id, TaskName);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }          
        }

    }
}
