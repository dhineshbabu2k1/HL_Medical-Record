using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalRecord
{
    class Utilities
    {
        Bussiness_Logic.RangeSettingsBO ObjRangeSettingsBO = new Bussiness_Logic.RangeSettingsBO();

        DataSet ds = new DataSet();
        DataTable dt = new DataTable();

        public static string ErrMessage;
        public static string UserName;
        public static int PermissionID = 0;
        public static string CMessage = "";
        public static int sHeight = 0;
        public static int sWidth = 0;
        public static string GmailId;
        public static string GPassword;
        public static string num;
        public static bool MDFKopen = false;
        public static bool MPassCheck = false;
        public static int companycode = 0;

        /// <summary>
        /// Sets the HeaderHidden RDLC parameter when the currently loaded report defines it.
        /// </summary>
        public static void SetHeaderHiddenIfSupported(Microsoft.Reporting.WinForms.ReportViewer reportViewer, bool isHeaderVisible)
        {
            if (reportViewer == null) return;
            try
            {
                if (reportViewer.LocalReport.GetParameters()["HeaderHidden"] != null)
                {
                    Microsoft.Reporting.WinForms.ReportParameter[] param = new Microsoft.Reporting.WinForms.ReportParameter[1];
                    param[0] = new Microsoft.Reporting.WinForms.ReportParameter("HeaderHidden", (!isHeaderVisible).ToString().ToLower());
                    reportViewer.LocalReport.SetParameters(param);
                }
            }
            catch (Exception ex)
            {
                WriteLog(DateTime.Now + " : " + ex.StackTrace + Environment.NewLine + ex.Message);
            }
        }

        private static string UiSettingsPath
        {
            get { return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ui_settings.txt"); }
        }

        public static Dictionary<string, string> LoadUiSettings()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (System.IO.File.Exists(UiSettingsPath))
                {
                    foreach (string line in System.IO.File.ReadAllLines(UiSettingsPath))
                    {
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                        int idx = line.IndexOf('=');
                        if (idx > 0)
                        {
                            string k = line.Substring(0, idx).Trim();
                            string v = line.Substring(idx + 1);
                            dict[k] = v;
                        }
                    }
                }
            }
            catch { }
            return dict;
        }

        public static void SaveUiSettings(Dictionary<string, string> updates)
        {
            try
            {
                var dict = LoadUiSettings();
                foreach (var kv in updates)
                    dict[kv.Key] = kv.Value ?? "";
                var lines = new List<string>();
                foreach (var kv in dict.OrderBy(x => x.Key))
                    lines.Add(kv.Key + "=" + kv.Value);
                System.IO.File.WriteAllLines(UiSettingsPath, lines.ToArray());
            }
            catch { }
        }


        /*Medicalmaster Dynamic Values for heamogram*/
        public static double Ghb_malebelow28start;
        public static double Ghb_malebelow28end;
        public static double Ghb_maleabove28start;
        public static double Ghb_maleabove28end;
        public static double Ghb_femalestart;
        public static double Ghb_femaleend;
        public static int Gwbcstart;
        public static int Gwbcend;
        public static int Gneutrostart;
        public static int Gneutroend;
        public static int Geosinostart;
        public static int Geosinoend;
        public static int Gmonocytestart;
        public static int Gmonocyteend;
        public static int Gmchcstart;
        public static int Gmchcend;
        public static int Gesrstart;
        public static int Gesrend;

        /*Medicalmaster Dynamic Values for lipid*/

        public static int Gbloodsugarrandomstart;
        public static int Gbloodsugarrandomend;
        public static double Gserumstart;
        public static double Gserumend;
        public static int GUREAstart;
        public static int GUREAend;
        public static int Gtotalcholestrolstart;
        public static int Gtotalcholestrolend;
        public static int Gtglstart;
        public static int Gtglend;
        public static int Ghdlstart;
        public static int Ghdlend;
        public static double Gsbilirubinstart;
        public static double Gsbilirubinend;
        public static int Gsgotstart;
        public static int Gsgotend;
        public static int Gsgptstart;
        public static int Gsgptend;
        public static int Gsapstart;
        public static int Gsapend;
        public static double Gtotalproteinstart;
        public static double Gtotalproteinend;
        public static double Galbuminstart;
        public static double Galbuminend;
        public static double Gglobuminstart;
        public static double Gglobuminend;
        public static double Gagratiostart;
        public static double Gagratioend;
        public static int Gldhstart;
        public static int Gldhend;

        public static int Ggammagtstart;
        public static int Ggamagtend;
        public static double GPlateletCountStart;
        public static double GPlateletCountEnd;
        public static double Gthyroidprofilestart;
        public static double Gthyroidprofileend;
        public static double Guricacidstart;
        public static double Guricacidend;
        public static double GPSAStart;
        public static double GPSAEnd;
        public static double GHemoglobin_A1c_HbA1c_Start;
        public static double GHemoglobin_A1c_HbA1c_End;
        public static double T3Start;
        public static double T3End;
        public static double T4Start;
        public static double T4End;
        public static double SerumSodiumStart = 136.0;
        public static double SerumSodiumEnd = 146.0;
        public static double SerumPotassiumStart = 3.5;
        public static double SerumPotassiumEnd = 5.1;
        public static double SerumChlorideStart = 98.0;
        public static double SerumChlorideEnd = 107.0;
        public static double SerumCalciumStart = 8.8;
        public static double SerumCalciumEnd = 10.6;
        public static double GBUNStart = 8.10;
        public static double GBUNEnd = 19.87;
        public static double GVitaminDStart = 30.0;
        public static double GVitaminDEnd = 100.0;
        public static double GVitaminB12Start = 197.0;
        public static double GVitaminB12End = 771.0;
        



        public static SqlConnection GetConnection()
        {
            try
            {
                string Conn;               
                Conn = Properties.Settings.Default.MConnectionString;
                SqlConnection Connect = new SqlConnection(Conn);
                return Connect;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public DataSet GetDataSet(string strQuery)
        {
            SqlConnection connection = GetConnection();
            SqlDataAdapter da;
            SqlCommandBuilder cmd;
            DataSet ds = new DataSet();
            try
            {
                da = new SqlDataAdapter(strQuery, connection);
                cmd = new SqlCommandBuilder(da);
                da.Fill(ds);
                return ds;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public DataTable GetDataTable(string strQuery)
        {
            SqlConnection connection = GetConnection();
            SqlDataAdapter da;
            SqlCommandBuilder cmd;
            DataTable dt = new DataTable();
            try
            {
                da = new SqlDataAdapter(strQuery, connection);
                cmd = new SqlCommandBuilder(da);
                da.Fill(dt);
                return dt;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void WriteLog(string message)
        {
            try
            {
                string logFile = String.Empty;
                System.IO.StreamWriter logWriter;
                logFile = Application.StartupPath + "\\Error.log";
                if (System.IO.File.Exists(logFile))
                {
                    logWriter = System.IO.File.AppendText(logFile);
                }
                else
                {
                    logWriter = System.IO.File.CreateText(logFile);
                }
                logWriter.WriteLine(message);
                logWriter.Close();
            }
            catch (Exception e)
            { }
        }

        public static void Message(string Msg)
        {
            ErrMessage = Msg;
            MedicalRecord.Presentation.WPF.Message ObjMessgBox = new MedicalRecord.Presentation.WPF.Message();
            ObjMessgBox.ShowDialog();
        }
        public static void ConfirmMessage(string Msg)
        {
            ErrMessage = Msg;
            MedicalRecord.Presentation.WPF.ConfirmMessage ObjConfirmMessage = new MedicalRecord.Presentation.WPF.ConfirmMessage();
            ObjConfirmMessage.ShowDialog();            
        }

        public void Bind()
        {
            try
            {
                ds = new DataSet();
                ds = ObjRangeSettingsBO.GetRangeDetailsBO(0, "GetDetails");
                dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    Ghb_malebelow28start = double.Parse(dt.Rows[0]["hb_malebelow28start"].ToString());
                    Ghb_malebelow28end = double.Parse(dt.Rows[0]["hb_malebelow28end"].ToString());
                    Ghb_maleabove28start = double.Parse(dt.Rows[0]["hb_maleabove28start"].ToString());
                    Ghb_maleabove28end = double.Parse(dt.Rows[0]["hb_maleabove28end"].ToString());
                    Ghb_femalestart = double.Parse(dt.Rows[0]["hb_femalestart"].ToString());
                    Ghb_femaleend = double.Parse(dt.Rows[0]["hb_femaleend"].ToString());
                    Gwbcstart = int.Parse(dt.Rows[0]["wbcstart"].ToString());
                    Gwbcend = int.Parse(dt.Rows[0]["wbcend"].ToString());
                    Gneutrostart = int.Parse(dt.Rows[0]["neutrostart"].ToString());
                    Gneutroend = int.Parse(dt.Rows[0]["neutroend"].ToString());
                    Geosinostart = int.Parse(dt.Rows[0]["eosinostart"].ToString());
                    Geosinoend = int.Parse(dt.Rows[0]["eosinoend"].ToString());
                    Gmonocytestart = int.Parse(dt.Rows[0]["monocytestart"].ToString());
                    Gmonocyteend = int.Parse(dt.Rows[0]["monocyteend"].ToString());
                    Gmchcstart = int.Parse(dt.Rows[0]["mchcstart"].ToString());
                    Gmchcend = int.Parse(dt.Rows[0]["mchcend"].ToString());
                    Gesrstart = int.Parse(dt.Rows[0]["esrstart"].ToString());
                    Gesrend = int.Parse(dt.Rows[0]["esrend"].ToString());
                    Gbloodsugarrandomstart = int.Parse(dt.Rows[0]["bloodsugarrandomstart"].ToString());
                    Gbloodsugarrandomend = int.Parse(dt.Rows[0]["bloodsugarrandomend"].ToString());
                    Gserumstart = double.Parse(dt.Rows[0]["serumstart"].ToString());
                    Gserumend = double.Parse(dt.Rows[0]["serumend"].ToString());
                    GUREAstart = int.Parse(dt.Rows[0]["UREAstart"].ToString());
                    GUREAend = int.Parse(dt.Rows[0]["UREAend"].ToString());
                    Gtotalcholestrolstart = int.Parse(dt.Rows[0]["totalcholestrolstart"].ToString());
                    Gtotalcholestrolend = int.Parse(dt.Rows[0]["totalcholestrolend"].ToString());
                    Gtglstart = int.Parse(dt.Rows[0]["tglstart"].ToString());
                    Gtglend = int.Parse(dt.Rows[0]["tglend"].ToString());
                    Ghdlstart = int.Parse(dt.Rows[0]["hdlstart"].ToString());
                    Ghdlend = int.Parse(dt.Rows[0]["hdlend"].ToString());
                    Gsbilirubinstart = double.Parse(dt.Rows[0]["sbilirubinstart"].ToString());
                    Gsbilirubinend = double.Parse(dt.Rows[0]["sbilirubinend"].ToString());
                    Gsgotstart = int.Parse(dt.Rows[0]["sgotstart"].ToString());
                    Gsgotend = int.Parse(dt.Rows[0]["sgotend"].ToString());
                    Gsgptstart = int.Parse(dt.Rows[0]["sgptstart"].ToString());
                    Gsgptend = int.Parse(dt.Rows[0]["sgptend"].ToString());
                    Gsapstart = int.Parse(dt.Rows[0]["sapstart"].ToString());
                    Gsapend = int.Parse(dt.Rows[0]["sapend"].ToString());
                    Gtotalproteinstart = double.Parse(dt.Rows[0]["totalproteinstart"].ToString());
                    Gtotalproteinend = double.Parse(dt.Rows[0]["totalproteinend"].ToString());
                    Galbuminstart = double.Parse(dt.Rows[0]["albuminstart"].ToString());
                    Galbuminend = double.Parse(dt.Rows[0]["albuminend"].ToString());
                    Gglobuminstart = double.Parse(dt.Rows[0]["globuminstart"].ToString());
                    Gglobuminend = double.Parse(dt.Rows[0]["globuminend"].ToString());
                    Gagratiostart = double.Parse(dt.Rows[0]["agratiostart"].ToString());
                    Gagratioend = double.Parse(dt.Rows[0]["agratioend"].ToString());
                    Gldhstart = int.Parse(dt.Rows[0]["ldhstart"].ToString());
                    Gldhend = int.Parse(dt.Rows[0]["ldhend"].ToString());

                    Ggammagtstart = int.Parse(dt.Rows[0]["gammagtstart"].ToString());
                    Ggamagtend  = int.Parse(dt.Rows[0]["gamagtend"].ToString());
                    GPlateletCountStart = double.Parse(dt.Rows[0]["PlateletCountStart"].ToString());
                    GPlateletCountEnd = double.Parse(dt.Rows[0]["PlateletCountEnd"].ToString());
                    Gthyroidprofilestart = double.Parse(dt.Rows[0]["thyroidprofilestart"].ToString());
                    Gthyroidprofileend = double.Parse(dt.Rows[0]["thyroidprofileend"].ToString());
                    Guricacidstart = double.Parse(dt.Rows[0]["uricacidstart"].ToString());
                    Guricacidend = double.Parse(dt.Rows[0]["uricacidend"].ToString());
                    GPSAStart = double.Parse(dt.Rows[0]["PSAStart"].ToString());
                    GPSAEnd = double.Parse(dt.Rows[0]["PSAEnd"].ToString());
                    GHemoglobin_A1c_HbA1c_Start = double.Parse(dt.Rows[0]["Hemoglobin_A1c_HbA1c_Start"].ToString());
                    GHemoglobin_A1c_HbA1c_End = double.Parse(dt.Rows[0]["Hemoglobin_A1c_HbA1c_End"].ToString());
                    T3Start = double.Parse(dt.Rows[0]["T3Start"].ToString());
                    T3End = double.Parse(dt.Rows[0]["T3End"].ToString());
                    T4Start = double.Parse(dt.Rows[0]["T4Start"].ToString());
                    T4End = double.Parse(dt.Rows[0]["T4End"].ToString());                    
                    if (dt.Columns.Contains("SerumSodiumStart") && dt.Rows[0]["SerumSodiumStart"] != DBNull.Value)
                    {
                        SerumSodiumStart = double.Parse(dt.Rows[0]["SerumSodiumStart"].ToString());
                        SerumSodiumEnd = double.Parse(dt.Rows[0]["SerumSodiumEnd"].ToString());
                        SerumPotassiumStart = double.Parse(dt.Rows[0]["SerumPotassiumStart"].ToString());
                        SerumPotassiumEnd = double.Parse(dt.Rows[0]["SerumPotassiumEnd"].ToString());
                        SerumChlorideStart = double.Parse(dt.Rows[0]["SerumChlorideStart"].ToString());
                        SerumChlorideEnd = double.Parse(dt.Rows[0]["SerumChlorideEnd"].ToString());
                        SerumCalciumStart = double.Parse(dt.Rows[0]["SerumCalciumStart"].ToString());
                        SerumCalciumEnd = double.Parse(dt.Rows[0]["SerumCalciumEnd"].ToString());
                    }

                    if (dt.Columns.Contains("BUNStart") && dt.Rows[0]["BUNStart"] != DBNull.Value)
                    {
                        GBUNStart = double.Parse(dt.Rows[0]["BUNStart"].ToString());
                        GBUNEnd = double.Parse(dt.Rows[0]["BUNEnd"].ToString());
                    }

                    if (dt.Columns.Contains("VitaminDStart") && dt.Rows[0]["VitaminDStart"] != DBNull.Value)
                    {
                        double.TryParse(dt.Rows[0]["VitaminDStart"].ToString(), out GVitaminDStart);
                        double.TryParse(dt.Rows[0]["VitaminDEnd"].ToString(), out GVitaminDEnd);
                        double.TryParse(dt.Rows[0]["VitaminB12Start"].ToString(), out GVitaminB12Start);
                        double.TryParse(dt.Rows[0]["VitaminB12End"].ToString(), out GVitaminB12End);
                    }

                }              
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }

}
