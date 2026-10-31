using System;
using Microsoft.Reporting.WinForms;

class Program
{
    static void Main()
    {
        try
        {
            LocalReport report = new LocalReport();
            report.ReportPath = @"E:\I_DRIVE\Dhinesh_SSB\Heart Line\Gamesa\Medical_Record\MedicalRecord\Presentation\Report\RptGenDet_HL_Logo_Zam.rdlc";
            
            ReportParameter[] paramZam = new ReportParameter[2];
            paramZam[0] = new ReportParameter("HideZamilItems", "true");
            paramZam[1] = new ReportParameter("HeaderHidden", "True");
            report.SetParameters(paramZam);
            Console.WriteLine("Parameters set successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
            if (ex.InnerException != null) Console.WriteLine("INNER: " + ex.InnerException.Message);
        }
    }
}
