using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MedicalRecord.Data_Access;
using System.Data;


namespace MedicalRecord.Bussiness_Logic
{
    class AbnormalReportBO
    {
        AbnormalReportDA ObjAbnormalReportDA = new AbnormalReportDA();

        
        public DataSet getAbnormalData(string Companycode, string Presenting, string Ref_no, string Emp_id, string Year, string Month, string Bprate, string Bmi, string Age, string Hg, string Tgl, string totch, string Pft, string Aud, string Ref, string Color, string sbr, string Task, string Plant)
        {
            try
            {
                return ObjAbnormalReportDA.getAbnormalData(Companycode, Presenting, Ref_no, Emp_id, Year, Month, Bprate, Bmi, Age, Hg, Tgl, totch, Pft, Aud, Ref, Color, sbr, Task, Plant);

            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

    }
}
