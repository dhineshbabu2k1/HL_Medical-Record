using System;
using System.Reflection;
using Microsoft.Reporting.WinForms;

class Program
{
    static void Main()
    {
        try
        {
            LocalReport report = new LocalReport();
            
            // Assume the assembly is the exe we compiled for MedicalRecord
            Assembly asm = Assembly.LoadFrom(@"E:\I_DRIVE\Dhinesh_SSB\Heart Line\Gamesa\Medical_Record\MedicalRecord\bin\Debug\MedicalRecord.exe");
            
            // Set initial report
            report.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetail.rdlc";
            
            ReportParameter[] param = new ReportParameter[1];
            param[0] = new ReportParameter("HeaderHidden", "False");
            report.SetParameters(param);
            
            // Change report
            report.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGenDet_HL_Logo_Zam.rdlc";
            
            ReportParameter[] paramZam = new ReportParameter[2];
            paramZam[0] = new ReportParameter("HideZamilItems", "true");
            paramZam[1] = new ReportParameter("HeaderHidden", "False");
            report.SetParameters(paramZam);

            Console.WriteLine("Parameters set successfully.");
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
