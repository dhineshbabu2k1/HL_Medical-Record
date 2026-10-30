using System;
using System.Data;
using MedicalRecord.Data_Access;

namespace MedicalRecord.Bussiness_Logic
{
    class OrganizationDetailBO
    {
        OrganizationDetailDA ObjOrgetBO = new OrganizationDetailDA();

        public DataTable GetOrgDetailsBO()
        {
            try
            {
                return ObjOrgetBO.getOrganizationDetails();
               
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable GetOrgSubDetailsBO()
        {
            try
            {
                return ObjOrgetBO.getsubOrganizationDetails();                
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable getcombobindDetails(string task)
        {
            try
            {
                return ObjOrgetBO.getcombobindDetails(task);               
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
        public DataTable getcombobindDetails(string task,string compcode)
        {
            try
            {
                return ObjOrgetBO.getcombobindDetails(task, compcode);               
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
        
        public DataTable GetOrgDetailsByIdBO(int Id)
        {
            try
            {
                return ObjOrgetBO.getOrganizationDetailsbyid(Id);                
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable GetOrgsubDetailsByIdBO(int Id,int parentid)
        {
            try
            {
                return ObjOrgetBO.getsubOrganizationDetailsbyid(Id, parentid);               
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public bool AddDetails(int parentid, string OrgCode, string OrgName, string Address, string PlantName, string Mobileno)
        {
            try
            {
                ObjOrgetBO.SaveOrganizationDetails(parentid, OrgCode, OrgName, Address, PlantName, Mobileno);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool updateDetails(int id,int parentid, string OrgCode, string OrgName, string Address, string PlantName, string Mobileno)
        {
            try
            {
                ObjOrgetBO.UpadteOrganizationDetails(id,parentid, OrgCode, OrgName, Address, PlantName, Mobileno);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool DelOrgDetails(int id, int parentid)
        {
            try
            {
                ObjOrgetBO.DelOrgDetails(id, parentid);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }
}
