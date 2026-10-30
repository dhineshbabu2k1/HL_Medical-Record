using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    class accessrightsBO
    {
        accessrightsDA objaccessrightsDa =new accessrightsDA();

        public DataSet GetStaffNameBO(int Id)
        {
            try
            {
                return objaccessrightsDa.GetStaffName(Id);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public DataSet GetStaffAccessBO(int Id)
        {
            try
            {
                return objaccessrightsDa.GetStaffAccess(Id);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public void InsAccessRightsBO(int Id, string settings, string staffmngmt, string staffaccess, string orgmngmt, string empmngmt, string medmaster, string qcmngmt, string correction, string printmngmt, string workstatus, string reports)
        {
            try
            {

                objaccessrightsDa.InsAccessRights(Id,settings,staffmngmt, staffaccess, orgmngmt, empmngmt, medmaster, qcmngmt, correction, printmngmt, workstatus, reports);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
        public void EditAccessRightsBO(int Id, string settings, string staffmngmt, string staffaccess, string orgmngmt, string empmngmt, string medmaster, string qcmngmt, string correction, string printmngmt, string workstatus, string reports)
        {
            try
            {

                objaccessrightsDa.EditAccessRights( Id, settings, staffmngmt, staffaccess, orgmngmt, empmngmt, medmaster, qcmngmt, correction, printmngmt, workstatus, reports);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
    }
}
