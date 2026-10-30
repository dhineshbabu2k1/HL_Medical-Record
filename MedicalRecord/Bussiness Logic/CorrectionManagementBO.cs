using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    
    class CorrectionManagementBO
    {
        CorrectionManagementDA ObjCorrMag = new CorrectionManagementDA();
        public DataTable GetQcDetails(String id)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjCorrMag.GetQcDetails(id);
                return dt;
            }
            catch(Exception ex)
            {
                return new DataTable();
            }
           
        }
        public DataTable GetPRDetails(String id)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjCorrMag.GetPRDetails(id);
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }

        }
    }
}
