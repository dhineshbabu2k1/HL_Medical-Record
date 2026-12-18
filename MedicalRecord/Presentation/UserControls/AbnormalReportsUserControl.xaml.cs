using System;
using System.Collections.Generic;

using System.Windows;

using System.Windows.Controls;

using System.Windows.Input;

using System.Data;

using System.ComponentModel;

using MedicalRecord.Bussiness_Logic;

using System.Windows.Controls.Primitives;

using Microsoft.Reporting.WinForms;

using OfficeOpenXml;

using OfficeOpenXml.Drawing;

using OfficeOpenXml.Drawing.Chart;

using System.IO;

using System.Drawing;

using System.Threading;

using OfficeOpenXml.Style;

using System.Data.SqlClient;



namespace MedicalRecord.Presentation.UserControls

{

    /// <summary>



    /// Interaction logic for AbnormalReportsUserControl.xaml



    /// </summary>



    public partial class AbnormalReportsUserControl : UserControl

    {

        CategoryBO ObjcatBo = new CategoryBO();

        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();

        AbnormalReportBO ObjAbnor = new AbnormalReportBO();

        clsPrint objprint = new clsPrint();

        EmployeeMasterBO Objemp = new EmployeeMasterBO();

        QCManageBO ObjQCBo = new QCManageBO();

        BackOfcBO ClsObjBackofc = new BackOfcBO();

        DataTable dt = new DataTable();

        DataTable DTHidden = new DataTable();

        DataTable perdt = new DataTable();

        DataSet ds = new DataSet();

        bool allxl = false;

        string refno = "", empid = "", savePath = "", filepath = "", companycode = "", Companyname = "", Task = "", filename = "", ChartTitle = "", bottomcontent1 = "", bottomcontent2 = "", Lowcontent = "", Normalcontent = "", Moderatecontent = "", Severecontent = "";

        private SqlConnection Conn = Utilities.GetConnection();



        public AbnormalReportsUserControl()

        {

            InitializeComponent();

            bindcombo();

            cmbCompanycode.Text = Properties.Settings.Default.CompCode;

            cmbCompNam.Text = Properties.Settings.Default.CompName;

            // Restore Abnormal Reports settings from ui_settings.txt (fallback to Properties.Settings.Default)
            var ui = Utilities.LoadUiSettings();
            string abnCompName = ui.ContainsKey("ABN_CompName") ? ui["ABN_CompName"] : Properties.Settings.Default.ABN_CompName;
            string abnCompCode = ui.ContainsKey("ABN_CompCode") ? ui["ABN_CompCode"] : Properties.Settings.Default.ABN_CompCode;
            string abnCompNam  = ui.ContainsKey("ABN_CompNam")  ? ui["ABN_CompNam"]  : Properties.Settings.Default.ABN_CompNam;
            string abnDrive    = ui.ContainsKey("ABN_Drive")    ? ui["ABN_Drive"]    : Properties.Settings.Default.ABN_Drive;
            string abnFrom     = ui.ContainsKey("ABN_From")     ? ui["ABN_From"]     : Properties.Settings.Default.ABN_From;
            string abnTo       = ui.ContainsKey("ABN_To")       ? ui["ABN_To"]       : Properties.Settings.Default.ABN_To;
            string abnPdfType  = ui.ContainsKey("ABN_PdfType")  ? ui["ABN_PdfType"]  : Properties.Settings.Default.ABN_PdfType;
            string abnLayout   = ui.ContainsKey("ABN_FolderLayout") ? ui["ABN_FolderLayout"] : Properties.Settings.Default.ABN_FolderLayout;

            if (!string.IsNullOrEmpty(abnCompName))
                cmbcompname.Text = abnCompName;
            else
                cmbcompname.Text = "SGRE";

            if (!string.IsNullOrEmpty(abnCompCode))
                cmbCompanycode.Text = abnCompCode;
            if (!string.IsNullOrEmpty(abnCompNam))
                cmbCompNam.Text = abnCompNam;

            cmbDrive.Text = !string.IsNullOrEmpty(abnDrive) ? abnDrive : "D:";

            bindcomboplant();

            if (cmbPdfType != null)
            {
                int pdfIdx = 0;
                int.TryParse(abnPdfType, out pdfIdx);
                cmbPdfType.SelectedIndex = pdfIdx;
            }
            if (cmbFolderLayout != null)
            {
                int flIdx = 0;
                int.TryParse(abnLayout, out flIdx);
                cmbFolderLayout.SelectedIndex = flIdx;
            }

            // Restore txt range
            if (!string.IsNullOrEmpty(abnFrom))
                txtFrom.Text = abnFrom;
            if (!string.IsNullOrEmpty(abnTo))
                txtTo.Text = abnTo;

            // Restore checkboxes
            ChkHeader.IsChecked = (ui.ContainsKey("ABN_ChkHeader") ? ui["ABN_ChkHeader"] : Properties.Settings.Default.ABN_ChkHeader) != "false";
            ChkGen1.IsChecked   = (ui.ContainsKey("ABN_ChkGen1")   ? ui["ABN_ChkGen1"]   : Properties.Settings.Default.ABN_ChkGen1) == "true";
            ChkGen2.IsChecked   = (ui.ContainsKey("ABN_ChkGen2")   ? ui["ABN_ChkGen2"]   : Properties.Settings.Default.ABN_ChkGen2) == "true";
            ChkL1.IsChecked     = (ui.ContainsKey("ABN_ChkL1")     ? ui["ABN_ChkL1"]     : Properties.Settings.Default.ABN_ChkL1) == "true";
            ChkL2.IsChecked     = (ui.ContainsKey("ABN_ChkL2")     ? ui["ABN_ChkL2"]     : Properties.Settings.Default.ABN_ChkL2) == "true";
            ChkL3.IsChecked     = (ui.ContainsKey("ABN_ChkL3")     ? ui["ABN_ChkL3"]     : Properties.Settings.Default.ABN_ChkL3) == "true";
            ChkL4.IsChecked     = (ui.ContainsKey("ABN_ChkL4")     ? ui["ABN_ChkL4"]     : Properties.Settings.Default.ABN_ChkL4) == "true";
            ChkL5.IsChecked     = (ui.ContainsKey("ABN_ChkL5")     ? ui["ABN_ChkL5"]     : Properties.Settings.Default.ABN_ChkL5) == "true";
            ChkL6.IsChecked     = (ui.ContainsKey("ABN_ChkL6")     ? ui["ABN_ChkL6"]     : Properties.Settings.Default.ABN_ChkL6) == "true";
            ChkUri.IsChecked    = (ui.ContainsKey("ABN_ChkUri")    ? ui["ABN_ChkUri"]    : Properties.Settings.Default.ABN_ChkUri) == "true";
            ChkAud.IsChecked    = (ui.ContainsKey("ABN_ChkAud")    ? ui["ABN_ChkAud"]    : Properties.Settings.Default.ABN_ChkAud) == "true";
            ChkPFT.IsChecked    = (ui.ContainsKey("ABN_ChkPFT")    ? ui["ABN_ChkPFT"]    : Properties.Settings.Default.ABN_ChkPFT) == "true";
            ChkXRay.IsChecked   = (ui.ContainsKey("ABN_ChkXRay")   ? ui["ABN_ChkXRay"]   : Properties.Settings.Default.ABN_ChkXRay) == "true";
            ChkFit.IsChecked    = (ui.ContainsKey("ABN_ChkFit")    ? ui["ABN_ChkFit"]    : Properties.Settings.Default.ABN_ChkFit) == "true";



            if (Conn.State == ConnectionState.Closed)

            {

                Conn.Open();

            }



            if (Properties.Settings.Default.SId.ToString() == "1")

            {

                grid1.Visibility = Visibility;

            }

        }



        private void Hidden()

