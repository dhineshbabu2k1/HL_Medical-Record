
using System.Data;
using System.Data.SqlClient;
using MedicalRecord.Data_Access;
using System;
namespace MedicalRecord.Bussiness_Logic
{
    class CategoryBO
    {
        CategoryDA ObjCatDA = new CategoryDA();

        public DataSet getCatDetBO(DateTime year, string Emp_id, string refno, string TaskName, string compcode)
        {
            try
            {
                return ObjCatDA.GetCatDetailsDA(year, Emp_id, refno, TaskName, compcode);
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }
    }
}

