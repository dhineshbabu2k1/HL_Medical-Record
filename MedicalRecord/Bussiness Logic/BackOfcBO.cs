using System;
using MedicalRecord.Data_Access;
using System.Data;

namespace MedicalRecord.Bussiness_Logic
{
    class BackOfcBO
    {

        BackOfcDA ObjBackofcDA = new BackOfcDA();

        public DataTable getDetBO(string OrgCode)
        {
            try
            {
                return ObjBackofcDA.Getdet(OrgCode);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataSet getBackofcBO(int Id)
        {
            try
            {
                return ObjBackofcDA.Getbackofc(Id);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public void InsbackofcBO(int ID, string OrgCode, string LipPro, string biocheblood, string biochechol, string LFT, string Urine, string phyex, string cheex, string micex, string stool)
        {
            try
            {

                ObjBackofcDA.Insbackofc(ID, OrgCode, LipPro, biocheblood, biochechol, LFT, Urine, phyex, cheex, micex, stool);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
        public void EditbackofcBO(int ID, string OrgCode, string LipPro, string biocheblood, string biochechol, string LFT, string Urine, string phyex, string cheex, string micex, string stool)
        {
            try
            {

                ObjBackofcDA.Editbackofc(ID, OrgCode, LipPro, biocheblood, biochechol, LFT, Urine, phyex, cheex, micex, stool);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
    }
}
