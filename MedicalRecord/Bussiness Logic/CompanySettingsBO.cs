using System.Data;
using System.Data.SqlClient;
using System;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    class CompanySettingsBO
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();

        CompanySettingsDA ObjCompsetDA = new CompanySettingsDA();

        public int ID;
        public string ShopId;
        public string Name;
        public string Address;
        public string City;
        public string Postcode;
        public string State;
        public string Country;
        public string Phone;
        public string Mobile;
        public string Fax;
        public string EmailId;
        public string Website;
        public string Location;
        public string User_Name;
        public string Password;
        public string GMailId;
        public string GMailPassword;


        public void UpdateCompanyDetails()
        {
            try
            {
                ObjCompsetDA.Update();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
        public DataTable getCompanyDetails()
        {
            try
            {
                return ObjCompsetDA.GetDetails();
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
    }
}
