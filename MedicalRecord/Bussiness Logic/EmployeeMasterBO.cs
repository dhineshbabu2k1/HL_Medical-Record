using System;
using MedicalRecord.Data_Access;
using System.Data;
namespace MedicalRecord.Bussiness_Logic
{
   
    class EmployeeMasterBO
    {
        EmployeeMasterDA objEM = new EmployeeMasterDA();
        
        public void SaveEmployeeDetails(string CompanyName,string CompanyCode, string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age, string Agent,byte[] imge,DateTime year)
        {
            try
            {

                objEM.SaveEmployeeDetails(CompanyName,CompanyCode, RefNo, Dept, Name, Gender, Plant, Empid, Grade, Age, Agent, imge,year);
            }
            catch(Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            
        }
        public void UpdateEmployeeDetails(string CompanyName, string id, string CompanyCode, string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age, string Agent, byte[] imge, int month, int year)
        {
            try
            {

                objEM.UpadteEmployeeDetails(CompanyName,id, CompanyCode, RefNo, Dept, Name, Gender, Plant, Empid, Grade, Age, Agent, imge,month,year);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
        public DataTable  getEmployeeDetails()
        {
            try
            {
                return objEM.getEmployeeDetails();
            }
            catch(Exception ex)
            {
                return new DataTable();
            }
        }
        public DataTable getEmployeeDetails(int month, int year)
        {
            try
            {
                return objEM.getEmployeeDetails(month, year);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
        public DataTable getEmployeeDetails(int month, int year, string companycode)
        {
            try
            {
                return objEM.getEmployeeDetails(month, year, companycode);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public void DelEmployeedetails(int id)
        {
            try
            {
                objEM.DelEmployeeDetails(id);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        public DataTable getEmployeeDetailswithplant(int month, int year, string companycode,string plant)
        {
            try
            {
                return objEM.getEmployeeDetailswithplant(month, year, companycode,plant);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
    }
}
