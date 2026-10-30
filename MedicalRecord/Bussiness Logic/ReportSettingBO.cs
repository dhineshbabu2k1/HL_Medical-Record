using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MedicalRecord.Data_Access;
using System.Data;
using System.Data.SqlClient;
namespace MedicalRecord.Bussiness_Logic
{
    class ReportSettingBO
    {
        ReportSettingDA objRptSet = new ReportSettingDA();
        public bool UpdateReportSettings(string id,string CompanyName, string CompanyCode, string Header, byte[] Image,string Task)
        {
            try
            {
                return objRptSet.UpdateReportSettings(id,CompanyName, CompanyCode, Header, Image, Task);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public int getReportSettinguqid(string CompCode)
        {
            try
            {
                return objRptSet.getReportSettinguqid(CompCode);
            }
            catch(Exception ex)
            {
                return -1;
            }
        }

        public DataTable getReportSettingDetails(string CompCode)
        {
            try
            {
                return objRptSet.getReportSettingDetails(CompCode);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
    }
}
