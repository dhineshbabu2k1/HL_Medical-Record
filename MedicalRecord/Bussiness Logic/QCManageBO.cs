using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MedicalRecord.Data_Access;
using System.Data;

namespace MedicalRecord.Bussiness_Logic
{
    class QCManageBO
    {
        QCManageDA ObjQcmgmtDa = new QCManageDA();

        public bool Savedetails(string CompanyCode, string RefNo, string Empid, DateTime year, bool general, bool lab1, bool lab2, bool systemic, bool family, string comment, bool urinine, bool status)
        {
            try
            {
                ObjQcmgmtDa.SaveQc(CompanyCode, RefNo, Empid, year, general, lab1, lab2, systemic, family, comment, urinine, status);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Updatedetails(int id, string CompanyCode, string RefNo, string Empid, DateTime year, bool general, bool lab1, bool lab2, bool systemic, bool family, string comment, bool urinine, bool status)
        {
            try
            {
                ObjQcmgmtDa.UpdateQc(id, CompanyCode, RefNo, Empid, year, general, lab1, lab2, systemic, family, comment, urinine, status);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool UpdateQcStatus(int id)
        {
            try
            {
                ObjQcmgmtDa.UpdateQcStatus(id);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateQcPrintStatus(int id)
        {
            try
            {
                ObjQcmgmtDa.UpdateQcPrintStatus(id);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable getQCDetBO(DateTime year, string Emp_id, string refno, string TaskName, string compcode)
        {
            try
            {
                return ObjQcmgmtDa.GetQCDetailsDA(year, Emp_id, refno, TaskName, compcode);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable GetQCDetailscorrectionBO()
        {
            try
            {
                return ObjQcmgmtDa.GetQCDetailscorrectionDA();
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }


        public DataTable GetMissingRandomQCBO(string companycode, string task)
        {
            try
            {
                return ObjQcmgmtDa.GetMissingRandomQCDA(companycode,task);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable GetQCDetailsPrintBO(DateTime selectDt)
        {
            try
            {
                return ObjQcmgmtDa.GetQCDetailsPrintDA(selectDt);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
    }
}