        {

            try

            {

                ClsObjBackofc = new BackOfcBO();

                DTHidden = new DataTable();

                DTHidden = ClsObjBackofc.getDetBO(companycode);

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        /*Bind Combo box*/



        private void bindcombo()

        {

            try

            {

                DataTable dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("GetMainDetailcombo");



                if (dt.Rows.Count > 0)

                {

                    DataRow dr = dt.NewRow();

                    //dr[0] = 0;

                    //dr[1] = "--- Select ---";

                    //dt.Rows.InsertAt(dr, 0);

                    cmbcompname.ItemsSource = ((IListSource)dt).GetList();

                    cmbcompname.DisplayMemberPath = "OrgName";

                    cmbcompname.SelectedValuePath = "id";

                    // cmborgname.SelectedIndex = 0;

                }



                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("GetMainDetailcombobind");



                if (dt.Rows.Count > 0)

                {

                    DataRow dr = dt.NewRow();

                    //dr[0] = 0;

                    //dr[1] = "--- Select ---";

                    //dt.Rows.InsertAt(dr, 0);

                    cmbCompNam.ItemsSource = ((IListSource)dt).GetList();

                    cmbCompNam.DisplayMemberPath = "OrgName";

                    cmbCompNam.SelectedValuePath = "id";

                    // cmborgname.SelectedIndex = 0;

                }



                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getcombobinddet");



                if (dt.Rows.Count > 0)

                {

                    DataRow dr = dt.NewRow();

                    //dr[0] = 0;

                    //dr[1] = "--- Select ---";

                    //dt.Rows.InsertAt(dr, 0);

                    cmbCompanycode.ItemsSource = ((IListSource)dt).GetList();

                    cmbCompanycode.DisplayMemberPath = "OrgCode";

                    cmbCompanycode.SelectedValuePath = "id";

                    // cmborgname.SelectedIndex = 0;

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbHeaderOption_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void cmbPdfType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lblFolderLayout != null && cmbFolderLayout != null && cmbPdfType != null)
            {
                bool isMerged = (cmbPdfType.SelectedIndex == 0);
                lblFolderLayout.Visibility = isMerged ? Visibility.Visible : Visibility.Collapsed;
                cmbFolderLayout.Visibility = isMerged ? Visibility.Visible : Visibility.Collapsed;
            }
            SaveABNSettings();
        }

                public static void SetReportResource(LocalReport report, string resourceName)
        {
            try
            {
                var asm = typeof(AbnormalReportsUserControl).Assembly;
                System.Reflection.MethodInfo mi = typeof(LocalReport).GetMethod("SetEmbeddedResourceAsReportDefinition", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (mi != null)
                {
                    mi.Invoke(report, new object[] { resourceName, asm });
                    return;
                }
            }
            catch { }

            try
            {
                var asm = typeof(AbnormalReportsUserControl).Assembly;
                using (System.IO.Stream s = asm.GetManifestResourceStream(resourceName))
                {
                    if (s != null)
                    {
                        report.LoadReportDefinition(s);
                        return;
                    }
                }
            }
            catch { }

            report.ReportEmbeddedResource = resourceName;
        }

private void ExportEmployeeReports(DataRow drr, string basePlantPath)
        {
            try
            {
                string refNum = drr["Ref_No"] != null ? drr["Ref_No"].ToString().Trim() : "";
                empid = drr["emp_ID"] != null ? drr["emp_ID"].ToString().Trim() : "";
                refno = ""; // Legacy SP relies on empty refno to query by empid
                if (drr.Table.Columns.Contains("CompanyCode") && drr["CompanyCode"] != null && !string.IsNullOrWhiteSpace(drr["CompanyCode"].ToString()))
                {
                    companycode = drr["CompanyCode"].ToString().Trim();
                }
                else if (!string.IsNullOrWhiteSpace(cmbCompanycode.Text))
                {
                    companycode = cmbCompanycode.Text.Trim();
                }
                string rawLastName = drr["LastName"] != null ? drr["LastName"].ToString() : "";
                string safeLastName = string.Join("_", rawLastName.Split(System.IO.Path.GetInvalidFileNameChars()));
                string empBaseName = refNum + "_" + safeLastName.Trim() + "_" + empid.Trim();

                bool anySelected = (ChkGen1.IsChecked == true || ChkGen2.IsChecked == true ||
                                    ChkL1.IsChecked == true || ChkL2.IsChecked == true ||
                                    ChkL3.IsChecked == true || ChkL4.IsChecked == true ||
                                    ChkL5.IsChecked == true || ChkL6.IsChecked == true ||
                                    ChkUri.IsChecked == true || ChkAud.IsChecked == true ||
                                    ChkPFT.IsChecked == true || ChkXRay.IsChecked == true ||
                                    ChkFit.IsChecked == true);

                bool isMerged = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                bool isSingleFolder = (cmbFolderLayout != null && cmbFolderLayout.SelectedIndex == 0);

                bool isCBRE_Exp = (cmbcompname.Text != null && cmbcompname.Text.ToUpper().Contains("CBRE"))
                    || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                    || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"))
                    || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                bool isSenvion_Exp = (cmbcompname.Text != null && cmbcompname.Text.ToUpper().Contains("SENVION"))
                    || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                    || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                    || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                string empSubfolder = System.IO.Path.Combine(basePlantPath, empBaseName);

                if (isMerged)
                {
                    string tempDir = System.IO.Path.Combine(basePlantPath, "_temp_" + empBaseName);
                    if (Directory.Exists(tempDir))
                    {
                        try { Directory.Delete(tempDir, true); } catch { }
                    }
                    Directory.CreateDirectory(tempDir);
                    filepath = tempDir;

                    if (anySelected)
                    {
                        if (ChkGen1.IsChecked == true) PrintReport(GeneralDetbind);
                        if (ChkGen2.IsChecked == true && ((!isCBRE_Exp && !isSenvion_Exp) || ChkGen1.IsChecked != true)) PrintReport(SystemicDetbind);
                        if (ChkL1.IsChecked == true) PrintReport(Lab1Detbind);
                        if (ChkL2.IsChecked == true) PrintReport(Lab2Detbind);
                        if (ChkL3.IsChecked == true) PrintReport(Lab3Detbind);
                        if (ChkL4.IsChecked == true) PrintReport(Lab4Detbind);
                        if (ChkL5.IsChecked == true) PrintReport(Lab5Detbind);
                        if (ChkL6.IsChecked == true) PrintReport(Lab6Detbind);
                        if (ChkUri.IsChecked == true) PrintReport(UrineStoolbind);
                        if (ChkAud.IsChecked == true) PrintReport(AudiogramDetbind);
                        if (ChkPFT.IsChecked == true) PrintReport(PFTDetbind);
                        if (ChkXRay.IsChecked == true) PrintReport(XRayRepbind);
                        if (ChkFit.IsChecked == true) PrintReport(Fitnessbind);
                    }
                    else
                    {
                        PrintReport(GeneralDetbind);
                        Thread.Sleep(500);
                        PrintReport(Lab1Detbind);
                        Thread.Sleep(500);
                        PrintReport(Lab2Detbind);
                        Thread.Sleep(500);
                        if (!isCBRE_Exp && !isSenvion_Exp)
                        {
                            PrintReport(SystemicDetbind);
                            Thread.Sleep(500);
                        }
                        PrintReport(AudiogramDetbind);
                        Thread.Sleep(500);
                        PrintReport(PFTDetbind);
                        Thread.Sleep(500);
                    }

                    List<string> filesToMerge = new List<string>();
                    string[] priorityNames = new string[] {
                        "General_1.pdf", empid + ".pdf",
                        "General_2.pdf", "REPORT_SHEET_1.pdf", "Systemic.pdf",
                        "Lab_1.pdf", "Lab_2.pdf", "REPORT_SHEET_2.pdf",
                        "Lab_3.pdf", "Lab_4.pdf", "Lab_5.pdf", "Lab_6.pdf",
                        "UrineStool.pdf",
                        "AUDIO.pdf",
                        "PFT.pdf",
                        "X-Ray-Report.pdf",
                        "Fitness.pdf"
                    };

                    foreach (string name in priorityNames)
                    {
                        string p = System.IO.Path.Combine(tempDir, name);
                        if (File.Exists(p) && !filesToMerge.Contains(p))
                        {
                            filesToMerge.Add(p);
                        }
                    }

                    if (Directory.Exists(tempDir))
                    {
                        foreach (string otherPdf in Directory.GetFiles(tempDir, "*.pdf"))
                        {
                            if (!filesToMerge.Contains(otherPdf))
                            {
                                filesToMerge.Add(otherPdf);
                            }
                        }
                    }

                    string finalPdfPath;
                    if (isSingleFolder)
                    {
                        if (!Directory.Exists(basePlantPath))
                            Directory.CreateDirectory(basePlantPath);
                        finalPdfPath = System.IO.Path.Combine(basePlantPath, empBaseName + ".pdf");
                    }
                    else
                    {
                        if (!Directory.Exists(empSubfolder))
                            Directory.CreateDirectory(empSubfolder);
                        finalPdfPath = System.IO.Path.Combine(empSubfolder, empBaseName + ".pdf");
                    }

                    if (filesToMerge.Count > 0)
                    {
                        MedicalRecord.Bussiness_Logic.PdfMergeUtil.MergeFiles(filesToMerge, finalPdfPath);
                    }

                    try
                    {
                        if (Directory.Exists(tempDir))
                            Directory.Delete(tempDir, true);
                    }
                    catch { }
                }
                else
                {
                    if (!Directory.Exists(empSubfolder))
                    {
                        Directory.CreateDirectory(empSubfolder);
                    }
                    filepath = empSubfolder;

                    if (anySelected)
                    {
                        if (ChkGen1.IsChecked == true) PrintReport(GeneralDetbind);
                        if (ChkGen2.IsChecked == true) PrintReport(SystemicDetbind);
                        if (ChkL1.IsChecked == true) PrintReport(Lab1Detbind);
                        if (ChkL2.IsChecked == true) PrintReport(Lab2Detbind);
                        if (ChkL3.IsChecked == true) PrintReport(Lab3Detbind);
                        if (ChkL4.IsChecked == true) PrintReport(Lab4Detbind);
                        if (ChkL5.IsChecked == true) PrintReport(Lab5Detbind);
                        if (ChkL6.IsChecked == true) PrintReport(Lab6Detbind);
                        if (ChkUri.IsChecked == true) PrintReport(UrineStoolbind);
                        if (ChkAud.IsChecked == true) PrintReport(AudiogramDetbind);
                        if (ChkPFT.IsChecked == true) PrintReport(PFTDetbind);
                        if (ChkXRay.IsChecked == true) PrintReport(XRayRepbind);
                        if (ChkFit.IsChecked == true) PrintReport(Fitnessbind);
                    }
                    else
                    {
                        PrintReport(GeneralDetbind);
                        Thread.Sleep(500);
                        PrintReport(Lab1Detbind);
                        Thread.Sleep(500);
                        PrintReport(Lab2Detbind);
                        Thread.Sleep(500);
                        PrintReport(SystemicDetbind);
                        Thread.Sleep(500);
                        PrintReport(AudiogramDetbind);
                        Thread.Sleep(500);
                        PrintReport(PFTDetbind);
                        Thread.Sleep(500);
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog("ExportEmployeeReports error: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }

        private void btnExportpdreport_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                SaveABNSettings();

                tbkstatus.Visibility = Visibility.Visible;

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                        foreach (DataRow plantdr in Plantdt.Rows)

                        {

                            perdt = new DataTable();

                            perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                            if (perdt.Rows.Count > 0)

                            {

                                Cursor cur = Cursors.Wait;

                                this.Cursor = cur;

                                btnExportpdreport.IsEnabled = false;

                                Hidden();



                                foreach (DataRow drr in perdt.Rows)

                                {

                                    string basePlantPath = cmbDrive.Text + "\\" + cmbcompname.Text + " " + _Calendar.DisplayDate.Month + " " + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + plantdr["plant"].ToString();
                                    ExportEmployeeReports(drr, basePlantPath);

                                }

                            }

                        }



                        Cursor cur1 = Cursors.Arrow;

                        this.Cursor = cur1;

                    }



                    btnExportpdreport.IsEnabled = true;

                    tbkstatus.Visibility = Visibility.Collapsed;

                    bool isMergedMsg = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                    Utilities.Message(isMergedMsg ? "Merged PDF Exported Successfully" : "PDF Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void _Calendar_DisplayModeChanged(object sender, CalendarModeChangedEventArgs e)

        {

            try

            {

                if (_Calendar.DisplayMode == CalendarMode.Month)

                {

                    _Calendar.DisplayMode = CalendarMode.Year;

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void _Calendar_DisplayDateChanged(object sender, CalendarDateChangedEventArgs e)

        {

            try

            {

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void _Calendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)

        {

            try

            {

                if (Mouse.Captured is CalendarItem)

                {

                    Mouse.Capture(null);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void GeneralDetbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetCatdet", companycode);



                if (ds != null && ds.Tables.Count > 1 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSCategory", ds.Tables[0]));

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DsReport", ds.Tables[1]));

                    bool headerCheck = (ChkHeader.IsChecked == true);

                    string companyText = cmbcompname.Text;



                    if (companyText == "-" || companyText.StartsWith("SEL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = headerCheck



                            ? "MedicalRecord.Presentation.Report.RptGeneralDetailwithlogoHCL.rdlc"



                            : "MedicalRecord.Presentation.Report.RptGeneralDetailwithlogoHCL.rdlc";



                        Utilities.SetHeaderHiddenIfSupported(reportViewer, headerCheck);

                    }

                    else if (companyText.StartsWith("AAV"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGenDetLogoAAVIN.rdlc";

                        Utilities.SetHeaderHiddenIfSupported(reportViewer, headerCheck);

                    }

                    else if (companyText.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION")))
                    {
                        bool isMergedPdf = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                        if (isMergedPdf)
                        {
                            DataSet dsSys = new DataSet();
                            dsSys = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", companycode);
                            if (dsSys != null && dsSys.Tables.Count > 0 && dsSys.Tables[0].Rows.Count > 0)
                            {
                                reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", dsSys.Tables[0]));
                            }
                            else
                            {
                                reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds.Tables[0]));
                            }
                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_Senvion_F.rdlc");
                        }
                        else
                        {
                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_Senvion.rdlc");
                        }

                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }
                    }
                    else if (companyText.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE")))

                    {

                        bool isMergedPdf = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                        if (isMergedPdf)
                        {
                            DataSet dsSys = new DataSet();
                            dsSys = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", companycode);
                            if (dsSys != null && dsSys.Tables.Count > 0 && dsSys.Tables[0].Rows.Count > 0)
                            {
                                reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", dsSys.Tables[0]));
                            }
                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_CBRE_F.rdlc");
                        }
                        else
                        {
                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_SH_Logo_F.rdlc");
                        }

                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }

                    }

                    else if (companyText.ToUpper().Contains("INGETEAM") || companyText.ToUpper().Contains("INTEGRITI")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") )))

                    {

                        SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_SH_Logo_F.rdlc");

                        ReportParameter[] param = new ReportParameter[1];

                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());



                        try { reportViewer.LocalReport.SetParameters(param); } catch { }

                    }

                    else if (companyText.StartsWith("POW") || cmbCompanycode.Text.StartsWith("Sodexo - Narayana"))

                    {

                        SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_SH_Logo_F.rdlc");

                    }

                    else if (companyText.Contains("HCL") || companyText.Contains("SODEXO"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = headerCheck



                            ? "MedicalRecord.Presentation.Report.RptGenDet_SH_Logo_F.rdlc"



                            : "MedicalRecord.Presentation.Report.RptGeneralDet_HCL_Sodexo.rdlc";



                        if (!headerCheck)

                        {

                            ReportParameter[] param = new ReportParameter[1];

                            param[0] = new ReportParameter("HeaderHidden", "False");



                            try { reportViewer.LocalReport.SetParameters(param); } catch { }

                        }

                    }

                    else if (companyText.ToUpper().Contains("ZAMIL"))

                    {

                        DataSet ds1 = new DataSet();

                        ds1 = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", companycode);

                        reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds1.Tables[0]));



                        reportViewer.LocalReport.ReportEmbeddedResource = headerCheck



                            ? "MedicalRecord.Presentation.Report.RptGenDet_HL_Logo_Zam.rdlc"



                            : "MedicalRecord.Presentation.Report.RptGenDet_HL_Logo_Zam.rdlc";

                        ReportParameter[] paramZam = new ReportParameter[1];

                        paramZam[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());



                        try { reportViewer.LocalReport.SetParameters(paramZam); } catch { }

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetailwithlogo.rdlc";

                        Utilities.SetHeaderHiddenIfSupported(reportViewer, headerCheck);

                    }



                    reportViewer.RefreshReport();

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);

                    savePath = filepath + "\\General_1.pdf";



                    if (cmbcompname.Text.StartsWith("AAV"))

                    {

                        // Using Path.Combine is a safer way to handle backslashes in file paths



                        savePath = System.IO.Path.Combine(filepath, empid + ".pdf");

                    }



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ChemAllerbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, "", "GetLabrpt2", companycode);

                //ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt1", companycode);

                //ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptChemicalAllergywithlogo.rdlc";

                    ReportParameter[] chemParam = new ReportParameter[1];

                    chemParam[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(chemParam); } catch { }

                    reportViewer.RefreshReport();

                    savePath = filepath + "\\"+refno +".pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

            }



        private void Lab1Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt1", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt1", ds.Tables[0]));

                    savePath = filepath + "\\Lab_1.pdf";

                    string company = cmbcompname.Text;
                    string ChildCompany = cmbCompNam.Text;
                    bool isTirumalaL1 = !string.IsNullOrEmpty(ChildCompany) && ChildCompany.StartsWith("TIRUMALA");

                    // || Companyname.ToUpper().StartsWith("POWERMECH")



                    bool headerCheck = (ChkHeader.IsChecked == true);
                    bool isCBRE_L1 = company.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"));
                    bool isSenvion_L1 = company.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                    if (isSenvion_L1)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_Senvion.rdlc";
                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }
                    }
                    else if (isCBRE_L1)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_CBRE.rdlc";
                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }
                    }
                    else if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") )))

                    {

                        int age = 0;

                        int parsedAge = 0;



                        if (ds.Tables[0].Columns.Contains("Age") && int.TryParse(ds.Tables[0].Rows[0]["Age"].ToString(), out parsedAge))

                        {

                            age = parsedAge;

                        }



                        reportViewer.LocalReport.ReportEmbeddedResource = (age <= 30)



                            ? "MedicalRecord.Presentation.Report.RptLabReport1_Ingeteam_Above30.rdlc"



                            : "MedicalRecord.Presentation.Report.RptLabReport1_Ingeteam_Above30.rdlc";

                        ReportParameter[] param = new ReportParameter[1];

                        param[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());



                        try { reportViewer.LocalReport.SetParameters(param); } catch { }

                    }

                    else if (company.StartsWith("-"))

                    {

                        savePath = System.IO.Path.Combine(filepath, "REPORT_SHEET_2.pdf");

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_2.rdlc";

                    }

                    else if (isTirumalaL1)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_Tirumala.rdlc";
                        DataSet dsLab2 = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", companycode);
                        if (dsLab2 == null || dsLab2.Tables.Count == 0 || !dsLab2.Tables[0].Columns.Contains("HBSAg"))
                        {
                            throw new System.InvalidOperationException("The Tirumala Lab 2 result does not contain the HBSAg field required by Lab 1.");
                        }
                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DSLabRpt2", dsLab2.Tables[0]));

                    }

                    else if (company.StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_SH_Logo_2.rdlc";

                    }

                    else if (company.StartsWith("Val"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else if (company.ToUpper().StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_SH_Logo_2.rdlc";

                    }



                    //else if (company.StartsWith("POW"))



                    //{

                    //    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1logo_POW_STD_Nar.rdlc";

                    //}

                    else if (company.Contains("HCL") || company.Contains("SODEXO"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_SH_Logo_1.rdlc";

                    }

                    else if (company.StartsWith("ZUK") || company.StartsWith("UNI"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_2.rdlc";

                    }

                    else if (company.StartsWith("SYM"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_Symbiosis.rdlc";

                    }

                    else if (company.StartsWith("SEN"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_Senvion.rdlc";

                    }

                    else if (company.ToUpper().StartsWith("ENVISION")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().StartsWith("ENVISION"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().StartsWith("ENVISION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().StartsWith("ENVISION")))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_Envision.rdlc";

                    }

                    else if (company.StartsWith("GRE") || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_GreenKo.rdlc";

                    }//Sodexo - Narayana

                    else if (cmbCompanycode.Text.StartsWith("Sodexo - Narayana"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1logo_HCL_Sod_Nar.rdlc";

                    }

                    else if (company.StartsWith("SODEXO"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_Sodexo.rdlc";

                    }

                    else if (company.StartsWith("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_Logo_4.rdlc";

                    }

                    else

                    {

                        // Default report if no prefix matches



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo.rdlc";

                    }



                    headerCheck = (ChkHeader.IsChecked == true);



                    if (!headerCheck && !isCBRE_L1 && !isSenvion_L1 && !isTirumalaL1)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1.rdlc";

                    }



                    Utilities.SetHeaderHiddenIfSupported(reportViewer, headerCheck);

                    reportViewer.RefreshReport();

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Lab2Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    string company = cmbcompname.Text;
                    string ChildCompany = cmbCompNam.Text;
                    bool isTirumalaL2 = !string.IsNullOrEmpty(ChildCompany) && ChildCompany.StartsWith("TIRUMALA");



                    if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") )))

                    {

                        int age = 0;

                        int parsedAge = 0;



                        if (ds.Tables[0].Columns.Contains("Age") && int.TryParse(ds.Tables[0].Rows[0]["Age"].ToString(), out parsedAge))

                        {

                            age = parsedAge;

                        }



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Ingeteam_Above30.rdlc";

                    }

                    else if (company.StartsWith("Val"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogoV.rdlc";

                    }

                    else if (company.StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_PWDLogo_2.rdlc";

                    }

                    else if (isTirumalaL2)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Tirumala.rdlc";

                    }

                    else if (company.StartsWith("GRE"))

                    {

                        // Note: I kept the double ".rdlC" from your original code,



                        // but you may want to check if that was a typo.



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_GreenKo.rdlc";

                    }

                    else if (company.ToUpper().StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_PWDLogo_2.rdlc";

                    }

                    else if (company.StartsWith("POW"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_PWDLogo_2.rdlc";

                    }

                    else if (company.ToUpper().Contains("INGETEAM")
                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))
                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))
                        || company.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"))
                        || company.ToUpper().StartsWith("ABCD")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().StartsWith("ABCD"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().StartsWith("ABCD"))
                        || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_Logo_2.rdlc";

                    }

                    else if (company.StartsWith("ZIG") || company.ToUpper().Contains("ZIGMA"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Logo_Zigma.rdlc";

                    }

                    else if (company.StartsWith("UNI"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogo_2.rdlc";

                    }

                    else if (company.StartsWith("SEN") || company.StartsWith("BMW"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogo_Senvion.rdlc";

                    }

                    else

                    {

                        // Default report if no match is found



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogo.rdlc";

                    }



                    bool headerCheck = (ChkHeader.IsChecked == true);

                    bool isZigma = company.StartsWith("ZIG") || company.ToUpper().Contains("ZIGMA");
                    bool isCBRE_L2 = company.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"));
                    bool isABCD_L2 = company.ToUpper().StartsWith("ABCD")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().StartsWith("ABCD"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().StartsWith("ABCD"));
                    bool isSenvion_L2 = company.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                    if (isSenvion_L2)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogo_Senvion.rdlc";
                    }
                    else if (!isZigma && !isCBRE_L2 && !isABCD_L2 && !isTirumalaL2 && !headerCheck)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2.rdlc";

                    }



                    string bs = "false", lip = "false", lft = "false";
                    if (DTHidden == null || DTHidden.Rows.Count == 0)
                    {
                        try { DTHidden = ClsObjBackofc.getDetBO(companycode); } catch { }
                    }
                    if (DTHidden != null && DTHidden.Rows.Count > 0)
                    {
                        if (DTHidden.Columns.Contains("biocheblood") && DTHidden.Rows[0]["biocheblood"] != null)
                            bs = DTHidden.Rows[0]["biocheblood"].ToString();
                        if (DTHidden.Columns.Contains("biochechol") && DTHidden.Rows[0]["biochechol"] != null)
                            lip = DTHidden.Rows[0]["biochechol"].ToString();
                        if (DTHidden.Columns.Contains("LFT") && DTHidden.Rows[0]["LFT"] != null)
                            lft = DTHidden.Rows[0]["LFT"].ToString();
                    }

                    int empAge = 0;
                    int parsedEmpAge = 0;
                    if (ds.Tables[0].Columns.Contains("Age") && int.TryParse(ds.Tables[0].Rows[0]["Age"].ToString(), out parsedEmpAge))
                    {
                        empAge = parsedEmpAge;
                    }
                    bool ageUpto35 = (empAge > 0 && empAge <= 35);

                    try { reportViewer.LocalReport.SetParameters(new ReportParameter("BloodSugar", bs)); } catch { }
                    try { reportViewer.LocalReport.SetParameters(new ReportParameter("Lipid", lip)); } catch { }
                    try { reportViewer.LocalReport.SetParameters(new ReportParameter("LFT", lft)); } catch { }
                    try { reportViewer.LocalReport.SetParameters(new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower())); } catch { }
                    try { reportViewer.LocalReport.SetParameters(new ReportParameter("AgeUpto35", ageUpto35.ToString().ToLower())); } catch { }



                    reportViewer.RefreshReport();

                    savePath = System.IO.Path.Combine(filepath, "Lab_2.pdf");

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Lab3Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt3", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt3", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && company.Contains("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport3_SH_Logo_2.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport3withlogo.rdlc";

                        ReportParameter[] p = new ReportParameter[1];

                        p[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(p); } catch { }

                    }



                    reportViewer.RefreshReport();

                    savePath = System.IO.Path.Combine(filepath, "Lab_3.pdf");

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Lab4Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt4", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt4", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && company.Contains("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport4_SH_Logo_2.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport4withlogo.rdlc";

                        ReportParameter[] p = new ReportParameter[1];

                        p[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(p); } catch { }

                    }



                    reportViewer.RefreshReport();

                    savePath = System.IO.Path.Combine(filepath, "Lab_4.pdf");

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Lab5Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt5", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt5", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && company.Contains("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport5_SH_Logo_2.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport5withlogo.rdlc";

                        ReportParameter[] p = new ReportParameter[1];

                        p[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(p); } catch { }

                    }



                    reportViewer.RefreshReport();

                    savePath = System.IO.Path.Combine(filepath, "Lab_5.pdf");

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Lab6Detbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt6", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt6", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && company.Contains("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport6_SH_Logo_2.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport6withlogo.rdlc";

                        ReportParameter[] p = new ReportParameter[1];

                        p[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(p); } catch { }

                    }



                    reportViewer.RefreshReport();

                    savePath = System.IO.Path.Combine(filepath, "Lab_6.pdf");

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Fitnessbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    string companyText = cmbcompname.Text;

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    //if (cmbcompname.Text.StartsWith("ENV"))



                    //{

                    //    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptFitness_Logo_SowDiag.rdlc";// Path of the rdlc file



                    //}



                    //else



                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (cmbCompanycode.Text.StartsWith("Sodexo - Narayana"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptFitness_Logo_Stand-Health.rdlc";

                    }



                    //RptFitness_withlogo.rdlc

                    else if (companyText.ToUpper().StartsWith("ZIG"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptFitness_withlogo.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptFitness_Logo_Stand-Health.rdlc";

                    }



                    ReportParameter[] param = new ReportParameter[3];

                    string bs, lip, lft;

                    //bs = DTHidden.Rows[0]["biocheblood"].ToString();

                    //lip = DTHidden.Rows[0]["biochechol"].ToString();

                    //lft = DTHidden.Rows[0]["LFT"].ToString();

                    //param[0] = new ReportParameter("BloodSugar", bs);

                    //param[1] = new ReportParameter("Lipid", lip);

                    //param[2] = new ReportParameter("LFT", lft);

                    //reportViewer.LocalReport.SetParameters(param);

                    Utilities.SetHeaderHiddenIfSupported(reportViewer, ChkHeader.IsChecked == true);

                    reportViewer.RefreshReport();

                    savePath = filepath + "\\Fitness.pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void XRayRepbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    bool headerCheck = (ChkHeader.IsChecked == true);
                    string ChildCompany = cmbCompNam.Text;
                    bool isTirumalaXray = !string.IsNullOrEmpty(ChildCompany) && ChildCompany.StartsWith("TIRUMALA");



                    if (isTirumalaXray)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptXRay_SH_Logo_1.rdlc";

                    }

                    else if (cmbcompname.Text.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))

                        || cmbcompname.Text.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptXRay_SH_Logo_1.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptXRaywithlogo.rdlc";

                    }



                    ReportParameter[] pXray = new ReportParameter[1];

                    pXray[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(pXray); } catch { }



                    ReportParameter[] param = new ReportParameter[3];

                    string bs, lip, lft;

                    //bs = DTHidden.Rows[0]["biocheblood"].ToString();

                    //lip = DTHidden.Rows[0]["biochechol"].ToString();

                    //lft = DTHidden.Rows[0]["LFT"].ToString();

                    //param[0] = new ReportParameter("BloodSugar", bs);

                    //param[1] = new ReportParameter("Lipid", lip);

                    //param[2] = new ReportParameter("LFT", lft);

                    //reportViewer.LocalReport.SetParameters(param);

                    Utilities.SetHeaderHiddenIfSupported(reportViewer, ChkHeader.IsChecked == true);

                    reportViewer.RefreshReport();

                    savePath = filepath + "\\X-Ray-Report.pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void SystemicDetbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds.Tables[0]));

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSCategory", ds.Tables[0]));

                    savePath = filepath + "\\General_2.pdf";

                    string company = cmbcompname.Text;
                    string ChildCompany = cmbCompNam.Text;
                    bool headerCheck = (ChkHeader.IsChecked == true);
                    bool isCBRE_Sys = company.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                    bool isSenvion_Sys = company.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                    if (isSenvion_Sys)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_Senvion.rdlc";
                        ReportParameter[] pHeader = new ReportParameter[1];
                        pHeader[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(pHeader); } catch { }
                    }
                    else if (isCBRE_Sys)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_CBRE.rdlc";
                        ReportParameter[] pHeader = new ReportParameter[1];
                        pHeader[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(pHeader); } catch { }
                    }
                    else if (company.StartsWith("-") || company.StartsWith("WNS"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport_3.rdlc";

                        savePath = System.IO.Path.Combine(filepath, "REPORT_SHEET_1.pdf");

                    }

                    else if (ChildCompany.StartsWith("TIRUMALA"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport_Tirumala.rdlc";

                    }

                    else if (company.StartsWith("SOD"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_5.rdlc";

                    }

                    else if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") )))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_5.rdlc";

                    }

                    else if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))

                        || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";
ReportParameter[] pSeal = new ReportParameter[1];
pSeal[0] = new ReportParameter("HideSeal", "true");
try { reportViewer.LocalReport.SetParameters(pSeal); } catch { }

                    }

                    else if (company.StartsWith("Val"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";

                    }

                    else if (company.StartsWith("POW"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";

                    }

                    else if (company.StartsWith("ZUK"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport_Zuka.rdlc";

                        savePath = System.IO.Path.Combine(filepath, "REPORT_SHEET_1.pdf");

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";

                    }



                    Utilities.SetHeaderHiddenIfSupported(reportViewer, ChkHeader.IsChecked == true);

                    reportViewer.RefreshReport();

                    //savePath = filepath + "\\REPORT_SHEET_2.pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void AudiogramDetbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetAudioReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSAudiogram", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (company.StartsWith("POW")

                        || company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))

                        || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptAud_SH_Logo_1.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptAudiogramwithlogo.rdlc";

                    }



                    reportViewer.LocalReport.EnableExternalImages = true;

                    Random rd = new Random();

                    string imagename = rd.Next(1, 459).ToString();



                    if (Conn.State == ConnectionState.Closed)

                    {

                        Conn.Open();

                    }



                    SqlCommand cda = new SqlCommand("select distinct aud_img_num,audio from tbl_PersonalDetails where Emp_id='" + empid + "'  and CompanyCode='" + cmbCompanycode.Text + "' order by aud_img_num", Conn);

                    cda.ExecuteNonQuery();

                    SqlDataReader dra = cda.ExecuteReader();

                    //dr.Read();



                    while (dra.Read())

                    {

                        if (dra["Audio"].ToString() == "-") return;

                        string augimgnum = dra[0].ToString();



                        if (dra[0].ToString() == "")

                        {

                            SqlCommand cdb = new SqlCommand("update tbl_PersonalDetails set aud_img_num='" + imagename + "' where Emp_id='" + empid + "'  and CompanyCode='" + cmbCompanycode.Text + "'", Conn);

                            cdb.ExecuteNonQuery();

                        }

                        else

                        {

                            imagename = dra[0].ToString();

                        }

                    }



                    string imageFolderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                    string fullImagePath = System.IO.Path.Combine(imageFolderPath, imagename + ".jpg");

                    // RDLC needs the "file:///" prefix for external images



                    ReportParameter[] audParams = new ReportParameter[2];

                    audParams[0] = new ReportParameter("Imagepath", new Uri(fullImagePath).AbsoluteUri);

                    audParams[1] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(audParams); } catch { }

                    reportViewer.RefreshReport();

                    //}



                    savePath = filepath + "\\AUDIO.pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void PFTDetbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetPFTReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSPFT", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);

                    if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))

                        || company.StartsWith("POW") || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptPFT_SH_Logo_1.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptPFTwithlogo.rdlc";

                    }



                    reportViewer.LocalReport.EnableExternalImages = true;

                    //Random rd = new Random();

                    //int imagename = rd.Next(1, 500);

                    Random rd = new Random();

                    string imagename = rd.Next(1, 500).ToString();



                    if (Conn.State == ConnectionState.Closed)

                    {

                        Conn.Open();

                    }



                    SqlCommand cda = new SqlCommand("select distinct pft_img_num,pft from tbl_PersonalDetails where Emp_id='" + empid + "'  and CompanyCode='" + cmbCompanycode.Text + "' order by pft_img_num", Conn);

                    cda.ExecuteNonQuery();

                    SqlDataReader dra = cda.ExecuteReader();

                    //dr.Read();



                    while (dra.Read())

                    {

                        if (dra["pft"].ToString() == "-") return;

                        string augimgnum = dra[0].ToString();



                        if (dra[0].ToString() == "")

                        {

                            SqlCommand cdb = new SqlCommand("update tbl_PersonalDetails set pft_img_num='" + imagename + "' where Emp_id='" + empid + "'  and CompanyCode='" + cmbCompanycode.Text + "'", Conn);

                            cdb.ExecuteNonQuery();

                        }

                        else

                        {

                            imagename = dra[0].ToString();

                        }



                        //if (dt.Rows.Count > 0)



                        //{

                        //    imagename = ResDt.Rows[0][0].ToString();

                        //    //DataRow dr = dt.NewRow();

                        //    //cmbplant.ItemsSource = ((IListSource)dt).GetList();

                        //    //cmbplant.DisplayMemberPath = "plant";

                        //    //cmbplant.SelectedValuePath = "plant";

                        //}

                    }



                    //    string filepath2 = AppDomain.CurrentDomain.BaseDirectory + @"PFT\" + imagename + ".jpg";

                    //a: if (!System.IO.File.Exists(filepath2))



                    //    {

                    //        // ReportParameter parameter = new ReportParameter("Imagepath", "file:\\" + AppDomain.CurrentDomain.BaseDirectory + "Images\\kumaran3330001.jpg");

                    //        imagename = rd.Next(1, 500).ToString();

                    //        goto a;

                    //    }



                    //    else



                    //    {

                    // 1. Build the path safely



                    string pftFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PFT");

                    string fullPath = System.IO.Path.Combine(pftFolder, imagename + ".jpg");

                    // 2. Convert to a proper URI format (handles "file:///" correctly)



                    string formattedPath = new Uri(fullPath).AbsoluteUri;

                    // 3. Assign to parameter



                    ReportParameter[] pftParams = new ReportParameter[2];

                    pftParams[0] = new ReportParameter("Imagepath", formattedPath);

                    pftParams[1] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(pftParams); } catch { }



                    reportViewer.RefreshReport();

                    //}



                    savePath = filepath + "\\PFT.pdf";

                    Warning[] warnings;

                    string[] streamids;

                    string mimeType;

                    string encoding;

                    string filenameExtension;



                    byte[] bytes = reportViewer.LocalReport.Render(



                        "PDF", null, out mimeType, out encoding, out filenameExtension,



                        out streamids, out warnings);



                    using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                    {

                        fs.Write(bytes, 0, bytes.Length);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ExportExcel(DataTable Exportdt)

        {

            try

            {

                if (Exportdt.Rows.Count > 0)

                {

                    //pBar.Value = 0;

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application



                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    //// creating new Excelsheet in workbook



                    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    filepath = "";

                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\ABNORMALREPORT\\" + companycode;



                    if (!Directory.Exists(filepath))

                    {

                        System.IO.Directory.CreateDirectory(filepath);

                    }



                    // Making a new file 'Sample2.xlsx'



                    FileInfo newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    // If there is any file having same name as 'Sample2.xlsx', then delete it first



                    if (newFile.Exists)

                    {

                        newFile.Delete();

                        newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    }



                    using (ExcelPackage package = new ExcelPackage(newFile))

                    {

                        foreach (DataRow plantdr in Exportdt.Rows)

                        {

                            Cursor cur = Cursors.Wait;

                            this.Cursor = cur;

                            ObjAbnor = new AbnormalReportBO();

                            ds = new DataSet();

                            ds = ObjAbnor.getAbnormalData("'" + companycode + "'", "", "", "", _Calendar.DisplayDate.Year.ToString(), _Calendar.DisplayDate.Month.ToString(), "", "", "", "", "", "", "", "", "", "", "", Task, "'" + plantdr["plant"].ToString() + "'");

                            DataTable ResDt = new DataTable();

                            ResDt = ds.Tables[0];



                            if (ResDt.Rows.Count > 0)

                            {

                                int count = ResDt.Rows.Count;

                                string sheetname = plantdr["plant"].ToString();



                                if (sheetname == string.Empty)

                                {

                                    sheetname = "Empty";

                                }



                                // Openning first Worksheet of the template file i.e. 'Sample1.xlsx'



                                ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                                worksheet1.Cells["A2:J3"].Merge = true;



                                using (ExcelRange rng = worksheet1.Cells["A2:J3"])

                                {

                                    bool merge = rng.Merge;

                                    rng.Value = Companyname;

                                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                    rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                    rng.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);

                                    rng.Style.Font.Color.SetColor(Color.White);

                                    rng.Style.Font.Size = 20;

                                }



                                // storing header part in Excel



                                for (int i = 1; i < ResDt.Columns.Count + 1; i++)

                                {

                                    worksheet1.Cells[5, i].Value = ResDt.Columns[i - 1].ColumnName;

                                }



                                using (ExcelRange rngbold = worksheet1.Cells["A5:J5"])

                                {

                                    rngbold.Style.Font.Bold = true;

                                }



                                // storing Each row and column value to excel sheet



                                for (int i = 0; i < ResDt.Rows.Count; i++)

                                {

                                    for (int j = 0; j < ResDt.Columns.Count; j++)

                                    {

                                        worksheet1.Cells[i + 6, j + 1].Value = ResDt.Rows[i][j].ToString();

                                    }

                                }



                                worksheet1.InsertRow(count + 8, 4);

                                // Inserting values in the 5th row



                                worksheet1.Cells[count + 8, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[count + 9, 4].Value = bottomcontent1;

                                worksheet1.Cells[count + 10, 4].Value = bottomcontent2;

                                worksheet1.Cells[count + 8, 5].Value = ds.Tables[2].Rows[0]["employeecount"].ToString();

                                worksheet1.Cells[count + 9, 5].Value = ds.Tables[1].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[count + 10, 5].FormulaR1C1 = "=R[-2]C-R[-1]C";

                                worksheet1.Cells[count + 8, 6].Value = 100;

                                worksheet1.Cells[count + 9, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-1]C[-1])*100,2)";

                                worksheet1.Cells[count + 10, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-2]C[-1])*100,2)";

                                worksheet1.Cells[count + 12, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[count + 13, 4].Value = bottomcontent1;

                                worksheet1.Cells[count + 14, 4].Value = bottomcontent2;

                                worksheet1.Cells[count + 12, 5].Value = 100;

                                worksheet1.Cells[count + 13, 5].FormulaR1C1 = "=ROUND((R[-4]C/R[-5]C)*100,2)";

                                worksheet1.Cells[count + 14, 5].FormulaR1C1 = "=ROUND((R[-4]C/R[-6]C)*100,2)";

                                // Now we are going to create the Pie Chart



                                var chart = (worksheet1.Drawings.AddChart("PieChart", OfficeOpenXml.Drawing.Chart.eChartType.PieExploded3D) as ExcelPieChart);

                                // Setting title text of the Chart



                                chart.Title.Text = ChartTitle;

                                // Setting 5 pixel offset from 5th column of the first row



                                chart.SetPosition(count + 16, 10, 0, 0);

                                // Setting width & height of the chart area



                                chart.SetSize(1000, 500);

                                //In the Pie Chart value will come from 'Value' column



                                //and show in the form of percentage



                                //Now I'll show you how to take values from the 'Value' column



                                ExcelAddress valueAddress = new ExcelAddress(count + 13, 5, count + 14, 5);

                                string celrange = "D" + (count + 13).ToString() + ":D" + (count + 14).ToString();

                                // Setting Series and XSeries of the chart



                                // Product name will be the item of the Chart



                                var ser = (chart.Series.Add(valueAddress.Address, celrange) as ExcelPieChartSerie);

                                // Setting chart properties



                                chart.DataLabel.ShowCategory = true;

                                chart.DataLabel.ShowPercent = true;

                                // Formatting Looks of the Chart



                                chart.Legend.Border.LineStyle = eLineStyle.Solid;

                                chart.Legend.Border.Fill.Style = eFillStyle.SolidFill;

                                chart.Legend.Border.Fill.Color = Color.DarkBlue;

                                // Switch the page layout view back to the normal



                                worksheet1.View.PageLayoutView = false;

                                //Save our new workbook, we are done



                                // templateFile.Delete();

                            }

                        }



                        if (package.Workbook.Worksheets.Count.ToString() != "0")

                        {

                            package.Save();

                        }



                        package.Dispose();

                        app.Quit();

                    }



                    app.Quit();

                    //tbkstatus.Text = filename;

                    //if (pBar.Value < 100)



                    //{

                    //    pBar.Value = pBar.Value + 0.001;

                    //}

                }



                //pBar.Value = 100;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnPresentingcomp_Click(object sender, RoutedEventArgs e)

        {

            PresComp();

        }



        private void btnsmoking_Click(object sender, RoutedEventArgs e)

        {

            Smok();

        }



        private void btnalcohol_Click(object sender, RoutedEventArgs e)

        {

            Alch();

        }



        private void PresComp()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Presenting";

                        filename = "PRESENTING_COMPLAINT";

                        ChartTitle = "PRESENTING COMPLAINT CHART";

                        bottomcontent1 = "NO OF EMP MAJOR COMPLAINTS ";

                        bottomcontent2 = "NO OF EMP NO COMPLAINTS ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("Presenting Complaint Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Smok()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Sm";

                        filename = "SMOKING";

                        ChartTitle = "SMOKING CHART";

                        bottomcontent1 = "NO OF EMP MAJOR SMOKERS ";

                        bottomcontent2 = "NO OF EMP NON SMOKERS ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("Smoking Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Alch()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Al";

                        filename = "ALCOHOL";

                        ChartTitle = "ALCOHOL CHART";

                        bottomcontent1 = "NO OF EMP MAJOR ALCOHOL CONSUME";

                        bottomcontent2 = "NO OF EMP NON ALCOHOL CONSUME";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("Alcohol Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Diet()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Di";

                        filename = "DIET";

                        ChartTitle = "DIET CHART";

                        bottomcontent1 = "NO OF EMP VEG ";

                        bottomcontent2 = "NO OF EMP NON VEG ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("Diet Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Toba()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "To";

                        filename = "TOBACCO";

                        ChartTitle = "TOBACCO CHART";

                        bottomcontent1 = "NO OF EMP MAJOR TOBACCO CONSUME";

                        bottomcontent2 = "NO OF EMP NON TOBACCO CONSUME";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("Tobacco Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Audi()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Aud";

                        filename = "AUDIOGRAM";

                        ChartTitle = "AUDIOGRAM CHART";

                        bottomcontent1 = "NO OF EMP AUDIOGRAM ABNORMAL";

                        bottomcontent2 = "NO OF EMP AUDIOGRAM NORMAL";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("AUDIOGRAM Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Colo()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Color";

                        filename = "COLOR";

                        ChartTitle = "COLOR CHART";

                        bottomcontent1 = "NO OF EMP COLOR ABNORMAL";

                        bottomcontent2 = "NO OF EMP COLOR NORMAL";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("COLOR Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void PFT()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "pft";

                        filename = "PFT";

                        ChartTitle = "PFT CHART";

                        bottomcontent1 = "NO OF EMP PFT ABNORMAL";

                        bottomcontent2 = "NO OF EMP PFT NORMAL";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("PFT Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ECG()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "ECG";

                        filename = "ECG";

                        ChartTitle = "ECG CHART";

                        bottomcontent1 = "NO OF EMP ECG ABNORMAL";

                        bottomcontent2 = "NO OF EMP ECG NORMAL";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("ECG Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void RefErr()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Ref";

                        filename = "REFRACTION ERROR";

                        ChartTitle = "REFRACTION ERROR CHART";

                        bottomcontent1 = "NO OF EMP REFRACTION ERROR ABNORMAL";

                        bottomcontent2 = "NO OF EMP REFRACTION ERROR NORMAL";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("REFRACTION ERROR Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Hyper()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Brate";

                        filename = "HYPERTENSION";

                        ChartTitle = "HYPERTENSION CHART";

                        Lowcontent = "NO OF EMP LOW HYPERTENSION ";

                        Normalcontent = "NO OF EMP NORMAL HYPERTENSION ";

                        Moderatecontent = "NO OF EMP MODERATE HYPERTENSION ";

                        Severecontent = "NO OF EMP SEVERE HYPERTENSION ";

                        MultipleTableExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("HYPERTENSION Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Creat()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "CREATINE";

                        filename = "SERUM CREATINE";

                        ChartTitle = "SERUM CREATINE CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL SERUM CREATINE ";

                        bottomcontent2 = "NO OF EMP NORMAL SERUM CREATINE ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("SERUM CREATINE Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Bili()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "S br";

                        filename = "S.BILIRUBIN";

                        ChartTitle = "S.BILIRUBIN CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL S.BILIRUBIN ";

                        bottomcontent2 = "NO OF EMP NORMAL S.BILIRUBIN ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("S.BILIRUBIN Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void BloSug()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Dia";

                        filename = "DIABETES";

                        ChartTitle = "DIABETES CHART";

                        bottomcontent1 = "NO OF EMP DIABETES ";

                        bottomcontent2 = "NO OF EMP NORMAL ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("DIABETES Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void LDL()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "LDL";

                        filename = "LDL CHOLESTROL";

                        ChartTitle = "LDL CHOLESTROL CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL LDL CHOLESTROL ";

                        bottomcontent2 = "NO OF EMP NORMAL LDL CHOLESTROL ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("LDL CHOLESTROL Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void SGOT()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "SGOT";

                        filename = "SGOT";

                        ChartTitle = "SGOT CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL SGOT ";

                        bottomcontent2 = "NO OF EMP NORMAL SGOT ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("SGOT Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void TotChol()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Totch";

                        filename = "TOTAL CHOLESTROL";

                        ChartTitle = "TOTAL CHOLESTROL CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL TOTAL CHOLESTROL ";

                        bottomcontent2 = "NO OF EMP NORMAL TOTAL CHOLESTROL ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("TOTAL CHOLESTROL Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void TGL()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Tgl";

                        filename = "TRIGLYCERIDERS";

                        ChartTitle = "TRIGLYCERIDERS CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL TRIGLYCERIDERS ";

                        bottomcontent2 = "NO OF EMP NORMAL TRIGLYCERIDERS ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("TRIGLYCERIDERS Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void SGPT()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "SGPT";

                        filename = "SGPT";

                        ChartTitle = "SGPT CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL SGPT ";

                        bottomcontent2 = "NO OF EMP NORMAL SGPT ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("SGPT Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void SAP()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "SAP";

                        filename = "SAP";

                        ChartTitle = "SAP CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL SAP ";

                        bottomcontent2 = "NO OF EMP NORMAL SAP ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("SAP Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void HeamMale()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Hgmale";

                        filename = "HEAMOGRAM MALE";

                        ChartTitle = "HEAMOGRAM MALE CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL HEAMOGRAM MALE ";

                        bottomcontent2 = "NO OF EMP NORMAL HEAMOGRAM MALE ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("HEAMOGRAM MALE Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void HeamFemale()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Hgfemale";

                        filename = "HEAMOGRAM FEMALE";

                        ChartTitle = "HEAMOGRAM FEMALE CHART";

                        bottomcontent1 = "NO OF EMP ABNORMAL HEAMOGRAM FEMALE ";

                        bottomcontent2 = "NO OF EMP NORMAL HEAMOGRAM FEMALE ";

                        ExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("HEAMOGRAM FEMALE Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void BMI25to34()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Bm1";

                        filename = "BMI(AGE 25 - 34)";

                        ChartTitle = "BMI(AGE 25 - 34) CHART";

                        Lowcontent = "NO OF EMP IN UNDER WEIGHT ";

                        Normalcontent = "NO OF EMP IN NORMAL ";

                        Severecontent = "NO OF EMP IN OVER WEIGHT";

                        HGTableExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("BMI (25-35) Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void BMI35to44()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Bm2";

                        filename = "BMI (AGE 35 - 44)";

                        ChartTitle = "BMI (AGE 35 - 44) CHART";

                        Lowcontent = "NO OF EMP IN UNDER WEIGHT ";

                        Normalcontent = "NO OF EMP IN NORMAL ";

                        Severecontent = "NO OF EMP IN OVER WEIGHT";

                        HGTableExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("BMI (35-45) Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void BMI45andAbv()

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "Bm3";

                        filename = "BMI 45 and Above";

                        ChartTitle = "BMI 45 and Above CHART";

                        Lowcontent = "NO OF EMP IN UNDER WEIGHT ";

                        Normalcontent = "NO OF EMP IN NORMAL ";

                        Severecontent = "NO OF EMP IN OVER WEIGHT";

                        HGTableExportExcel(Plantdt);

                    }

                }



                if (allxl == false)

                {

                    Cursor cur1 = Cursors.Arrow;

                    this.Cursor = cur1;

                    Utilities.Message("BMI (45 ABOVE) Excel Exported Successfully");

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btndiet_Click(object sender, RoutedEventArgs e)

        {

            Diet();

        }



        private void btntobacco_Click(object sender, RoutedEventArgs e)

        {

            Toba();

        }



        private void btnaudio_Click(object sender, RoutedEventArgs e)

        {

            Audi();

        }



        private void btnpft_Click(object sender, RoutedEventArgs e)

        {

            PFT();

        }



        private void btnecg_Click(object sender, RoutedEventArgs e)

        {

            ECG();

        }



        private void btnreferror_Click(object sender, RoutedEventArgs e)

        {

            RefErr();

        }



        private void btnColor_Click(object sender, RoutedEventArgs e)

        {

            Colo();

        }



        private void MultipleTableExportExcel(DataTable Exportdt)

        {

            try

            {

                int overallcount = 8;



                if (Exportdt.Rows.Count > 0)

                {

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application



                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    //// creating new Excelsheet in workbook



                    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    filepath = "";

                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\ABNORMALREPORT\\" + companycode;



                    if (!Directory.Exists(filepath))

                    {

                        System.IO.Directory.CreateDirectory(filepath);

                    }



                    // Making a new file 'Sample2.xlsx'



                    FileInfo newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    // If there is any file having same name as 'Sample2.xlsx', then delete it first



                    if (newFile.Exists)

                    {

                        newFile.Delete();

                        newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    }



                    using (ExcelPackage package = new ExcelPackage(newFile))

                    {

                        foreach (DataRow plantdr in Exportdt.Rows)

                        {

                            Cursor cur = Cursors.Wait;

                            this.Cursor = cur;

                            string sheetname = plantdr["plant"].ToString();



                            if (sheetname == string.Empty)

                            {

                                sheetname = "Empty";

                            }



                            // Openning first Worksheet of the template file i.e. 'Sample1.xlsx'



                            ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                            worksheet1.Cells["A2:J3"].Merge = true;



                            using (ExcelRange rng = worksheet1.Cells["A2:J3"])

                            {

                                bool merge = rng.Merge;

                                rng.Value = Companyname;

                                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                rng.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);

                                rng.Style.Font.Color.SetColor(Color.White);

                                rng.Style.Font.Size = 20;

                            }



                            int count = 0;

                            ObjAbnor = new AbnormalReportBO();

                            ds = new DataSet();

                            ds = ObjAbnor.getAbnormalData("'" + companycode + "'", "", "", "", _Calendar.DisplayDate.Year.ToString(), _Calendar.DisplayDate.Month.ToString(), "", "", "", "", "", "", "", "", "", "", "", Task, "'" + plantdr["plant"].ToString() + "'");



                            for (int dtab = 0; dtab < 3; dtab++)

                            {

                                DataTable ResDt = new DataTable();

                                ResDt = ds.Tables[dtab];



                                if (ResDt.Rows.Count > 0)

                                {

                                    string SubTitlestring = "A" + (overallcount - 2).ToString() + ":J" + (overallcount - 2).ToString();

                                    worksheet1.Cells[SubTitlestring].Merge = true;



                                    using (ExcelRange rng = worksheet1.Cells[SubTitlestring])

                                    {

                                        bool merge = rng.Merge;



                                        if (dtab == 0)

                                        {

                                            rng.Value = "LOW";

                                        }

                                        else if (dtab == 1)

                                        {

                                            rng.Value = "MODERATE";

                                        }

                                        else if (dtab == 2)

                                        {

                                            rng.Value = "SEVERE";

                                        }



                                        rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                        rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                        rng.Style.Fill.BackgroundColor.SetColor(Color.DarkGreen);

                                        rng.Style.Font.Color.SetColor(Color.White);

                                        rng.Style.Font.Size = 14;

                                    }



                                    count = ResDt.Rows.Count;

                                    // storing header part in Excel



                                    for (int i = 1; i < ResDt.Columns.Count + 1; i++)

                                    {

                                        worksheet1.Cells[overallcount, i].Value = ResDt.Columns[i - 1].ColumnName;

                                    }



                                    string boldstring = "A" + overallcount.ToString() + ":J" + overallcount.ToString();



                                    using (ExcelRange rngbold = worksheet1.Cells[boldstring])

                                    {

                                        rngbold.Style.Font.Bold = true;

                                    }



                                    // storing Each row and column value to excel sheet



                                    for (int i = 0; i < ResDt.Rows.Count; i++)

                                    {

                                        for (int j = 0; j < ResDt.Columns.Count; j++)

                                        {

                                            worksheet1.Cells[i + overallcount + 1, j + 1].Value = ResDt.Rows[i][j].ToString();

                                        }

                                    }



                                    overallcount = ResDt.Rows.Count + overallcount + 8;

                                }

                            }



                            worksheet1.InsertRow(overallcount + 8, 16);

                            // Inserting values in the 5th row



                            worksheet1.Cells[overallcount + 8, 4].Value = "TOTAL NO OF EMP";

                            worksheet1.Cells[overallcount + 9, 4].Value = Lowcontent;

                            worksheet1.Cells[overallcount + 10, 4].Value = Moderatecontent;

                            worksheet1.Cells[overallcount + 11, 4].Value = Severecontent;

                            worksheet1.Cells[overallcount + 8, 5].Value = ds.Tables[6].Rows[0]["employeecount"].ToString();

                            worksheet1.Cells[overallcount + 9, 5].Value = ds.Tables[3].Rows[0]["Ccount"].ToString();

                            worksheet1.Cells[overallcount + 10, 5].Value = ds.Tables[4].Rows[0]["Ccount"].ToString();

                            worksheet1.Cells[overallcount + 11, 5].Value = ds.Tables[5].Rows[0]["Ccount"].ToString();

                            worksheet1.Cells[overallcount + 8, 6].Value = 100;

                            worksheet1.Cells[overallcount + 9, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-1]C[-1])*100,2)";

                            worksheet1.Cells[overallcount + 10, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-2]C[-1])*100,2)";

                            worksheet1.Cells[overallcount + 11, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-3]C[-1])*100,2)";

                            worksheet1.Cells[overallcount + 14, 4].Value = "TOTAL NO OF EMP";

                            worksheet1.Cells[overallcount + 15, 4].Value = Lowcontent;

                            worksheet1.Cells[overallcount + 16, 4].Value = Moderatecontent;

                            worksheet1.Cells[overallcount + 17, 4].Value = Severecontent;

                            worksheet1.Cells[overallcount + 14, 5].Value = 100;

                            worksheet1.Cells[overallcount + 15, 5].FormulaR1C1 = "=ROUND((R[-6]C/R[-7]C)*100,2)";

                            worksheet1.Cells[overallcount + 16, 5].FormulaR1C1 = "=ROUND((R[-6]C/R[-8]C)*100,2)";

                            worksheet1.Cells[overallcount + 17, 5].FormulaR1C1 = "=ROUND((R[-6]C/R[-9]C)*100,2)";

                            //worksheet1.Cells[overallcount + 18, 5].FormulaR1C1 = "=ROUND((R[-6]C/R[-10]C)*100,2)";

                            // Now we are going to create the Pie Chart



                            var chart = (worksheet1.Drawings.AddChart("PieChart", OfficeOpenXml.Drawing.Chart.eChartType.PieExploded3D) as ExcelPieChart);

                            // Setting title text of the Chart



                            chart.Title.Text = ChartTitle;

                            // Setting 5 pixel offset from 5th column of the first row



                            chart.SetPosition(overallcount + 20, 10, 0, 0);

                            // Setting width & height of the chart area



                            chart.SetSize(1000, 500);

                            //In the Pie Chart value will come from 'Value' column



                            //and show in the form of percentage



                            //Now I'll show you how to take values from the 'Value' column



                            ExcelAddress valueAddress = new ExcelAddress(overallcount + 15, 5, overallcount + 17, 5);

                            string celrange = "D" + (overallcount + 15).ToString() + ":D" + (overallcount + 17).ToString();

                            // Setting Series and XSeries of the chart



                            // Product name will be the item of the Chart



                            var ser = (chart.Series.Add(valueAddress.Address, celrange) as ExcelPieChartSerie);

                            // Setting chart properties



                            chart.DataLabel.ShowCategory = true;

                            chart.DataLabel.ShowPercent = true;

                            // Formatting Looks of the Chart



                            chart.Legend.Border.LineStyle = eLineStyle.Solid;

                            chart.Legend.Border.Fill.Style = eFillStyle.SolidFill;

                            chart.Legend.Border.Fill.Color = Color.DarkBlue;

                            // Switch the page layout view back to the normal



                            worksheet1.View.PageLayoutView = false;

                        }



                        if (package.Workbook.Worksheets.Count.ToString() != "0")

                        {

                            package.Save();

                        }



                        package.Dispose();

                        app.Quit();

                    }



                    app.Quit();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btncreat_Click(object sender, RoutedEventArgs e)

        {

            Creat();

        }



        private void btnbili_Click(object sender, RoutedEventArgs e)

        {

            Bili();

        }



        private void btnbloodsugar_Click(object sender, RoutedEventArgs e)

        {

            BloSug();

        }



        private void btntotchol_Click(object sender, RoutedEventArgs e)

        {

            TotChol();

        }



        private void btntgl_Click(object sender, RoutedEventArgs e)

        {

            TGL();

        }



        private void btnSAP_Click(object sender, RoutedEventArgs e)

        {

            SAP();

        }



        private void btnSGOT_Click(object sender, RoutedEventArgs e)

        {

            SGOT();

        }



        private void btnSGPT_Click(object sender, RoutedEventArgs e)

        {

            SGPT();

        }



        private void btnhyper_Click(object sender, RoutedEventArgs e)

        {

            Hyper();

        }



        private void HGTableExportExcel(DataTable Exportdt)

        {

            try

            {

                int overallcount = 8;



                if (Exportdt.Rows.Count > 0)

                {

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application



                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    //// creating new Excelsheet in workbook



                    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    filepath = "";

                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\ABNORMALREPORT\\" + companycode;



                    if (!Directory.Exists(filepath))

                    {

                        System.IO.Directory.CreateDirectory(filepath);

                    }



                    // Making a new file 'Sample2.xlsx'



                    FileInfo newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    // If there is any file having same name as 'Sample2.xlsx', then delete it first



                    if (newFile.Exists)

                    {

                        newFile.Delete();

                        newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    }



                    using (ExcelPackage package = new ExcelPackage(newFile))

                    {

                        foreach (DataRow plantdr in Exportdt.Rows)

                        {

                            Cursor cur = Cursors.Wait;

                            this.Cursor = cur;

                            string sheetname = plantdr["plant"].ToString();



                            if (sheetname == string.Empty)

                            {

                                sheetname = "Empty";

                            }



                            // Openning first Worksheet of the template file i.e. 'Sample1.xlsx'



                            ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                            worksheet1.Cells["A2:J3"].Merge = true;



                            using (ExcelRange rng = worksheet1.Cells["A2:J3"])

                            {

                                bool merge = rng.Merge;

                                rng.Value = Companyname;

                                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                rng.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);

                                rng.Style.Font.Color.SetColor(Color.White);

                                rng.Style.Font.Size = 20;

                            }



                            int count = 0;

                            ObjAbnor = new AbnormalReportBO();

                            ds = new DataSet();

                            ds = ObjAbnor.getAbnormalData("'" + companycode + "'", "", "", "", _Calendar.DisplayDate.Year.ToString(), _Calendar.DisplayDate.Month.ToString(), "", "", "", "", "", "", "", "", "", "", "", Task, "'" + plantdr["plant"].ToString() + "'");



                            if (ds.Tables.Count > 0)

                            {

                                for (int dtab = 0; dtab < 3; dtab++)

                                {

                                    DataTable ResDt = new DataTable();

                                    ResDt = ds.Tables[dtab];



                                    if (ResDt.Rows.Count > 0)

                                    {

                                        string SubTitlestring = "A" + (overallcount - 2).ToString() + ":J" + (overallcount - 2).ToString();

                                        worksheet1.Cells[SubTitlestring].Merge = true;



                                        using (ExcelRange rng = worksheet1.Cells[SubTitlestring])

                                        {

                                            bool merge = rng.Merge;



                                            if (dtab == 0)

                                            {

                                                rng.Value = "UNDER WEIGHT";

                                            }

                                            else if (dtab == 1)

                                            {

                                                rng.Value = "NORMAL";

                                            }

                                            else if (dtab == 2)

                                            {

                                                rng.Value = "OVER WEIGHT";

                                            }



                                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                            rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                            rng.Style.Fill.BackgroundColor.SetColor(Color.DarkGreen);

                                            rng.Style.Font.Color.SetColor(Color.White);

                                            rng.Style.Font.Size = 14;

                                        }



                                        count = ResDt.Rows.Count;

                                        // storing header part in Excel



                                        for (int i = 1; i < ResDt.Columns.Count + 1; i++)

                                        {

                                            worksheet1.Cells[overallcount, i].Value = ResDt.Columns[i - 1].ColumnName;

                                        }



                                        string boldstring = "A" + overallcount.ToString() + ":J" + overallcount.ToString();



                                        using (ExcelRange rngbold = worksheet1.Cells[boldstring])

                                        {

                                            rngbold.Style.Font.Bold = true;

                                        }



                                        // storing Each row and column value to excel sheet



                                        for (int i = 0; i < ResDt.Rows.Count; i++)

                                        {

                                            for (int j = 0; j < ResDt.Columns.Count; j++)

                                            {

                                                worksheet1.Cells[i + overallcount + 1, j + 1].Value = ResDt.Rows[i][j].ToString();

                                            }

                                        }



                                        overallcount = ResDt.Rows.Count + overallcount + 5;

                                    }

                                }



                                worksheet1.InsertRow(overallcount + 8, 16);

                                // Inserting values in the 5th row



                                worksheet1.Cells[overallcount + 8, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[overallcount + 9, 4].Value = Lowcontent;

                                worksheet1.Cells[overallcount + 10, 4].Value = Normalcontent;

                                worksheet1.Cells[overallcount + 11, 4].Value = Severecontent;

                                worksheet1.Cells[overallcount + 8, 5].Value = ds.Tables[6].Rows[0]["employeecount"].ToString();

                                worksheet1.Cells[overallcount + 9, 5].Value = ds.Tables[3].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[overallcount + 10, 5].Value = ds.Tables[4].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[overallcount + 11, 5].Value = ds.Tables[5].Rows[0]["Ccount"].ToString(); ;

                                worksheet1.Cells[overallcount + 8, 6].Value = 100;

                                worksheet1.Cells[overallcount + 9, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-1]C[-1])*100,2)";

                                worksheet1.Cells[overallcount + 10, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-2]C[-1])*100,2)";

                                worksheet1.Cells[overallcount + 11, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-3]C[-1])*100,2)";

                                worksheet1.Cells[overallcount + 13, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[overallcount + 14, 4].Value = Lowcontent;

                                worksheet1.Cells[overallcount + 15, 4].Value = Normalcontent;

                                worksheet1.Cells[overallcount + 16, 4].Value = Severecontent;

                                worksheet1.Cells[overallcount + 13, 5].Value = 100;

                                worksheet1.Cells[overallcount + 14, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-6]C)*100,2)";

                                worksheet1.Cells[overallcount + 15, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-7]C)*100,2)";

                                worksheet1.Cells[overallcount + 16, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-8]C)*100,2)";

                                // Now we are going to create the Pie Chart



                                var chart = (worksheet1.Drawings.AddChart("PieChart", OfficeOpenXml.Drawing.Chart.eChartType.PieExploded3D) as ExcelPieChart);

                                // Setting title text of the Chart



                                chart.Title.Text = ChartTitle;

                                // Setting 5 pixel offset from 5th column of the first row



                                chart.SetPosition(overallcount + 20, 10, 0, 0);

                                // Setting width & height of the chart area



                                chart.SetSize(1000, 500);

                                //In the Pie Chart value will come from 'Value' column



                                //and show in the form of percentage



                                //Now I'll show you how to take values from the 'Value' column



                                ExcelAddress valueAddress = new ExcelAddress(overallcount + 14, 5, overallcount + 16, 5);

                                string celrange = "D" + (overallcount + 14).ToString() + ":D" + (overallcount + 16).ToString();

                                // Setting Series and XSeries of the chart



                                // Product name will be the item of the Chart



                                var ser = (chart.Series.Add(valueAddress.Address, celrange) as ExcelPieChartSerie);

                                // Setting chart properties



                                chart.DataLabel.ShowCategory = true;

                                chart.DataLabel.ShowPercent = true;

                                // Formatting Looks of the Chart



                                chart.Legend.Border.LineStyle = eLineStyle.Solid;

                                chart.Legend.Border.Fill.Style = eFillStyle.SolidFill;

                                chart.Legend.Border.Fill.Color = Color.DarkBlue;

                                // Switch the page layout view back to the normal



                                worksheet1.View.PageLayoutView = false;

                            }

                        }



                        if (package.Workbook.Worksheets.Count.ToString() != "0")

                        {

                            package.Save();

                        }



                        package.Dispose();

                        app.Quit();

                    }



                    app.Quit();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnHg_Click(object sender, RoutedEventArgs e)

        {

            HeamMale();

        }



        private void btnhefemale_Click(object sender, RoutedEventArgs e)

        {

            HeamFemale();

        }



        private void btnldl_Click(object sender, RoutedEventArgs e)

        {

            LDL();

        }



        private void btnbmi_Click(object sender, RoutedEventArgs e)

        {

            BMI25to34();

        }



        private void btnlft_Click(object sender, RoutedEventArgs e)

        {

            BMI35to44();

        }



        private void button2_Click(object sender, RoutedEventArgs e)

        {

            BMI45andAbv();

        }



        private void OverallExportExcel(DataTable Exportdt)

        {

            try

            {

                if (Exportdt.Rows.Count > 0)

                {

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application



                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    //// creating new Excelsheet in workbook



                    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    filepath = "";

                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\ABNORMALREPORT\\" + companycode;



                    if (!Directory.Exists(filepath))

                    {

                        System.IO.Directory.CreateDirectory(filepath);

                    }



                    // Making a new file 'Sample2.xlsx'



                    FileInfo newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    // If there is any file having same name as 'Sample2.xlsx', then delete it first



                    if (newFile.Exists)

                    {

                        newFile.Delete();

                        newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    }



                    using (ExcelPackage package = new ExcelPackage(newFile))

                    {

                        foreach (DataRow plantdr in Exportdt.Rows)

                        {

                            Cursor cur = Cursors.Wait;

                            this.Cursor = cur;

                            ObjAbnor = new AbnormalReportBO();

                            ds = new DataSet();

                            ds = ObjAbnor.getAbnormalData("'" + companycode + "'", "", "", "", _Calendar.DisplayDate.Year.ToString(), _Calendar.DisplayDate.Month.ToString(), "", "", "", "", "", "", "", "", "", "", "", Task, "'" + plantdr["plant"].ToString() + "'");

                            DataTable ResDt = new DataTable();

                            ResDt = ds.Tables[0];



                            if (ResDt.Rows.Count > 0)

                            {

                                int passwordLength = 6;

                                string allowedChars = "abcdefghijkmnopqrstuvwxyz0123456789";

                                char[] chars = new char[passwordLength];

                                Random rd = new Random();

                                string pwd = "";

                                int count = ResDt.Rows.Count;

                                string sheetname = plantdr["plant"].ToString();



                                if (sheetname == string.Empty)

                                {

                                    sheetname = "Empty";

                                }



                                // Openning first Worksheet of the template file i.e. 'Sample1.xlsx'



                                ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                                worksheet1.Cells["A2:J3"].Merge = true;



                                using (ExcelRange rng = worksheet1.Cells["A2:J3"])

                                {

                                    bool merge = rng.Merge;

                                    rng.Value = Companyname;

                                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                    rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                    rng.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);

                                    rng.Style.Font.Color.SetColor(Color.White);

                                    rng.Style.Font.Size = 20;

                                }



                                // storing header part in Excel



                                for (int i = 1; i < ResDt.Columns.Count + 1; i++)

                                {

                                    worksheet1.Cells[5, i].Value = ResDt.Columns[i - 1].ColumnName;

                                }



                                //worksheet1.Cells[5, ResDt.Columns.Count + 1].Value = "Userid";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 2].Value = "Pwd";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 3].Value = "Path";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 4].Value = "Folder";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 5].Value = "Location";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 6].Value = "Plant";

                                //worksheet1.Cells[5, ResDt.Columns.Count + 7].Value = "Year";

                                //using (ExcelRange rngbold = worksheet1.Cells["A5:J5"])



                                using (ExcelRange rngbold = worksheet1.SelectedRange["5:5"])

                                {

                                    rngbold.Style.Font.Bold = true;

                                }



                                // storing Each row and column value to excel sheet



                                for (int i = 0; i < ResDt.Rows.Count; i++)

                                {

                                    //for (int k = 0; k < passwordLength; k++)



                                    //{

                                    //    pwd = pwd + allowedChars[rd.Next(0, allowedChars.Length)];

                                    //}



                                    for (int j = 0; j < ResDt.Columns.Count; j++)

                                    {

                                        worksheet1.Cells[i + 6, j + 1].Value = ResDt.Rows[i][j].ToString();

                                    }



                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 1].Value = ResDt.Rows[i][7].ToString().Substring(0, 4).ToLower() + ResDt.Rows[i][3].ToString();

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 2].Value = pwd;

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 3].Value = companycode + "\\" + plantdr["plant"].ToString() + "\\" + ResDt.Rows[i][7].ToString() + "_" + ResDt.Rows[i][3].ToString() + "_" + ResDt.Rows[i][2].ToString();

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 4].Value = ResDt.Rows[i][7].ToString() + "_" + ResDt.Rows[i][3].ToString() + "_" + ResDt.Rows[i][2].ToString();

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 5].Value = companycode;

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 6].Value = plantdr["plant"].ToString();

                                    //worksheet1.Cells[i + 6, ResDt.Columns.Count + 7].Value = _Calendar.DisplayDate.Year;

                                    //pwd = "";

                                }

                            }

                        }



                        if (package.Workbook.Worksheets.Count.ToString() != "0")

                        {

                            package.Save();

                        }



                        package.Dispose();

                        app.Quit();

                        Cursor cur1 = Cursors.Arrow;

                    }



                    app.Quit();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnoverallreport_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        //System.Windows.Forms.MessageBox.Show(dr["OrgName"].ToString()+ " " + dr["PlantName"].ToString());

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "OverallReport";

                        filename = "OVERALL REPORT";

                        OverallExportExcel(Plantdt);

                    }

                }



                Cursor cur1 = Cursors.Arrow;

                this.Cursor = cur1;

                Utilities.Message("Over-All Excel Exported Successfully");

                btnoverallreport.IsEnabled = true;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ChartAnalysis(DataTable Exportdt)

        {

            try

            {

                if (Exportdt.Rows.Count > 0)

                {

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application



                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    //// creating new Excelsheet in workbook



                    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    filepath = "";

                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\ABNORMALREPORT\\" + companycode;



                    if (!Directory.Exists(filepath))

                    {

                        System.IO.Directory.CreateDirectory(filepath);

                    }



                    // Making a new file 'Sample2.xlsx'



                    FileInfo newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    // If there is any file having same name as 'Sample2.xlsx', then delete it first



                    if (newFile.Exists)

                    {

                        newFile.Delete();

                        newFile = new FileInfo(filepath + "\\" + filename + ".xlsx");

                    }



                    using (ExcelPackage package = new ExcelPackage(newFile))

                    {

                        foreach (DataRow plantdr in Exportdt.Rows)

                        {

                            Cursor cur = Cursors.Wait;

                            this.Cursor = cur;

                            ObjAbnor = new AbnormalReportBO();

                            ds = new DataSet();

                            ds = ObjAbnor.getAbnormalData("'" + companycode + "'", "", "", "", _Calendar.DisplayDate.Year.ToString(), _Calendar.DisplayDate.Month.ToString(), "", "", "", "", "", "", "", "", "", "", "", Task, "'" + plantdr["plant"].ToString() + "'");

                            DataTable ResDt = new DataTable();

                            ResDt = ds.Tables[0];



                            if (ResDt.Rows.Count > 0)

                            {

                                int count = ResDt.Rows.Count;

                                string sheetname = plantdr["plant"].ToString();



                                if (sheetname == string.Empty)

                                {

                                    sheetname = "Empty";

                                }



                                // Openning first Worksheet of the template file i.e. 'Sample1.xlsx'



                                ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                                worksheet1.Cells["A2:J3"].Merge = true;



                                using (ExcelRange rng = worksheet1.Cells["A2:J3"])

                                {

                                    bool merge = rng.Merge;

                                    rng.Value = Companyname;

                                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                    rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

                                    rng.Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);

                                    rng.Style.Font.Color.SetColor(Color.White);

                                    rng.Style.Font.Size = 20;

                                }



                                worksheet1.InsertRow(5, 17);

                                // Inserting values in the 5th row



                                worksheet1.Cells[5, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[6, 4].Value = Lowcontent;

                                worksheet1.Cells[7, 4].Value = Normalcontent;

                                worksheet1.Cells[8, 4].Value = Severecontent;

                                worksheet1.Cells[5, 5].Value = ds.Tables[3].Rows[0]["employeecount"].ToString();

                                worksheet1.Cells[6, 5].Value = ds.Tables[0].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[7, 5].Value = ds.Tables[1].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[8, 5].Value = ds.Tables[2].Rows[0]["Ccount"].ToString();

                                worksheet1.Cells[5, 6].Value = 100;

                                worksheet1.Cells[6, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-1]C[-1])*100,2)";

                                worksheet1.Cells[7, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-2]C[-1])*100,2)";

                                worksheet1.Cells[8, 6].FormulaR1C1 = "=ROUND((RC[-1]/R[-3]C[-1])*100,2)";

                                worksheet1.Cells[10, 4].Value = "TOTAL NO OF EMP";

                                worksheet1.Cells[11, 4].Value = Lowcontent;

                                worksheet1.Cells[12, 4].Value = Normalcontent;

                                worksheet1.Cells[13, 4].Value = Severecontent;

                                worksheet1.Cells[10, 5].Value = 100;

                                worksheet1.Cells[11, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-6]C)*100,2)";

                                worksheet1.Cells[12, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-7]C)*100,2)";

                                worksheet1.Cells[13, 5].FormulaR1C1 = "=ROUND((R[-5]C/R[-8]C)*100,2)";

                                //worksheet1.Cells[overallcount + 18, 5].FormulaR1C1 = "=ROUND((R[-6]C/R[-10]C)*100,2)";

                                // Now we are going to create the Pie Chart



                                var chart = (worksheet1.Drawings.AddChart("PieChart", OfficeOpenXml.Drawing.Chart.eChartType.PieExploded3D) as ExcelPieChart);

                                // Setting title text of the Chart



                                chart.Title.Text = ChartTitle;

                                // Setting 5 pixel offset from 5th column of the first row



                                chart.SetPosition(15, 10, 0, 0);

                                // Setting width & height of the chart area



                                chart.SetSize(1000, 500);

                                //In the Pie Chart value will come from 'Value' column



                                //and show in the form of percentage



                                //Now I'll show you how to take values from the 'Value' column



                                ExcelAddress valueAddress = new ExcelAddress(11, 5, 13, 5);

                                string celrange = "D" + (11).ToString() + ":D" + (13).ToString();

                                // Setting Series and XSeries of the chart



                                // Product name will be the item of the Chart



                                var ser = (chart.Series.Add(valueAddress.Address, celrange) as ExcelPieChartSerie);

                                // Setting chart properties



                                chart.DataLabel.ShowCategory = true;

                                chart.DataLabel.ShowPercent = true;

                                // Formatting Looks of the Chart



                                chart.Legend.Border.LineStyle = eLineStyle.Solid;

                                chart.Legend.Border.Fill.Style = eFillStyle.SolidFill;

                                chart.Legend.Border.Fill.Color = Color.DarkBlue;

                                // Switch the page layout view back to the normal



                                worksheet1.View.PageLayoutView = false;

                            }

                        }



                        if (package.Workbook.Worksheets.Count.ToString() != "0")

                        {

                            package.Save();

                        }



                        package.Dispose();

                        app.Quit();

                    }



                    app.Quit();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnagewise_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);

                        Task = "ChartAnalysis";

                        filename = "CHART ANALYSIS";

                        ChartTitle = "AGEWISE ANALYSIS CHART";

                        Lowcontent = "NO OF EMP BETWEEN 25 TO 35 ";

                        Normalcontent = "NO OF EMP BETWEEN 35 TO 45  ";

                        Severecontent = "NO OF EMP ABOVE 45 ";

                        ChartAnalysis(Plantdt);

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnIdcard_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                        foreach (DataRow plantdr in Plantdt.Rows)

                        {

                            perdt = new DataTable();

                            perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                            if (perdt.Rows.Count > 0)

                            {

                                Cursor cur = Cursors.Wait;

                                this.Cursor = cur;

                                btnExportpdreport.IsEnabled = false;

                                Hidden();



                                foreach (DataRow drr in perdt.Rows)

                                {

                                    filepath = "";

                                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\IDCARD\\" + companycode + "\\" + plantdr["plant"].ToString() + "\\" + drr["Ref_No"].ToString() + "_" + drr["LastName"].ToString() + "_" + drr["Emp_ID"].ToString();



                                    if (!Directory.Exists(filepath))

                                    {

                                        System.IO.Directory.CreateDirectory(filepath);

                                        empid = drr["emp_ID"].ToString();

                                        Front();

                                        Thread.Sleep(1000);

                                        Rear();

                                    }

                                }

                            }

                        }



                        Cursor cur1 = Cursors.Arrow;

                        this.Cursor = cur1;

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Front()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetIDCardReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSIDCARD", ds.Tables[0]));



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptIdCard.rdlc";// Path of the rdlc file



                    reportViewer.RefreshReport();

                    savePath = filepath + "\\Front.jpg";

                    var byts = reportViewer.LocalReport.Render("Image", "<DeviceInfo><OutputFormat>PNG</OutputFormat></DeviceInfo>");

                    File.WriteAllBytes(savePath, byts);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Rear()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetIDCardReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSIDCARD", ds.Tables[0]));



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptIdCard.rdlc";// Path of the rdlc file



                    reportViewer.RefreshReport();

                    savePath = filepath + "\\Rear.png";

                    var byts = reportViewer.LocalReport.Render("Image", "<DeviceInfo><OutputFormat>PNG</OutputFormat></DeviceInfo>");

                    File.WriteAllBytes(savePath, byts);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnIDcardimg_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("Getsubcompany", cmbcompname.Text);

                if (dt.Rows.Count == 0 && !string.IsNullOrWhiteSpace(cmbcompname.Text))
                {
                    dt = new DataTable();
                    dt.Columns.Add("OrgName");
                    dt.Columns.Add("PlantName");
                    DataRow newRow = dt.NewRow();
                    newRow["OrgName"] = cmbcompname.Text;
                    newRow["PlantName"] = !string.IsNullOrWhiteSpace(cmbCompanycode.Text) ? cmbCompanycode.Text : cmbcompname.Text;
                    dt.Rows.Add(newRow);
                }



                if (dt.Rows.Count > 0)

                {

                    foreach (DataRow dr in dt.Rows)

                    {

                        Companyname = dr["OrgName"].ToString();

                        companycode = dr["PlantName"].ToString();

                        DataTable Plantdt = new DataTable();

                        Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                        foreach (DataRow plantdr in Plantdt.Rows)

                        {

                            perdt = new DataTable();

                            perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                            if (perdt.Rows.Count > 0)

                            {

                                Cursor cur = Cursors.Wait;

                                this.Cursor = cur;

                                btnExportpdreport.IsEnabled = false;

                                Hidden();



                                foreach (DataRow drr in perdt.Rows)

                                {

                                    filepath = "";

                                    filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\IDCARD\\" + companycode + "\\" + plantdr["plant"].ToString() + "\\" + drr["Ref_No"].ToString() + "_" + drr["LastName"].ToString() + "_" + drr["Emp_ID"].ToString();



                                    if (!Directory.Exists(filepath))

                                    {

                                        System.IO.Directory.CreateDirectory(filepath);

                                        empid = drr["emp_ID"].ToString();

                                        Frontwithimg();

                                        //Thread.Sleep(1000);

                                        //Rear();

                                    }

                                }

                            }

                        }



                        Cursor cur1 = Cursors.Arrow;

                        this.Cursor = cur1;

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Frontwithimg()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetIDCardReport", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSIDCARD", ds.Tables[0]));



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptIDcardWithImage.rdlc";// Path of the rdlc file



                    reportViewer.RefreshReport();

                    savePath = filepath + "\\Front.jpg";

                    var byts = reportViewer.LocalReport.Render("Image", "<DeviceInfo><OutputFormat>PNG</OutputFormat></DeviceInfo>");

                    File.WriteAllBytes(savePath, byts);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button1_Click(object sender, RoutedEventArgs e)

        {

            //MessageBox.Show(cmbcompname.Text.Substring(0, 5));



            try

            {

                if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "")

                {

                    return;

                }



                tbkstatus.Visibility = Visibility.Visible;

                Companyname = cmbCompNam.Text;

                companycode = cmbCompanycode.Text;

                String empno = "0";

                DataTable Plantdt = new DataTable();

                Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                foreach (DataRow plantdr in Plantdt.Rows)

                {

                    perdt = new DataTable();

                    perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                    if (perdt.Rows.Count > 0)

                    {

                        foreach (DataRow drr in perdt.Rows)

                        {

                            filepath = "";

                            filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + plantdr["plant"].ToString() + "\\" + drr["Ref_No"].ToString() + "_" + drr["LastName"].ToString() + "_" + drr["emp_ID"].ToString();



                            if (Directory.Exists(filepath))

                            {

                                DirectoryInfo di = new DirectoryInfo(filepath);

                                FileInfo[] fi = di.GetFiles("*", SearchOption.TopDirectoryOnly);



                                if (fi.Length.ToString() != "6")



                                    empno = empno + "," + drr["emp_ID"].ToString();

                                //MessageBox.Show(drr["emp_ID"].ToString());

                            }

                        }

                    }

                }



                Utilities.Message(empno);

                Utilities.WriteLog(empno);

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnpwdxl_Click(object sender, RoutedEventArgs e)

        {

            //if (MessageBox.Show("All = Yes, No = Inividual ", "Password xls", MessageBoxButton.YesNoCancel) ==  MessageBoxResult.Cancel   ) ;

            //{ return; }



            //MessageBox.Show("All = Yes, No = Inividual ", "Password xls", MessageBoxButton.YesNo);

            //if (MessageBoxResult.Cancel == MessageBoxResult.Cancel) ;

            //{

            //    Utilities.Message("Cancel");

            //}



            //if (MessageBoxResult.Yes == MessageBoxResult.Yes) ;

            //{

            //    Utilities.Message("Yes");

            //}



            //if (MessageBoxResult.No == MessageBoxResult.No) ;

            //{

            //    Utilities.Message("No");

            //}



            //return;

            Cursor cur = Cursors.Wait;

            this.Cursor = cur;

            btnpwdxl.IsEnabled = false;

            int i = 2;

            int passwordLength = 6;

            string allowedChars = "abcdefghijkmnopqrstuvwxyz0123456789";

            char[] chars = new char[passwordLength];

            Random rd = new Random();

            string pwd = "";

            string SqlQry = "";

            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

            // creating new WorkBook within Excel application



            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

            filepath = "";

            filepath = cmbDrive.Text + "\\SGREPwdXL";



            if (!Directory.Exists(filepath))

            {

                System.IO.Directory.CreateDirectory(filepath);

            }



            FileInfo newFile = new FileInfo(filepath + "\\" + "SGREPwdXLs_" + cmbCompanycode.Text + ".xlsx");

            // If there is any file having same name as 'Sample2.xlsx', then delete it first



            if (newFile.Exists)

            {

                newFile.Delete();

                newFile = new FileInfo(filepath + "\\" + "SGREPwdXLs_" + cmbCompanycode.Text + ".xlsx");

            }



            using (ExcelPackage package = new ExcelPackage(newFile))

            {

                string sheetname = "Password";



                if (sheetname == string.Empty)

                {

                    sheetname = "Empty";

                }



                ExcelWorksheet worksheet1 = package.Workbook.Worksheets.Add(sheetname);

                worksheet1.Cells[1, 1].Value = "Emp_ID";

                worksheet1.Cells[1, 2].Value = "Emp_Name";

                worksheet1.Cells[1, 3].Value = "User_ID";

                worksheet1.Cells[1, 4].Value = "Pwd";

                worksheet1.Cells[1, 5].Value = "Path";



                worksheet1.Cells[1, 6].Value = "Folder";//Name_Refno_empid



                worksheet1.Cells[1, 7].Value = "Location";//CompanyCode



                worksheet1.Cells[1, 8].Value = "Plant";

                worksheet1.Cells[1, 9].Value = "Year";

                worksheet1.Cells[1, 10].Value = "Ref_No";

                //using (ExcelRange rngbold = worksheet1.Cells["A5:J5"])



                using (ExcelRange rngbold = worksheet1.SelectedRange["1:1"])

                {

                    rngbold.Style.Font.Bold = true;

                }



                if (Conn.State == ConnectionState.Closed)

                {

                    Conn.Open();

                }



                SqlQry = "select a.companycode,a.emp_id,a.plant,a.lastname,a.ref_no from tbl_EmployeeMaster a,tbl_PersonalDetails b where a.Emp_id =b.Emp_id AND a.Ref_No  =b.Ref_No ORDER BY  a.companycode, a.PLANT,A.Emp_ID";

                MessageBoxResult Dr = MessageBox.Show("All = Yes, Inividual Company Code = No", "Message", MessageBoxButton.YesNo);

                //Dr = MessageBox.Show("Are you sure want to Delete", "Message", MessageBoxButton.YesNo);



                if (Dr == MessageBoxResult.No)



                //if (MessageBox.Show("All = Yes, Inividual Company Code = No ", "Password xls", MessageBoxButton.YesNo) == MessageBoxResult.No)

                {

                    SqlQry = "select a.companycode,a.emp_id,a.plant,a.lastname,a.ref_no from tbl_EmployeeMaster a,tbl_PersonalDetails b where a.Emp_id =b.Emp_id AND a.Ref_No  =b.Ref_No and a.companycode='" + cmbCompanycode.Text + "'  ORDER BY  a.companycode, a.PLANT,A.Emp_ID";

                }



                SqlCommand cd = new SqlCommand(SqlQry, Conn);

                cd.ExecuteNonQuery();

                SqlDataReader dr = cd.ExecuteReader();

                //dr.Read();



                while (dr.Read())

                {

                    for (int k = 0; k < passwordLength; k++)

                    {

                        pwd = pwd + allowedChars[rd.Next(0, allowedChars.Length)];

                    }



                    worksheet1.Cells[i, 1].Value = dr["emp_id"].ToString();

                    worksheet1.Cells[i, 2].Value = dr["lastname"].ToString();

                    //worksheet1.Cells[i, 3].Value = dr["lastname"].ToString().Substring(0, 4).ToLower() + dr["ref_no"].ToString();

                    worksheet1.Cells[i, 3].Value = dr["lastname"].ToString().Substring(0, 4).ToLower().Replace(" ", "") + dr["ref_no"].ToString();



                    worksheet1.Cells[i, 4].Value = pwd;//pwd



                    worksheet1.Cells[i, 5].Value = dr["companycode"].ToString() + "\\" + dr["PLANT"].ToString() + "\\" + dr["lastname"].ToString() + "_" + dr["ref_no"].ToString() + "_" + dr["emp_id"].ToString(); //path



                    worksheet1.Cells[i, 6].Value = dr["lastname"].ToString() + "_" + dr["ref_no"].ToString() + "_" + dr["emp_id"].ToString();//Name_Refno_empid



                    worksheet1.Cells[i, 7].Value = dr["companycode"].ToString();//CompanyCode



                    worksheet1.Cells[i, 8].Value = dr["PLANT"].ToString();

                    worksheet1.Cells[i, 9].Value = "2021-2022";

                    worksheet1.Cells[i, 10].Value = dr["ref_no"].ToString();

                    pwd = "";

                    i++;

                }



                worksheet1.Cells.AutoFitColumns();

                //worksheet1.Cells.EntireColumn.AutoFit();

                dr.Close();



                if (Conn.State == ConnectionState.Open)

                {

                    Conn.Close();

                }



                if (package.Workbook.Worksheets.Count.ToString() != "0")

                {

                    package.Save();

                }



                package.Dispose();

                app.Quit();

            }



            Cursor cur1 = Cursors.Arrow;

            this.Cursor = cur1;

            btnpwdxl.IsEnabled = true;

            Utilities.Message("Password Exported Successfully");

        }



        private void cmbCompanycode_DropDownClosed(object sender, EventArgs e)

        {

            try

            {

                cmbCompNam.SelectedValue = cmbCompanycode.SelectedValue;

                bindcomboplant();

                SaveABNSettings();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbCompNam_DropDownClosed(object sender, EventArgs e)

        {

            try

            {

                cmbCompanycode.SelectedValue = cmbCompNam.SelectedValue;

                bindcomboplant();

                SaveABNSettings();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void bindcomboplant()

        {

            try

            {

                cmbplant.ItemsSource = null;

                cmbEmp.ItemsSource = null;

                //cmb.DropDownStyle = ComboBoxStyle.DropDownList;

                //SqlCommand cmd = new SqlCommand();



                if (Conn.State == ConnectionState.Closed)

                {

                    Conn.Open();

                }



                DataTable dt = new DataTable();

                SqlCommand cmd = new SqlCommand("select distinct plant from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' order by plant", Conn);

                SqlDataReader myReader = cmd.ExecuteReader();

                dt.Load(myReader);



                if (dt.Rows.Count > 0)

                {

                    DataRow dr = dt.NewRow();

                    cmbplant.ItemsSource = ((IListSource)dt).GetList();

                    cmbplant.DisplayMemberPath = "plant";

                    cmbplant.SelectedValuePath = "plant";

                }



                if (Conn.State == ConnectionState.Open)

                {

                    Conn.Close();

                }

            }

            catch (Exception exp)

            {

                MessageBox.Show(exp.Message);

            }

        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnCCW_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                SaveABNSettings();

                if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "")

                {

                    return;

                }



                tbkstatus.Visibility = Visibility.Visible;

                Companyname = cmbCompNam.Text;

                companycode = cmbCompanycode.Text;

                DataTable Plantdt = new DataTable();

                Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                foreach (DataRow plantdr in Plantdt.Rows)

                {

                    perdt = new DataTable();

                    perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                    if (perdt.Rows.Count > 0)

                    {

                        Cursor cur = Cursors.Wait;

                        this.Cursor = cur;

                        btnCCW.IsEnabled = false;

                        Hidden();



                        double fromVal = 0;
                        double toVal = double.MaxValue;
                        if (!string.IsNullOrWhiteSpace(txtFrom.Text))
                        {
                            double.TryParse(txtFrom.Text.Trim(), out fromVal);
                        }
                        if (!string.IsNullOrWhiteSpace(txtTo.Text))
                        {
                            if (!double.TryParse(txtTo.Text.Trim(), out toVal))
                            {
                                toVal = double.MaxValue;
                            }
                        }

                        foreach (DataRow drr in perdt.Rows)
                        {
                            double refVal = 0;
                            if (drr["Ref_No"] != null && double.TryParse(drr["Ref_No"].ToString().Trim(), out refVal))
                            {
                                if (refVal >= fromVal && refVal <= toVal)
                                {
                                    string basePlantPath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + plantdr["plant"].ToString();
                                    ExportEmployeeReports(drr, basePlantPath);
                                }
                            }
                            else
                            {
                                if (fromVal == 0 && toVal == double.MaxValue)
                                {
                                    string basePlantPath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + plantdr["plant"].ToString();
                                    ExportEmployeeReports(drr, basePlantPath);
                                }
                            }
                        }

                    }

                }



                Cursor cur1 = Cursors.Arrow;

                this.Cursor = cur1;

                btnCCW.IsEnabled = true;

                tbkstatus.Visibility = Visibility.Collapsed;

                bool isMergedMsg = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                Utilities.Message(isMergedMsg ? "Company Code Wise Merged PDF Exported Successfully" : "Company Code Wise PDF Exported Successfully");

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        void PrintReport(Action bindMethod)

        {

            bindMethod(); // Call the specific bind method (e.g., Lab1Detbind)



            Thread.Sleep(1000);

        }



        private void btnplntW_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "" || cmbplant.Text.Trim() == "")

                {

                    return;

                }



                tbkstatus.Visibility = Visibility.Visible;

                Companyname = cmbCompNam.Text;

                companycode = cmbCompanycode.Text;

                perdt = new DataTable();

                perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, cmbplant.Text);



                if (perdt.Rows.Count > 0)

                {

                    Cursor cur = Cursors.Wait;

                    this.Cursor = cur;

                    btnPlntW.IsEnabled = false;

                    Hidden();



                    foreach (DataRow drr in perdt.Rows)

                    {

                        //if (Convert.ToDouble( drr["Ref_No"].ToString())>300 && Convert.ToDouble( drr["Ref_No"].ToString())<351 )



                        //{

                        string basePlantPath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + cmbplant.Text;
                        ExportEmployeeReports(drr, basePlantPath);



                        //}

                    }

                }



                Cursor cur1 = Cursors.Arrow;

                this.Cursor = cur1;

                btnPlntW.IsEnabled = true;

                tbkstatus.Visibility = Visibility.Collapsed;

                bool isMergedMsg = (cmbPdfType != null && cmbPdfType.SelectedIndex == 0);
                Utilities.Message(isMergedMsg ? "Plant Wise Merged PDF Exported Successfully" : "Plant Wise PDF Exported Successfully");

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void UrineStoolbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", companycode);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    if (Conn.State == ConnectionState.Closed)

                    {

                        Conn.Open();

                    }



                    SqlCommand cda = new SqlCommand("select distinct Micro_PUS_Cell from tbl_PersonalDetails where Emp_id='" + empid + "'  and CompanyCode='" + cmbCompanycode.Text + "' order by Micro_PUS_Cell", Conn);

                    cda.ExecuteNonQuery();

                    SqlDataReader dra = cda.ExecuteReader();

                    //dr.Read();



                    while (dra.Read())

                    {

                        if (dra["Micro_PUS_Cell"].ToString() == "-") return;

                        ReportDataSource reportDataSource = new ReportDataSource();

                        reportViewer.LocalReport.DataSources.Clear();

                        reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                        string company = cmbcompname.Text;

                        bool headerCheck = (ChkHeader.IsChecked == true);



                        bool isCBRE_US = company.ToUpper().Contains("CBRE")
                            || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("CBRE"))
                            || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("CBRE"))
                            || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                        bool isSenvion_US = company.ToUpper().Contains("SENVION")
                            || (!string.IsNullOrEmpty(Companyname) && Companyname.ToUpper().Contains("SENVION"))
                            || (!string.IsNullOrEmpty(companycode) && companycode.ToUpper().Contains("SENVION"))
                            || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                        if (isSenvion_US)
                        {
                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrine_Senvion.rdlc";
                            ReportParameter[] paramSenUrine = new ReportParameter[1];
                            paramSenUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                            try { reportViewer.LocalReport.SetParameters(paramSenUrine); } catch { }
                        }
                        else if (isCBRE_US)
                        {
                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_CBRE.rdlc";
                            ReportParameter[] paramCbreUrine = new ReportParameter[1];
                            paramCbreUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                            try { reportViewer.LocalReport.SetParameters(paramCbreUrine); } catch { }
                        }
                        else if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") )))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrine_Ingeteam.rdlc";

                        }

                        else if (company.StartsWith("-"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool2.rdlc";

                        }

                        else if (company.StartsWith("POWER MECH"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_2.rdlc";

                        }

                        else if (company.StartsWith("Val"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";

                        }

                        else if (company.StartsWith("POW"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }//

                        else if (cmbCompanycode.Text.StartsWith("Sodexo - Narayana"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }

                        else if (company.ToUpper().Contains("INGETEAM")

                        || (!string.IsNullOrEmpty(Companyname) && (Companyname.ToUpper().Contains("INGETEAM") ))

                        || (!string.IsNullOrEmpty(companycode) && (companycode.ToUpper().Contains("INGETEAM") ))

                        || company.Contains("HCL"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }

                        else if (company.Contains("SEN"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }

                        else if (company.Contains("SODEXO - BRODCOM"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }

                        else if (company.StartsWith("ZUK"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_Zuka.rdlc";

                        }

                        else if (company.StartsWith("SODEXO") )

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        }

                        else

                        {

                            // Default report if no prefix matches



                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";

                        }



                        //reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";// Path of the rdlc file



                        ReportParameter[] paramUrine = new ReportParameter[1];

                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());



                        try

                        {

                            bool hasHeaderHidden = false;



                            foreach (Microsoft.Reporting.WinForms.ReportParameterInfo p in reportViewer.LocalReport.GetParameters())

                            {

                                if (p.Name == "HeaderHidden")

                                {

                                    hasHeaderHidden = true;

                                    break;

                                }

                            }



                            if (hasHeaderHidden)

                            {

                                try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }

                            }

                        }

                        catch { }



                        reportViewer.RefreshReport();

                        savePath = filepath + "\\UrineStool.pdf";

                        Warning[] warnings;

                        string[] streamids;

                        string mimeType;

                        string encoding;

                        string filenameExtension;



                        byte[] bytes = reportViewer.LocalReport.Render(



                            "PDF", null, out mimeType, out encoding, out filenameExtension,



                            out streamids, out warnings);



                        using (System.IO.FileStream fs = System.IO.File.Create(savePath))

                        {

                            fs.Write(bytes, 0, bytes.Length);

                        }

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbplant_DropDownClosed(object sender, EventArgs e)

        {

            if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "" || cmbplant.Text.Trim() == "")

            {

                return;

            }



            try

            {

                cmbEmp.ItemsSource = null;

                //cmb.DropDownStyle = ComboBoxStyle.DropDownList;

                //SqlCommand cmd = new SqlCommand();



                if (Conn.State == ConnectionState.Closed)

                {

                    Conn.Open();

                }



                DataTable dt = new DataTable();

                SqlCommand cmd = new SqlCommand("select distinct Emp_ID from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' and plant='" + cmbplant.Text + "' order by Emp_ID", Conn);

                SqlDataReader myReader = cmd.ExecuteReader();

                dt.Load(myReader);



                if (dt.Rows.Count > 0)

                {

                    DataRow dr = dt.NewRow();

                    cmbEmp.ItemsSource = ((IListSource)dt).GetList();

                    cmbEmp.DisplayMemberPath = "Emp_ID";

                    cmbEmp.SelectedValuePath = "Emp_ID";

                }



                if (Conn.State == ConnectionState.Open)

                {

                    Conn.Close();

                }

            }

            catch (Exception exp)

            {

                MessageBox.Show(exp.Message);

            }

        }



        private void btnEmpW_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "" || cmbplant.Text.Trim() == "" || cmbEmp.Text.Trim() == "")

                {

                    return;

                }



                tbkstatus.Visibility = Visibility.Visible;

                Companyname = cmbCompNam.Text;

                companycode = cmbCompanycode.Text;

                Cursor cur = Cursors.Wait;

                this.Cursor = cur;

                btnEmpW.IsEnabled = false;

                Hidden();



                if (Conn.State == ConnectionState.Closed)

                {

                    Conn.Open();

                }



                SqlCommand cd = new SqlCommand("select lastname,ref_no  from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' and plant='" + cmbplant.Text + "' and emp_id='" + cmbEmp.Text + "'", Conn);

                cd.ExecuteNonQuery();

                SqlDataReader dr = cd.ExecuteReader();

                dr.Read();

                string a = "select lastname,ref_no  from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' and plant='" + cmbplant.Text + "' and emp_id='" + cmbEmp.Text + "'";

                //lblAllTotalRecords.Content = dr[0].ToString();

                //filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + cmbplant.Text + "\\" + drr["Ref_No"].ToString() + "_" + drr["LastName"].ToString() + "_" + drr["emp_ID"].ToString();

                filepath = "";

                //System.Windows.Forms.MessageBox.Show(dr[1].ToString());

                filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + cmbplant.Text + "\\" + dr[1].ToString() + "_" + dr[0].ToString() + "_" + cmbEmp.Text;



                if (!Directory.Exists(filepath))

                {

                    System.IO.Directory.CreateDirectory(filepath);

                    empid = cmbEmp.Text;

                    GeneralDetbind();

                    Thread.Sleep(1000);

                    SystemicDetbind();

                    Thread.Sleep(1000);

                    Lab1Detbind();

                    Thread.Sleep(1000);

                    AudiogramDetbind();

                    Thread.Sleep(1000);

                    UrineStoolbind();

                }



                dr.Close();



                if (Conn.State == ConnectionState.Open)

                {

                    Conn.Close();

                }



                Cursor cur1 = Cursors.Arrow;

                this.Cursor = cur1;

                btnEmpW.IsEnabled = true;

                tbkstatus.Visibility = Visibility.Collapsed;

                Utilities.Message("Emp Id Wise PDF Exported Successfully");

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnAllRep_Click(object sender, RoutedEventArgs e)

        {

            //this.IsEnabled = false;

            allxl = true;

            btnAllRep.IsEnabled = false;

            PresComp();

            Smok();

            Alch();

            Diet();

            Toba();

            Audi();

            Colo();

            PFT();

            ECG();

            RefErr();

            Hyper();

            Creat();

            Bili();

            BloSug();

            LDL();

            SGOT();

            TotChol();

            TGL();

            SGPT();

            SAP();

            HeamMale();

            HeamFemale();

            BMI25to34();

            BMI35to44();

            BMI45andAbv();

            Cursor cur1 = Cursors.Arrow;

            this.Cursor = cur1;

            Utilities.Message("25 Excel Exported Successfully");

            btnAllRep.IsEnabled = true;

            allxl = false;

            //this.IsEnabled = true ;

        }



        private void btnChemAler_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                if (cmbCompanycode.Text.Trim() == "" || cmbCompNam.Text.Trim() == "")

                {

                    return;

                }



                tbkstatus.Visibility = Visibility.Visible;

                Companyname = cmbCompNam.Text;

                companycode = cmbCompanycode.Text;

                DataTable Plantdt = new DataTable();

                Plantdt = ObjOrgBO.getcombobindDetails("GetPlant", companycode);



                foreach (DataRow plantdr in Plantdt.Rows)

                {

                    perdt = new DataTable();

                    perdt = Objemp.getEmployeeDetailswithplant(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), companycode, plantdr["plant"].ToString());



                    if (perdt.Rows.Count > 0)

                    {

                        Cursor cur = Cursors.Wait;

                        this.Cursor = cur;

                        btnChemAler.IsEnabled = false;

                        Hidden();



                        foreach (DataRow drr in perdt.Rows)

                        {

                            filepath = "";

                            //System.Windows.Forms.MessageBox.Show(drr["department"].ToString());

                            filepath = cmbDrive.Text + "\\" + cmbcompname.Text + "_" + _Calendar.DisplayDate.Month + "_" + _Calendar.DisplayDate.Year + "\\PDFREPORT\\" + companycode + "\\" + plantdr["plant"].ToString() + "\\" + drr["department"].ToString() + "\\" + drr["Ref_No"].ToString() + "_" + drr["LastName"].ToString() + "_" + drr["emp_ID"].ToString();



                            if (!Directory.Exists(filepath))

                            {

                                refno = "";

                                refno = drr["Ref_No"].ToString();

                                System.IO.Directory.CreateDirectory(filepath);

                                //tbkstatus.Text = filepath;

                                empid = drr["emp_ID"].ToString();

                                //GeneralDetbind();

                                ChemAllerbind();

                                Thread.Sleep(1000);

                                //return;

                                //Lab1Detbind();

                                //Thread.Sleep(1000);

                                //Lab2Detbind();

                                //Thread.Sleep(1000);

                                //SystemicDetbind();

                                //Thread.Sleep(2000);

                                //AudiogramDetbind();

                                //Thread.Sleep(2000);

                                //PFTDetbind();

                            }

                        }

                    }

                }



                Cursor cur1 = Cursors.Arrow;

                this.Cursor = cur1;

                btnChemAler.IsEnabled = true;

                tbkstatus.Visibility = Visibility.Collapsed;

                Utilities.Message("Company Code Wise PDF Exported Successfully");

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ChkSelectAll_Checked(object sender, RoutedEventArgs e)

        {

            ChkGen1.IsChecked = true;

            ChkL1.IsChecked = true;

            ChkL2.IsChecked = true;

            ChkUri.IsChecked = true;

            ChkAud.IsChecked = true;

            ChkPFT.IsChecked = true;

            ChkXRay.IsChecked = true;

            ChkFit.IsChecked = true;

            ChkGen2.IsChecked = true;

            ChkL3.IsChecked = true;

            ChkL4.IsChecked = true;

            ChkL5.IsChecked = true;

            ChkL6.IsChecked = true;

            SaveABNSettings();

        }



        private void ChkSelectAll_Unchecked(object sender, RoutedEventArgs e)

        {

            ChkGen1.IsChecked = false;

            ChkL1.IsChecked = false;

            ChkL2.IsChecked = false;

            ChkUri.IsChecked = false;

            ChkAud.IsChecked = false;

            ChkPFT.IsChecked = false;

            ChkXRay.IsChecked = false;

            ChkFit.IsChecked = false;

            ChkGen2.IsChecked = false;

            ChkL3.IsChecked = false;

            ChkL4.IsChecked = false;

            ChkL5.IsChecked = false;

            ChkL6.IsChecked = false;

            SaveABNSettings();

        }

        private void SaveABNSettings()
        {
            try
            {
                Properties.Settings.Default.ABN_CompName     = cmbcompname.Text ?? "";
                Properties.Settings.Default.ABN_CompCode     = cmbCompanycode.Text ?? "";
                Properties.Settings.Default.ABN_CompNam      = cmbCompNam.Text ?? "";
                Properties.Settings.Default.ABN_Drive        = cmbDrive.Text ?? "D:";
                Properties.Settings.Default.ABN_From         = txtFrom.Text ?? "1";
                Properties.Settings.Default.ABN_To           = txtTo.Text ?? "2";
                Properties.Settings.Default.ABN_PdfType      = (cmbPdfType != null) ? cmbPdfType.SelectedIndex.ToString() : "0";
                Properties.Settings.Default.ABN_FolderLayout = (cmbFolderLayout != null) ? cmbFolderLayout.SelectedIndex.ToString() : "0";
                Properties.Settings.Default.ABN_ChkHeader    = (ChkHeader.IsChecked == true)  ? "true" : "false";
                Properties.Settings.Default.ABN_ChkGen1      = (ChkGen1.IsChecked == true)    ? "true" : "false";
                Properties.Settings.Default.ABN_ChkGen2      = (ChkGen2.IsChecked == true)    ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL1        = (ChkL1.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL2        = (ChkL2.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL3        = (ChkL3.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL4        = (ChkL4.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL5        = (ChkL5.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkL6        = (ChkL6.IsChecked == true)      ? "true" : "false";
                Properties.Settings.Default.ABN_ChkUri       = (ChkUri.IsChecked == true)     ? "true" : "false";
                Properties.Settings.Default.ABN_ChkAud       = (ChkAud.IsChecked == true)     ? "true" : "false";
                Properties.Settings.Default.ABN_ChkPFT       = (ChkPFT.IsChecked == true)     ? "true" : "false";
                Properties.Settings.Default.ABN_ChkXRay      = (ChkXRay.IsChecked == true)    ? "true" : "false";
                Properties.Settings.Default.ABN_ChkFit       = (ChkFit.IsChecked == true)     ? "true" : "false";
                Properties.Settings.Default.Save();

                Utilities.SaveUiSettings(new Dictionary<string, string>
                {
                    { "ABN_CompName",     Properties.Settings.Default.ABN_CompName },
                    { "ABN_CompCode",     Properties.Settings.Default.ABN_CompCode },
                    { "ABN_CompNam",      Properties.Settings.Default.ABN_CompNam },
                    { "ABN_Drive",        Properties.Settings.Default.ABN_Drive },
                    { "ABN_From",         Properties.Settings.Default.ABN_From },
                    { "ABN_To",           Properties.Settings.Default.ABN_To },
                    { "ABN_PdfType",      Properties.Settings.Default.ABN_PdfType },
                    { "ABN_FolderLayout", Properties.Settings.Default.ABN_FolderLayout },
                    { "ABN_ChkHeader",    Properties.Settings.Default.ABN_ChkHeader },
                    { "ABN_ChkGen1",      Properties.Settings.Default.ABN_ChkGen1 },
                    { "ABN_ChkGen2",      Properties.Settings.Default.ABN_ChkGen2 },
                    { "ABN_ChkL1",        Properties.Settings.Default.ABN_ChkL1 },
                    { "ABN_ChkL2",        Properties.Settings.Default.ABN_ChkL2 },
                    { "ABN_ChkL3",        Properties.Settings.Default.ABN_ChkL3 },
                    { "ABN_ChkL4",        Properties.Settings.Default.ABN_ChkL4 },
                    { "ABN_ChkL5",        Properties.Settings.Default.ABN_ChkL5 },
                    { "ABN_ChkL6",        Properties.Settings.Default.ABN_ChkL6 },
                    { "ABN_ChkUri",       Properties.Settings.Default.ABN_ChkUri },
                    { "ABN_ChkAud",       Properties.Settings.Default.ABN_ChkAud },
                    { "ABN_ChkPFT",       Properties.Settings.Default.ABN_ChkPFT },
                    { "ABN_ChkXRay",      Properties.Settings.Default.ABN_ChkXRay },
                    { "ABN_ChkFit",       Properties.Settings.Default.ABN_ChkFit }
                });
            }
            catch { }
        }

    }

}

