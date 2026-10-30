using System;
using System.Data;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    class StaffDetailsBO
    {
        StaffDetailsDA ObjStaffdetailsDA = new StaffDetailsDA();


        public DataSet CheckStaffIDBO(int Id, string Staff_Id, string TaskName)
        {
            try
            {
                return ObjStaffdetailsDA.CheckStaffIDDA(Id, Staff_Id, TaskName);
               
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public DataTable GetDEtailsBO(int Id, string Staff_Id, string TaskName)
        {
            try
            {
                return ObjStaffdetailsDA.GetStaffDetailsDA(Id, Staff_Id, TaskName);               
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public void InsertBA(string StaffId, string FName, string LName, string Add1, string Add2, string City, string State, string Country, string Postcode, string Phone, string Mobile, string Sex, DateTime DOB, string Uname, string Pwd, string EmailId)
        {
            try
            {
                ObjStaffdetailsDA.InsertDA(StaffId, FName, LName, Add1, Add2, City, State, Country, Postcode, Phone, Mobile, Sex, DOB, Uname, Pwd, EmailId);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void UpdateBA(int Id,string StaffId, string FName, string LName, string Add1, string Add2, string City, string State, string Country, string Postcode, string Phone, string Mobile, string Sex, DateTime DOB, string Uname, string Pwd, string EmailId)
        {
            try
            {
                ObjStaffdetailsDA.UpdateDA(Id,StaffId, FName, LName, Add1, Add2, City, State, Country, Postcode, Phone, Mobile, Sex, DOB, Uname, Pwd, EmailId);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void DeleteBA(int id)
        {
            try
            {
                ObjStaffdetailsDA.DeleteDA(id);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public string GetLoginDetailsBO(string UName, string Pwd, string Task)
        {
            string staff_id = "";
            try
            {
                staff_id = ObjStaffdetailsDA.GetLoginDetailsDA(UName,Pwd, Task);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return staff_id;
        }
    }
}
