using System;
using System.Data;
using Microsoft.Reporting.WinForms;

class Program
{
    static void Main()
    {
        try
        {
            LocalReport report = new LocalReport();
            report.ReportPath = @"E:\I_DRIVE\Dhinesh_SSB\Heart Line\Gamesa\Medical_Record\MedicalRecord\Presentation\Report\RptGenDet_HL_Zam.rdlc";
            
            ReportParameter[] paramZam = new ReportParameter[2];
            paramZam[0] = new ReportParameter("HideZamilItems", "true");
            paramZam[1] = new ReportParameter("HeaderHidden", "True");
            report.SetParameters(paramZam);

            // Add dummy datasources
            DataTable dtCategory = new DataTable();
            dtCategory.Columns.Add("Emp_Id");
            dtCategory.Rows.Add("1");
            report.DataSources.Add(new ReportDataSource("DSCategory", dtCategory));

            DataTable dtReport = new DataTable();
            dtReport.Columns.Add("id");
            dtReport.Rows.Add("1");
            report.DataSources.Add(new ReportDataSource("DsReport", dtReport));

            DataTable dtSysRpt = new DataTable();
            dtSysRpt.Columns.Add("RESPIRATORY_SYSTEM");
            dtSysRpt.Rows.Add("test");
            report.DataSources.Add(new ReportDataSource("DSSysRpt", dtSysRpt));

            byte[] bytes = report.Render("PDF");
            Console.WriteLine("Rendered successfully.");
        }
        catch (LocalProcessingException ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
            Exception inner = ex.InnerException;
            while (inner != null) {
                Console.WriteLine("INNER: " + inner.Message);
                inner = inner.InnerException;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }
}
