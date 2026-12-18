using System.Windows.Controls;

using System;

using System.Windows.Input;

using System.Windows.Controls.Primitives;

using Microsoft.Reporting.WinForms;

using System.Data;

using MedicalRecord.Bussiness_Logic;

using System.ComponentModel;

using System.Windows;

using System.Data.SqlClient;

using System.Threading;



namespace MedicalRecord.Presentation.UserControls

{

    /// <summary>



    /// Interaction logic for QCManagementUserControl.xaml



    /// </summary>



    public partial class QCManagementUserControl : UserControl

    {

        MedicalMasterUserControl Objmedicalmaster;

        CategoryBO ObjcatBo = new CategoryBO();

        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();

        clsPrint objprint = new clsPrint();

        QCManageBO ObjQCBo = new QCManageBO();

        BackOfcBO ClsObjBackofc = new BackOfcBO();

        DataTable dt = new DataTable();

        DataTable DTHidden = new DataTable();

        int clickcount = 0;

        string refno, empid;

        Grid _hostcontainer;

        private SqlConnection Conn = Utilities.GetConnection();



        public QCManagementUserControl(Grid Hostcontainer)

        {

            InitializeComponent();

            _hostcontainer = Hostcontainer;

            Hidden();

            bindcombo();

            cmbCompanycode.Text = Properties.Settings.Default.CompCode;

            cmbcompname.Text = Properties.Settings.Default.CompName;

            // Restore QC settings from ui_settings.txt (fallback to Properties.Settings.Default)
            var ui = Utilities.LoadUiSettings();
            if (ui.ContainsKey("QC_CompCode") && !string.IsNullOrEmpty(ui["QC_CompCode"])) cmbCompanycode.Text = ui["QC_CompCode"];
            if (ui.ContainsKey("QC_CompName") && !string.IsNullOrEmpty(ui["QC_CompName"])) cmbcompname.Text = ui["QC_CompName"];
            if (ui.ContainsKey("QC_RefNo") && !string.IsNullOrEmpty(ui["QC_RefNo"])) txtrefno.Text = ui["QC_RefNo"];

            ChkHeader.IsChecked = (ui.ContainsKey("QC_ChkHeader") ? ui["QC_ChkHeader"] : Properties.Settings.Default.QC_ChkHeader) == "true";
            ChkFB.IsChecked     = (ui.ContainsKey("QC_ChkFB")     ? ui["QC_ChkFB"]     : Properties.Settings.Default.QC_ChkFB) == "true";
            ChkL1.IsChecked     = (ui.ContainsKey("QC_ChkL1")     ? ui["QC_ChkL1"]     : Properties.Settings.Default.QC_ChkL1) == "true";
            ChkL2.IsChecked     = (ui.ContainsKey("QC_ChkL2")     ? ui["QC_ChkL2"]     : Properties.Settings.Default.QC_ChkL2) == "true";
            ChkL3.IsChecked     = (ui.ContainsKey("QC_ChkL3")     ? ui["QC_ChkL3"]     : Properties.Settings.Default.QC_ChkL3) == "true";
            ChkL4.IsChecked     = (ui.ContainsKey("QC_ChkL4")     ? ui["QC_ChkL4"]     : Properties.Settings.Default.QC_ChkL4) == "true";
            ChkL5.IsChecked     = (ui.ContainsKey("QC_ChkL5")     ? ui["QC_ChkL5"]     : Properties.Settings.Default.QC_ChkL5) == "true";
            ChkL6.IsChecked     = (ui.ContainsKey("QC_ChkL6")     ? ui["QC_ChkL6"]     : Properties.Settings.Default.QC_ChkL6) == "true";
            ChkUri.IsChecked    = (ui.ContainsKey("QC_ChkUri")    ? ui["QC_ChkUri"]    : Properties.Settings.Default.QC_ChkUri) == "true";
            ChkAud.IsChecked    = (ui.ContainsKey("QC_ChkAud")    ? ui["QC_ChkAud"]    : Properties.Settings.Default.QC_ChkAud) == "true";
            ChkPFT.IsChecked    = (ui.ContainsKey("QC_ChkPFT")    ? ui["QC_ChkPFT"]    : Properties.Settings.Default.QC_ChkPFT) == "true";
            ChkXRay.IsChecked   = (ui.ContainsKey("QC_ChkXRay")   ? ui["QC_ChkXRay"]   : Properties.Settings.Default.QC_ChkXRay) == "true";
            ChkFit.IsChecked    = (ui.ContainsKey("QC_ChkFit")    ? ui["QC_ChkFit"]    : Properties.Settings.Default.QC_ChkFit) == "true";

            if (Conn.State == ConnectionState.Closed)

            {

                Conn.Open();

            }

        }



        private void Hidden()

        {

            try

            {

                ClsObjBackofc = new BackOfcBO();

                DTHidden = new DataTable();

                DTHidden = ClsObjBackofc.getDetBO(Properties.Settings.Default.CompCode);

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void bindcombo()

        {

            try

            {

                DataTable dt = new DataTable();

                dt = ObjOrgBO.getcombobindDetails("GetMainDetailcombobind");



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



        private void cmbCompanycode_DropDownClosed(object sender, EventArgs e)

        {

            try

            {

                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;

                Properties.Settings.Default.CompCode = cmbCompanycode.Text;

                Properties.Settings.Default.CompName = cmbcompname.Text;

                Properties.Settings.Default.Save();

                SaveQCSettings();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbcompname_DropDownClosed(object sender, EventArgs e)

        {

            try

            {

                cmbCompanycode.SelectedValue = cmbcompname.SelectedValue;

                Properties.Settings.Default.CompCode = cmbCompanycode.Text;

                Properties.Settings.Default.CompName = cmbcompname.Text;

                Properties.Settings.Default.Save();

                SaveQCSettings();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void txtrefno_KeyDown(object sender, KeyEventArgs e)

        {

            try

            {

                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)

                {

                    if (cmbCompanycode.Text.Trim() == "")

                    {

                        Utilities.Message("Please Select CompanyCode");

                        cmbCompanycode.Focus();

                        return;

                    }



                    refno = txtrefno.Text;

                    empid = "";

                    GeneralDetbind();
                    bind("GetDetailsRef");
                    btnNext.IsEnabled = true;
                    btnPrevious.IsEnabled = false;
                    clickcount = 1;
                    SetDropdownIndex(0);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void txtempno_KeyDown(object sender, KeyEventArgs e)

        {

            try

            {

                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)

                {

                    if (cmbCompanycode.Text.Trim() == "")

                    {

                        Utilities.Message("Please Select CompanyCode");

                        cmbCompanycode.Focus();

                        return;

                    }



                    empid = txtempno.Text;

                    refno = "";

                    GeneralDetbind();
                    bind("GetDetailsEmp");
                    btnNext.IsEnabled = true;
                    btnPrevious.IsEnabled = false;
                    clickcount = 1;
                    SetDropdownIndex(0);

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void bind(string Task)

        {

            try

            {

                if (empid == "")

                {

                    dt = new DataTable();

                    dt = ObjQCBo.getQCDetBO(_Calendar.DisplayDate, empid, refno, Task, cmbCompanycode.Text);



                    if (dt.Rows.Count > 0)

                    {

                        if ((bool)dt.Rows[0]["Generaldet"] == false)

                        {

                            ChkGeneraldet.IsChecked = false;

                        }

                        else

                        {

                            ChkGeneraldet.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Labrpt1"] == false)

                        {

                            ChkHeamogram.IsChecked = false;

                        }

                        else

                        {

                            ChkHeamogram.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Laprpt2"] == false)

                        {

                            ChkLipidPro.IsChecked = false;

                        }

                        else

                        {

                            ChkLipidPro.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Systemic"] == false)

                        {

                            ChkSystemic.IsChecked = false;

                        }

                        else

                        {

                            ChkSystemic.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Family"] == false)

                        {

                            ChkFamily.IsChecked = false;

                        }

                        else

                        {

                            ChkFamily.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Labrpt3"] == false)

                        {

                            ckbUrineAnalysis.IsChecked = false;

                        }

                        else

                        {

                            ckbUrineAnalysis.IsChecked = true;

                        }



                        txtcomment.Text = dt.Rows[0]["Comment"].ToString();

                        lblid.Content = dt.Rows[0]["id"].ToString();

                    }

                }



                if (refno == "")

                {

                    dt = new DataTable();

                    dt = ObjQCBo.getQCDetBO(_Calendar.DisplayDate, empid, refno, "GetDetailsRef", cmbCompanycode.Text);



                    if (dt.Rows.Count > 0)

                    {

                        if ((bool)dt.Rows[0]["Generaldet"] == false)

                        {

                            ChkGeneraldet.IsChecked = false;

                        }

                        else

                        {

                            ChkGeneraldet.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Labrpt1"] == false)

                        {

                            ChkHeamogram.IsChecked = false;

                        }

                        else

                        {

                            ChkHeamogram.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Laprpt2"] == false)

                        {

                            ChkLipidPro.IsChecked = false;

                        }

                        else

                        {

                            ChkLipidPro.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Systemic"] == false)

                        {

                            ChkSystemic.IsChecked = false;

                        }

                        else

                        {

                            ChkSystemic.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Family"] == false)

                        {

                            ChkFamily.IsChecked = false;

                        }

                        else

                        {

                            ChkFamily.IsChecked = true;

                        }



                        if ((bool)dt.Rows[0]["Labrpt3"] == false)

                        {

                            ckbUrineAnalysis.IsChecked = false;

                        }

                        else

                        {

                            ckbUrineAnalysis.IsChecked = true;

                        }



                        txtcomment.Text = dt.Rows[0]["Comment"].ToString();

                        lblid.Content = dt.Rows[0]["id"].ToString();

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        
        public static void SetReportResource(LocalReport report, string resourceName)
        {
            try
            {
                var asm = typeof(QCManagementUserControl).Assembly;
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
                var asm = typeof(QCManagementUserControl).Assembly;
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

            try
            {
                string rdlcName = resourceName;
                int lastDot = rdlcName.LastIndexOf(".rdlc", StringComparison.OrdinalIgnoreCase);
                if (lastDot > 0)
                {
                    int prevDot = rdlcName.LastIndexOf('.', lastDot - 1);
                    if (prevDot >= 0)
                        rdlcName = rdlcName.Substring(prevDot + 1);
                }

                string diskPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Presentation", "Report", rdlcName);
                if (!System.IO.File.Exists(diskPath))
                {
                    diskPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Presentation", "Report", rdlcName);
                }
                if (System.IO.File.Exists(diskPath))
                {
                    using (var fs = System.IO.File.OpenRead(diskPath))
                    {
                        report.LoadReportDefinition(fs);
                        return;
                    }
                }
            }
            catch { }

            try
            {
                report.ReportEmbeddedResource = resourceName;
            }
            catch
            {
                try
                {
                    report.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetail.rdlc";
                }
                catch { }
            }
        }

private void GeneralDetbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

             //   refno="1";

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetCatdet", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 1 && ds.Tables[0].Rows.Count > 0)

                {

                    txtempno.Text = ds.Tables[0].Rows[0]["Emp_Id"].ToString();

                    txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();

                    cmbCompanycode.Text = ds.Tables[0].Rows[0]["CompanyCode"].ToString();

                    cmbcompname.Text = ds.Tables[0].Rows[0]["CompanyName"].ToString();

                    reportViewer.Reset();

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSCategory", ds.Tables[0]));

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DsReport", ds.Tables[1]));

                    bool checkval = (ChkHeader.IsChecked == true);

                    DataSet ds1 = new DataSet();

                    ds1 = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", cmbCompanycode.Text);



                    if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)

                    {

                        reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds1.Tables[0]));

                        string company = cmbcompname.Text;

                        bool isCBRE = (company != null && company.ToUpper().Contains("CBRE"))
                            || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                        bool isSenvion = (company != null && company.ToUpper().Contains("SENVION"))
                            || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                        if (isSenvion)
                        {
                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_Senvion_F.rdlc");
                        }
                        else if (isCBRE)

                        {

                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_CBRE_F.rdlc");

                        }

                        else if (company.ToUpper().Contains("INGETEAM") || company.ToUpper().StartsWith("ABCD"))

                        {

                            SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptGenDet_Ingeteam_F.rdlc");

                        }

                        else if (company == "-" || company.StartsWith("SEL"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetailwithlogoHCL.rdlc";

                        }

                        else if (company.StartsWith("HCL") || company.StartsWith("SOD"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDet_HCL_Sodexo.rdlc";

                        }

                        else if (company.StartsWith("TIRUMALA"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDet_Tir.rdlc";

                        }

                        else if (company.Contains("MOBIS"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDet_HCL_Sodexo.rdlc";

                        }

                        else if (company.StartsWith("ZAMIL") || company.StartsWith("Zamil"))

                        {

                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGenDet_HL_Logo_Zam.rdlc";

                        }

                        else

                        {

                            // Default report if no match is found



                            reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetail.rdlc";

                        }



                        if (company.StartsWith("ZAMIL") || company.StartsWith("Zamil"))

                        {

                            ReportParameter[] paramZam = new ReportParameter[2];

                            paramZam[0] = new ReportParameter("HideZamilItems", "true");

                            paramZam[1] = new ReportParameter("HeaderHidden", (!checkval).ToString().ToLower());



                            try { reportViewer.LocalReport.SetParameters(paramZam); } catch { }

                        }

                        else

                        {

                            ReportParameter[] param = new ReportParameter[1];

                            param[0] = new ReportParameter("HeaderHidden", (!checkval).ToString().ToLower());



                            try { reportViewer.LocalReport.SetParameters(param); } catch { }

                        }



                        reportViewer.RefreshReport();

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt1", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt1", ds.Tables[0]));

                    string company = cmbcompname.Text.ToUpper();

                    bool headerCheck = (ChkHeader.IsChecked == true);

                    // Combined V, -, and BMW as they use the same report



                    bool isZigma = company.ToUpper().StartsWith("ZIG") || company.ToUpper().Contains("ZIGMA");



                    bool isABCD_L1 = company.StartsWith("ABCD");
                    bool isCBRE_L1 = company.ToUpper().Contains("CBRE");
                    bool isSenvion_L1 = company.ToUpper().Contains("SENVION")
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
                    else if (company.Contains("INGETEAM") || isABCD_L1)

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

                    else if (isZigma)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else if (company.StartsWith("V") || company.StartsWith("-") || company.StartsWith("BMW"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else if (company.StartsWith("ZAMIL") || company.StartsWith("Zamil"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else if (company.StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_SH_Logo_2.rdlc";

                    }

                    else if (company.StartsWith("POW") || company.StartsWith("SOD"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_Sodexo.rdlc";

                    }

                    else if (company.StartsWith("TIRUMALA") || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().StartsWith("TIRUMALA")))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_Tirumala.rdlc";
                        DataSet dsLab2 = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);
                        if (dsLab2 != null && dsLab2.Tables.Count > 0 && dsLab2.Tables[0].Columns.Contains("HBSAg"))
                        {
                            reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", dsLab2.Tables[0]));
                        }
                        else
                        {
                            DataTable dtFallback = new DataTable();
                            dtFallback.Columns.Add("HBSAg");
                            dtFallback.Rows.Add("");
                            reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", dtFallback));
                        }

                    }

                    else if (company.StartsWith("SEN"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else if (company.StartsWith("UNI"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_United.rdlc";

                    }

                    else if (company.StartsWith("ENVISION") || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().StartsWith("ENVISION")))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1_Envision.rdlc";

                    }

                    else if (company.StartsWith("GRE") || company.StartsWith("ENV"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo_GreenKo.rdlc";

                    }

                    else if (company.Contains("MOBIS"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabRep1_Mobis.rdlc";

                    }

                    else if (company.Contains("SAFRAN"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogoV.rdlc";

                    }

                    else

                    {

                        // Default report



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1withlogo.rdlc";

                    }



                    //bool headerCheck = (ChkHeader.IsChecked == true);

                    //if (!headerCheck)



                    //{

                    //    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1.rdlc";

                    //}



                    try
                    {
                        ReportParameter[] pHeader = new ReportParameter[1];
                        pHeader[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        reportViewer.LocalReport.SetParameters(pHeader);
                    }
                    catch { }

                    reportViewer.RefreshReport();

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);

                    bool isZigma = company.ToUpper().StartsWith("ZIG") || company.ToUpper().Contains("ZIGMA");



                    bool isABCD_L2 = company.ToUpper().StartsWith("ABCD");
                    bool isCBRE_L2 = company.ToUpper().Contains("CBRE");
                    bool isSenvion_L2 = company.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));
                    if (isSenvion_L2)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogo_Senvion.rdlc";
                    }
                    else if (isCBRE_L2)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_Logo_2.rdlc";
                    }
                    else if (company.ToUpper().Contains("INGETEAM") || isABCD_L2)

                    {

                        int age = 0;

                        int parsedAge = 0;



                        if (ds.Tables[0].Columns.Contains("Age") && int.TryParse(ds.Tables[0].Rows[0]["Age"].ToString(), out parsedAge))

                        {

                            age = parsedAge;

                        }



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Ingeteam_Above30.rdlc";

                    }

                    else if (isZigma)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Logo_Zigma.rdlc";

                    }

                    else if (company.StartsWith("V") || company.StartsWith("-"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2withlogoV.rdlc";

                    }

                    else if (company.StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_PWDLogo_2.rdlc";

                    }

                    else if (company.StartsWith("POW"))

                    {

                        // Updated to the 'PowerMech2' version as per your latest logic



                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Logo_PowerMech.rdlc";

                    }

                    else if (company.ToUpper().StartsWith("TIRUMALA") || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().StartsWith("TIRUMALA")))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_Tirumala.rdlc";

                    }

                    else if (company.StartsWith("UNI"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_United.rdlc";

                    }

                    else if (company.Contains("SAFRAN"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2_SH_Logo_2.rdlc";

                    }

                    else

                    {

                        // Default Lab Report 2



                        reportViewer.LocalReport.ReportEmbeddedResource = headerCheck ? "MedicalRecord.Presentation.Report.RptLabReport2withlogo.rdlc" : "MedicalRecord.Presentation.Report.RptLabReport2.rdlc";

                    }



                    //if (!isZigma && !headerCheck)



                    //{

                    //    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2.rdlc";

                    //}



                    string bs = "false", lip = "false", lft = "false";
                    if (DTHidden == null || DTHidden.Rows.Count == 0)
                    {
                        try { DTHidden = ClsObjBackofc.getDetBO(cmbCompanycode.Text); } catch { }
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

                    try
                    {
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
                    }
                    catch (Exception ex)
                    {
                        Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt3", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt3", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && (company.Contains("HCL") || company.Contains("POWER MECH")))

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt4", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt4", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && (company.Contains("HCL") || company.Contains("POWER MECH")))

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt5", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt5", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && (company.Contains("HCL") || company.Contains("POWER MECH")))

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt6", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt6", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (headerCheck && (company.Contains("HCL") || company.Contains("POWER MECH")))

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

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Drugbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptDrugScreening.rdlc";// Path of the rdlc file



                    reportViewer.RefreshReport();

                }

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    bool isABCD_US = company.ToUpper().StartsWith("ABCD");
                    bool isCBRE_US = (company != null && company.ToUpper().Contains("CBRE"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                    bool isSenvion_US = (company != null && company.ToUpper().Contains("SENVION"))
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));
                    if (isSenvion_US)
                    {
                        SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptUrine_Senvion.rdlc");
                        ReportParameter[] paramUrine = new ReportParameter[1];
                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }
                    }
                    else if (isCBRE_US)
                    {
                        SetReportResource(reportViewer.LocalReport, "MedicalRecord.Presentation.Report.RptUrineStool_CBRE.rdlc");
                        ReportParameter[] paramUrine = new ReportParameter[1];
                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }
                    }
                    else if (company.ToUpper().Contains("INGETEAM") || isABCD_US)

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrine_Ingeteam.rdlc";

                        ReportParameter[] paramUrine = new ReportParameter[1];

                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }

                    }

                    else if (company.Contains("SAFRAN"))//|| company.StartsWith("SOD")

                    {

                        // Updated to the PowerMech version as per your active code

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_1.rdlc";

                        ReportParameter[] paramUrine = new ReportParameter[1];

                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }

                    }

                    else if (company.StartsWith("SEN"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";

                    }

                    else if (company.StartsWith("POWER MECH"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool_SH_Logo_2.rdlc";

                        ReportParameter[] paramUrine = new ReportParameter[1];

                        paramUrine[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(paramUrine); } catch { }

                    }

                    else if (company.StartsWith("SODEXO") || company.StartsWith("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";

                    }

                    else

                    {

                        // This handles both "-" and the general default case

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptUrineStool.rdlc";

                    }


                    Utilities.SetHeaderHiddenIfSupported(reportViewer, headerCheck);

                    reportViewer.RefreshReport();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Chemicalbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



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

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void XrayRepbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    bool headerCheck = (ChkHeader.IsChecked == true);

                    string company = cmbcompname.Text.ToUpper();



                    if (company.Contains("INGETEAM") || company.ToUpper().StartsWith("ABCD") || company.Contains("CBRE"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptXRay_SH_Logo_1.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptXRaywithlogo.rdlc";

                    }



                    bool hideHeader = !headerCheck || company.StartsWith("ENV") || company.StartsWith("TIRUMALA") || company.StartsWith("UNITED BREWERIES - ARANVOYAL");

                    ReportParameter[] xrayParam = new ReportParameter[1];

                    xrayParam[0] = new ReportParameter("HeaderHidden", hideHeader.ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(xrayParam); } catch { }



                    reportViewer.RefreshReport();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void FitnessRepbind()

        {

            try

            {

                reportViewer.Reset();

                DataSet ds = new DataSet();

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetLabrpt2", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Clear();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptFitness_withlogo.rdlc";

                    ReportParameter[] fitParam = new ReportParameter[1];

                    fitParam[0] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(fitParam); } catch { }



                    reportViewer.RefreshReport();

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetAudioReport", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    if (ds.Tables[0].Rows[0]["Audio"].ToString() == "-") return;

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSAudiogram", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (company.StartsWith("POW") || company.Contains("HCL") || company.ToUpper().StartsWith("ABCD") || company.ToUpper().Contains("CBRE"))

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

                    //imagename = 0;

                    //DataTable dt = new DataTable();

                    //SqlCommand cmd = new SqlCommand("select distinct aud_img_num from tbl_PersonalDetails where Emp_id='" + txtempno.Text + "' and Ref_No='" + refno + "' and CompanyCode='" + cmbCompanycode.Text + "' order by aud_img_num", Conn);

                    //SqlDataReader myReader = cmd.ExecuteReader();

                    //dt.Load(myReader);

                    SqlCommand cda = new SqlCommand("select distinct aud_img_num,Audio from tbl_PersonalDetails where Emp_id='" + txtempno.Text + "'  and CompanyCode='" + cmbCompanycode.Text + "' order by aud_img_num", Conn);

                    cda.ExecuteNonQuery();

                    SqlDataReader dra = cda.ExecuteReader();

                    //dr.Read();



                    while (dra.Read())

                    {

                        if (dra["Audio"].ToString() == "-") return;

                        string augimgnum = dra[0].ToString();



                        if (dra[0].ToString() == "")

                        {

                            SqlCommand cdb = new SqlCommand("update tbl_PersonalDetails set aud_img_num='" + imagename + "' where Emp_id='" + txtempno.Text + "'  and CompanyCode='" + cmbCompanycode.Text + "'", Conn);

                            cdb.ExecuteNonQuery();

                        }

                        else

                        {

                            imagename = dra[0].ToString();

                        }

                    }



                        ReportParameter[] audParams = new ReportParameter[2];

                        audParams[0] = new ReportParameter("Imagepath", "file:\\" + AppDomain.CurrentDomain.BaseDirectory + "Images\\" + imagename + ".jpg");

                        audParams[1] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                        try { reportViewer.LocalReport.SetParameters(audParams); } catch { }

                        reportViewer.RefreshReport();

                    //}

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetPFTReport", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSPFT", ds.Tables[0]));

                    string company = cmbcompname.Text;

                    bool headerCheck = (ChkHeader.IsChecked == true);



                    if (company.ToUpper().Contains("INGETEAM") || company.ToUpper().StartsWith("ABCD") || company.ToUpper().Contains("CBRE") || company.StartsWith("POW") || company.Contains("HCL"))

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptPFT_SH_Logo_1.rdlc";

                    }

                    else

                    {

                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptPFTwithlogo.rdlc";

                    }



                    reportViewer.LocalReport.EnableExternalImages = true;

                    Random rd = new Random();

                    string imagename = rd.Next(1, 500).ToString();

                    //imagename = 0;

                    //DataTable dt = new DataTable();

                    //SqlCommand cmd = new SqlCommand("select distinct aud_img_num from tbl_PersonalDetails where Emp_id='" + txtempno.Text + "' and Ref_No='" + refno + "' and CompanyCode='" + cmbCompanycode.Text + "' order by aud_img_num", Conn);

                    //SqlDataReader myReader = cmd.ExecuteReader();

                    //dt.Load(myReader);



                    if (Conn.State == ConnectionState.Closed)

                    {

                        Conn.Open();

                    }



                    SqlCommand cda = new SqlCommand("select distinct pft_img_num,PFT from tbl_PersonalDetails where Emp_id='" + txtempno.Text + "'  and CompanyCode='" + cmbCompanycode.Text + "' order by pft_img_num", Conn);

                    cda.ExecuteNonQuery();

                    SqlDataReader dra = cda.ExecuteReader();

                    //dr.Read();



                    while (dra.Read())

                    {

                        if (dra["pft"].ToString() == "-") return;

                        string augimgnum = dra[0].ToString();



                        if (dra[0].ToString() == "")

                        {

                            SqlCommand cdb = new SqlCommand("update tbl_PersonalDetails set pft_img_num='" + imagename + "' where Emp_id='" + txtempno.Text + "'  and CompanyCode='" + cmbCompanycode.Text + "'", Conn);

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



                //    string filepath = AppDomain.CurrentDomain.BaseDirectory + @"PFT\" + imagename + ".jpg";

                //a: if (!System.IO.File.Exists(filepath))



                //    {

                //        // ReportParameter parameter = new ReportParameter("Imagepath", "file:\\" + AppDomain.CurrentDomain.BaseDirectory + "Images\\kumaran3330001.jpg");

                //        imagename = rd.Next(1, 500).ToString();

                //        goto a;

                //    }



                //    else



                //    {

                    ReportParameter[] pftParams = new ReportParameter[2];

                    pftParams[0] = new ReportParameter("Imagepath", "file:\\" + AppDomain.CurrentDomain.BaseDirectory + "PFT\\" + imagename + ".jpg");

                    pftParams[1] = new ReportParameter("HeaderHidden", (!headerCheck).ToString().ToLower());

                    try { reportViewer.LocalReport.SetParameters(pftParams); } catch { }



                    reportViewer.RefreshReport();

                //    }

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

                ds = ObjcatBo.getCatDetBO(_Calendar.DisplayDate, empid, refno, "GetSysReport", cmbCompanycode.Text);



                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {

                    ReportDataSource reportDataSource = new ReportDataSource();

                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds.Tables[0]));

                    string company = cmbcompname.Text;
                    bool checkval = (ChkHeader.IsChecked == true);
                    bool isCBRE_Sys = company.ToUpper().Contains("CBRE")
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("CBRE"));
                    bool isSenvion_Sys = company.ToUpper().Contains("SENVION")
                        || (!string.IsNullOrEmpty(cmbCompanycode.Text) && cmbCompanycode.Text.ToUpper().Contains("SENVION"));

                    if (isSenvion_Sys)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_Senvion.rdlc";
                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!checkval).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }
                    }
                    else if (isCBRE_Sys)
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSysRep_CBRE.rdlc";
                        ReportParameter[] param = new ReportParameter[1];
                        param[0] = new ReportParameter("HeaderHidden", (!checkval).ToString().ToLower());
                        try { reportViewer.LocalReport.SetParameters(param); } catch { }
                    }
                    else
                    {
                        reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";// Path of the rdlc file
                    }

                    reportViewer.RefreshReport();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnNext_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                SaveQCSettings();

                if (cmbCompanycode.Text.Trim() == "")

                {

                    Utilities.Message("Please Select CompanyCode");

                    cmbCompanycode.Focus();

                    return;

                }



                btnPrevious.IsEnabled = true;

                clickcount = clickcount + 1;

                //if (clickcount == 2)



                //{

                //    if (cmbCompanycode.Text.Trim() == "")



                //    {

                //        Utilities.Message("Please Select CompanyCode");

                //        cmbCompanycode.Focus();

                //        return;

                //    }



                //    SystemicDetbind();

                //}



                if (clickcount == 2)
                {
                    //XrayRepbind();
                    Lab1Detbind();
                    SetDropdownIndex(1);
                }

                if (clickcount == 3)
                {
                    if (DTHidden.Rows.Count > 0)
                        if (!(bool)DTHidden.Rows[0]["LipPro"])
                        {
                            Lab3Detbind();
                            clickcount = 4;
                            SetDropdownIndex(3);
                            return;
                        }

                    Lab2Detbind();
                    SetDropdownIndex(2);
                }

                if (clickcount == 4)
                {
                    Lab3Detbind();
                    SetDropdownIndex(3);
                }

                if (clickcount == 5)
                {
                    Lab4Detbind();
                    SetDropdownIndex(4);
                }

                if (clickcount == 6)
                {
                    Lab5Detbind();
                    SetDropdownIndex(5);
                }

                if (clickcount == 7)
                {
                    Lab6Detbind();
                    SetDropdownIndex(6);
                }

                if (clickcount == 8)
                {
                    AudiogramDetbind();
                    SetDropdownIndex(7);
                }

                if (clickcount == 9)
                {
                    PFTDetbind();
                    SetDropdownIndex(8);
                }

                if (clickcount == 10)
                {
                    UrineStoolbind();
                    SetDropdownIndex(9);
                }

                if (clickcount == 11)
                {
                    XrayRepbind();
                    SetDropdownIndex(10);
                }

                if (clickcount == 12)
                {
                    Chemicalbind();
                    SetDropdownIndex(11);
                }

                if (clickcount == 13)
                {
                    Drugbind();
                    SetDropdownIndex(12);
                }

                if (clickcount == 14)
                {
                    FitnessRepbind();
                    SetDropdownIndex(13);
                    btnNext.IsEnabled = false;
                    btnPrevious.IsEnabled = true;
                    return;
                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnPrevious_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                if (cmbCompanycode.Text.Trim() == "")

                {

                    Utilities.Message("Please Select CompanyCode");

                    cmbCompanycode.Focus();

                    return;

                }



                clickcount = clickcount - 1;



                if (clickcount == 1)
                {
                    GeneralDetbind();
                    btnNext.IsEnabled = true;
                    btnPrevious.IsEnabled = false;
                    SetDropdownIndex(0);
                    return;
                }

                if (clickcount == 2)
                {
                    Lab1Detbind();
                    SetDropdownIndex(1);
                }

                if (clickcount == 3)
                {
                    if (DTHidden.Rows.Count > 0)
                        if (!(bool)DTHidden.Rows[0]["LipPro"])
                        {
                            clickcount = 2;
                            Lab1Detbind();
                            SetDropdownIndex(1);
                            return;
                        }

                    Lab2Detbind();
                    SetDropdownIndex(2);
                }

                if (clickcount == 4)
                {
                    Lab3Detbind();
                    SetDropdownIndex(3);
                }

                if (clickcount == 5)
                {
                    Lab4Detbind();
                    SetDropdownIndex(4);
                }

                if (clickcount == 6)
                {
                    Lab5Detbind();
                    SetDropdownIndex(5);
                }

                if (clickcount == 7)
                {
                    Lab6Detbind();
                    SetDropdownIndex(6);
                }

                if (clickcount == 8)
                {
                    AudiogramDetbind();
                    SetDropdownIndex(7);
                }

                if (clickcount == 9)
                {
                    PFTDetbind();
                    SetDropdownIndex(8);
                }

                if (clickcount == 10)
                {
                    UrineStoolbind();
                    SetDropdownIndex(9);
                }

                if (clickcount == 11)
                {
                    XrayRepbind();
                    SetDropdownIndex(10);
                }

                if (clickcount == 12)
                {
                    Chemicalbind();
                    SetDropdownIndex(11);
                }

                if (clickcount == 13)
                {
                    Drugbind();
                    SetDropdownIndex(12);
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #region Quick Report Navigation

        private bool isNavigating = false;

        private void SetDropdownIndex(int index)
        {
            if (isNavigating || cmbQCReportSelect == null) return;
            try
            {
                isNavigating = true;
                if (cmbQCReportSelect.SelectedIndex != index)
                {
                    cmbQCReportSelect.SelectedIndex = index;
                }
            }
            catch { }
            finally
            {
                isNavigating = false;
            }
        }

        private void NavigateToReportByIndex(int index)
        {
            if (isNavigating || !this.IsLoaded) return;
            try
            {
                isNavigating = true;

                if (string.IsNullOrEmpty(cmbCompanycode.Text.Trim()))
                {
                    Utilities.Message("Please Select CompanyCode");
                    cmbCompanycode.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(empid) && string.IsNullOrEmpty(refno))
                {
                    Utilities.Message("Please enter Emp No or Ref No first.");
                    return;
                }

                if (cmbQCReportSelect != null && cmbQCReportSelect.SelectedIndex != index)
                {
                    cmbQCReportSelect.SelectedIndex = index;
                }

                clickcount = index + 1;
                btnPrevious.IsEnabled = (clickcount > 1);
                btnNext.IsEnabled = (clickcount < 14);

                switch (index)
                {
                    case 0: // GENERAL DETAILS
                        GeneralDetbind();
                        break;
                    case 1: // LAB REPORT 1
                        Lab1Detbind();
                        break;
                    case 2: // LAB REPORT 2
                        Lab2Detbind();
                        break;
                    case 3: // LAB REPORT 3
                        Lab3Detbind();
                        break;
                    case 4: // LAB REPORT 4
                        Lab4Detbind();
                        break;
                    case 5: // LAB REPORT 5
                        Lab5Detbind();
                        break;
                    case 6: // LAB REPORT 6
                        Lab6Detbind();
                        break;
                    case 7: // AUDIOMETRY
                        AudiogramDetbind();
                        break;
                    case 8: // SPIROMETRY (PFT)
                        PFTDetbind();
                        break;
                    case 9: // URINE & STOOL
                        UrineStoolbind();
                        break;
                    case 10: // CHEST X-RAY PA
                        XrayRepbind();
                        break;
                    case 11: // CHEMICAL (FORM 32)
                        Chemicalbind();
                        break;
                    case 12: // DRUG SCREENING
                        Drugbind();
                        break;
                    case 13: // MEDICAL FITNESS
                        FitnessRepbind();
                        break;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            finally
            {
                isNavigating = false;
            }
        }

        private void cmbQCReportSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isNavigating || !this.IsLoaded || cmbQCReportSelect == null || cmbQCReportSelect.SelectedIndex < 0) return;
            if (string.IsNullOrEmpty(cmbCompanycode.Text.Trim()) || (string.IsNullOrEmpty(empid) && string.IsNullOrEmpty(refno)))
            {
                return;
            }
            NavigateToReportByIndex(cmbQCReportSelect.SelectedIndex);
        }

        private void btnQCViewReport_Click(object sender, RoutedEventArgs e)
        {
            if (cmbQCReportSelect != null && cmbQCReportSelect.SelectedIndex >= 0)
            {
                NavigateToReportByIndex(cmbQCReportSelect.SelectedIndex);
            }
            else
            {
                NavigateToReportByIndex(0);
            }
        }

        private void btnQuickGen_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(0); }
        private void btnQuickL1_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(1); }
        private void btnQuickL2_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(2); }
        private void btnQuickL3_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(3); }
        private void btnQuickL4_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(4); }
        private void btnQuickL5_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(5); }
        private void btnQuickL6_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(6); }
        private void btnQuickAudio_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(7); }
        private void btnQuickPFT_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(8); }
        private void btnQuickUrine_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(9); }
        private void btnQuickXRay_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(10); }
        private void btnQuickChem_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(11); }
        private void btnQuickDrug_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(12); }
        private void btnQuickFit_Click(object sender, RoutedEventArgs e) { NavigateToReportByIndex(13); }

        #endregion



        private void ChkHeader_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                if (clickcount == 1)

                {

                    GeneralDetbind();

                }

                else if (clickcount == 2)

                {

                    Lab1Detbind();

                }

                else if (clickcount == 3)

                {

                    Lab2Detbind();

                }

                else if (clickcount == 4)

                {

                    Lab3Detbind();

                }

                else if (clickcount == 5)

                {

                    Lab4Detbind();

                }

                else if (clickcount == 6)

                {

                    Lab5Detbind();

                }

                else if (clickcount == 7)

                {

                    Lab6Detbind();

                }

                else if (clickcount == 8)

                {

                    AudiogramDetbind();

                }

                else if (clickcount == 9)

                {

                    PFTDetbind();

                }

                else if (clickcount == 10)

                {

                    UrineStoolbind();

                }

                else if (clickcount == 11)

                {

                    XrayRepbind();

                }

                else if (clickcount == 12)

                {

                    Chemicalbind();

                }

                else if (clickcount == 13)

                {

                    Drugbind();

                }

                else if (clickcount == 14)

                {

                    FitnessRepbind();

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

            SaveQCSettings();

        }



        private void btnsave_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                if (ChkGeneraldet.IsChecked == false && ChkFamily.IsChecked == false && ChkSystemic.IsChecked == false && ChkHeamogram.IsChecked == false && ChkLipidPro.IsChecked == false && ckbUrineAnalysis.IsChecked == false && ckbnoerror.IsChecked == false)

                {

                    Utilities.Message("Please Select the error form");

                    return;

                }



                if (txtcomment.Text.Trim() == "")

                {

                    Utilities.Message("Please Enter Comment");

                    txtcomment.Focus();

                    return;

                }



                bool result = false;

                bool Generaldet = false;

                bool Family = false;

                bool Systemic = false;

                bool Heamogram = false;

                bool LipidPro = false;

                bool Urinie = false;

                bool status = false;



                if (ChkGeneraldet.IsChecked == true) { Generaldet = true; } else { Generaldet = false; }



                if (ChkFamily.IsChecked == true) { Family = true; } else { Family = false; }



                if (ChkSystemic.IsChecked == true) { Systemic = true; } else { Systemic = false; }



                if (ChkHeamogram.IsChecked == true) { Heamogram = true; } else { Heamogram = false; }



                if (ChkLipidPro.IsChecked == true) { LipidPro = true; } else { LipidPro = false; }



                if (ckbUrineAnalysis.IsChecked == true) { Urinie = true; } else { Urinie = false; }



                if (ckbnoerror.IsChecked == true) { status = true; } else { status = false; }



                if (lblid.Content.ToString() == "0")

                {

                    ObjQCBo = new QCManageBO();

                    result = ObjQCBo.Savedetails(cmbCompanycode.Text, txtrefno.Text, txtempno.Text, _Calendar.DisplayDate, Generaldet, Heamogram, LipidPro, Systemic, Family, txtcomment.Text, Urinie, status);

                }

                else

                {

                    ObjQCBo = new QCManageBO();

                    result = ObjQCBo.Updatedetails(int.Parse(lblid.Content.ToString()), cmbCompanycode.Text, txtrefno.Text, txtempno.Text, _Calendar.DisplayDate, Generaldet, Heamogram, LipidPro, Systemic, Family, txtcomment.Text, Urinie, status);

                }



                if (result)

                {

                    Utilities.Message("Saved Successfully");

                    ChkFamily.IsChecked = false;

                    ChkGeneraldet.IsChecked = false;

                    ChkHeamogram.IsChecked = false;

                    ChkSystemic.IsChecked = false;

                    ChkLipidPro.IsChecked = false;

                    ckbUrineAnalysis.IsChecked = false;

                    reportViewer.Reset();

                    reportViewer.LocalReport.DataSources.Clear();

                    lblid.Content = "0";

                    txtempno.Text = "";

                    txtrefno.Text = "";

                    refno = "";

                    empid = "";

                    cmbCompanycode.Text = "";

                    cmbcompname.Text = "";

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbCompanycode_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)

        {

            try

            {

                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cmbcompname_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)

        {

            try

            {

                cmbCompanycode.SelectedValue = cmbcompname.SelectedValue;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ckbnoerror_Checked(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                ChkGeneraldet.IsChecked = false;

                ChkFamily.IsChecked = false;

                ChkSystemic.IsChecked = false;

                ChkHeamogram.IsChecked = false;

                ChkLipidPro.IsChecked = false;

                ckbUrineAnalysis.IsChecked = false;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ckbnoerror_Unchecked(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

            }

            catch (Exception ex)

            {

            }

        }



        private void btncorrection_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                Objmedicalmaster = new MedicalMasterUserControl();

                _hostcontainer.Children.Clear();

                _hostcontainer.Children.Add(Objmedicalmaster);

                Objmedicalmaster.txtrefno.Text = refno;

                _hostcontainer.Children[0].SetValue(WidthProperty, _hostcontainer.Width);

                _hostcontainer.Children[0].SetValue(HeightProperty, _hostcontainer.Height);

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void cprint()

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                clickcount = 8;

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btncprint_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                cprint();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnprint_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btn4print_Click(object sender, System.Windows.RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                //SystemicDetbind();

                //objprint = new clsPrint();

                //objprint.Export(reportViewer.LocalReport);

                //objprint.Print();

                //objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                PFTDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void Btn2345_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                PFTDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                //XrayRepbind();

                //objprint = new clsPrint();

                //objprint.Export(reportViewer.LocalReport);

                //objprint.Print();

                //objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnPrinLab2_Click(object sender, RoutedEventArgs e)

        {

            GeneralDetbind();

            objprint = new clsPrint();

            objprint.Export(reportViewer.LocalReport);

            objprint.Print();

            objprint.Dispose();

            Lab1Detbind();

            objprint = new clsPrint();

            objprint.Export(reportViewer.LocalReport);

            objprint.Print();

            objprint.Dispose();

            Lab2Detbind();

            objprint = new clsPrint();

            objprint.Export(reportViewer.LocalReport);

            objprint.Print();

            objprint.Dispose();

            UrineStoolbind();

            objprint = new clsPrint();

            objprint.Export(reportViewer.LocalReport);

            objprint.Print();

            objprint.Dispose();

            AudiogramDetbind();

            objprint = new clsPrint();

            objprint.Export(reportViewer.LocalReport);

            objprint.Print();

            objprint.Dispose();

        }



        private void btn6print_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                Drugbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnChemPrint_Click(object sender, RoutedEventArgs e)

        {

            Chemicalbind();

            //try



            //{

            //    objprint = new clsPrint();

            //    objprint.Export(reportViewer.LocalReport);

            //    objprint.Print();

            //    objprint.Dispose();

            //}



            //catch (Exception ex)



            //{

            //    Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            //}

        }



        private void button1_Click(object sender, RoutedEventArgs e)

        {

            //if (Conn.State == ConnectionState.Closed)



            //{

            //    Conn.Open();

            //}



            int PG = 0;



            try

            {

                //SqlCommand cda = new SqlCommand("select Emp_id,department,ref_no from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' and Department!='HK' and Department!='H K' and Department!='H.K' and Department!='HOUSE KEEPING' and Department not like '%SECURITY%' and Department not like '%PANTRY%' and Department not like '%CANTEEN%' and Department not like '%CATER%'  and Department not like '%COFFEE%'  and Department not like '%GARDEN%' and Department !='HK SUPERVISOR' AND EMP_ID NOT LIKE 'RELYON%'  AND EMP_ID NOT LIKE 'NEEM%'  AND EMP_ID NOT LIKE '50%' order by EMP_ID", Conn);

                SqlCommand cda = new SqlCommand("select Emp_id,department,ref_no from tbl_EmployeeMaster where CompanyCode='" + cmbCompanycode.Text + "' and Department!='HK' and Department!='H K' and Department!='H.K' and Department!='HOUSE KEEPING' and Department not like '%SECURITY%' and Department not like '%PANTRY%' and Department not like '%CANTEEN%' and Department not like '%CATER%'  and Department not like '%COFFEE%'  and Department not like '%GARDEN%' and Department !='HK SUPERVISOR' and Department !='DRIVER' and Department !='OFFICE BOY' AND (EMP_ID  LIKE 'SG%' OR EMP_ID  LIKE 'VISHNU%' OR EMP_ID  LIKE 'YASH%' ) order by EMP_ID", Conn);

                cda.ExecuteNonQuery();

                SqlDataReader dra = cda.ExecuteReader();

                //dr.Read();



                while (dra.Read())

                {

                    if (dra[0].ToString() != "")

                    {

                        //MessageBox.Show(dra[0].ToString() + " 10000");

                        //if (PG > 101)



                        //{

                            empid = "";

                            refno = dra[2].ToString();

                            Chemicalbind();

                            objprint = new clsPrint();

                            objprint.Export(reportViewer.LocalReport);

                            objprint.Print();

                            objprint.Dispose();

                            Thread.Sleep(2000);

                        //}



                            if (PG == 50 || PG == 100 || PG == 150 || PG == 200 || PG == 250 || PG == 300 || PG == 350 || PG == 400 || PG == 450 || PG == 500 || PG == 550 || PG == 600 || PG == 650 || PG == 700 || PG == 750 || PG == 800 || PG == 850 || PG == 900)

                        {

                            MessageBox.Show(PG.ToString());

                        }



                        PG++;

                    }

                }

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button2_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void btnPrintUrine_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                UrineStoolbind();

                //objprint = new clsPrint();

                //objprint.Export(reportViewer.LocalReport);

                //objprint.Print();

                //objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button3_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                PFTDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button4_Click(object sender, RoutedEventArgs e)

        {

            SaveQCSettings();

            if (ChkFB.IsChecked==true) PrintReport(GeneralDetbind);

            if (ChkL1.IsChecked==true) PrintReport(Lab1Detbind);

            if (ChkL2.IsChecked==true) PrintReport(Lab2Detbind);

            if (ChkL3.IsChecked==true) PrintReport(Lab3Detbind);

            if (ChkL4.IsChecked==true) PrintReport(Lab4Detbind);

            if (ChkL5.IsChecked==true) PrintReport(Lab5Detbind);

            if (ChkL6.IsChecked==true) PrintReport(Lab6Detbind);

            if (ChkUri.IsChecked==true) PrintReport(UrineStoolbind);

            if (ChkAud.IsChecked==true) PrintReport(AudiogramDetbind);

            if (ChkPFT.IsChecked==true) PrintReport(PFTDetbind);

            if (ChkXRay.IsChecked==true) PrintReport(XrayRepbind);

            if (ChkFit.IsChecked==true) PrintReport(FitnessRepbind);

        }



        void PrintReport(Action bindMethod)

        {

            bindMethod(); // Call the specific bind method (e.g., Lab1Detbind)



            using (clsPrint objprint = new clsPrint())

            {

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

            } // .Dispose() is called automatically here by 'using'

        }



        private void FB12X_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                XrayRepbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button5_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void BTN7_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab2Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                PFTDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                XrayRepbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                FitnessRepbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void button6_Click(object sender, RoutedEventArgs e)

        {

            try

            {

                GeneralDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                Lab1Detbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                UrineStoolbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                AudiogramDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                PFTDetbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                XrayRepbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

                FitnessRepbind();

                objprint = new clsPrint();

                objprint.Export(reportViewer.LocalReport);

                objprint.Print();

                objprint.Dispose();

            }

            catch (Exception ex)

            {

                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }



        private void ChkSelectAll_Checked(object sender, RoutedEventArgs e)

        {

            ChkFB.IsChecked = true;

            ChkL1.IsChecked = true;

            ChkL2.IsChecked = true;

            ChkL3.IsChecked = true;

            ChkL4.IsChecked = true;

            ChkL5.IsChecked = true;

            ChkL6.IsChecked = true;

            ChkUri.IsChecked = true;

            ChkAud.IsChecked = true;

            ChkPFT.IsChecked = true;

            ChkXRay.IsChecked = true;

            ChkFit.IsChecked = true;

            SaveQCSettings();

        }



        private void ChkSelectAll_Unchecked(object sender, RoutedEventArgs e)

        {

            ChkFB.IsChecked = false;

            ChkL1.IsChecked = false;

            ChkL2.IsChecked = false;

            ChkL3.IsChecked = false;

            ChkL4.IsChecked = false;

            ChkL5.IsChecked = false;

            ChkL6.IsChecked = false;

            ChkUri.IsChecked = false;

            ChkAud.IsChecked = false;

            ChkPFT.IsChecked = false;

            ChkXRay.IsChecked = false;

            ChkFit.IsChecked = false;

            SaveQCSettings();

        }

        private void SaveQCSettings()
        {
            Properties.Settings.Default.QC_ChkHeader = (ChkHeader.IsChecked == true) ? "true" : "false";
            Properties.Settings.Default.QC_ChkFB     = (ChkFB.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL1     = (ChkL1.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL2     = (ChkL2.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL3     = (ChkL3.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL4     = (ChkL4.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL5     = (ChkL5.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkL6     = (ChkL6.IsChecked == true)     ? "true" : "false";
            Properties.Settings.Default.QC_ChkUri    = (ChkUri.IsChecked == true)    ? "true" : "false";
            Properties.Settings.Default.QC_ChkAud    = (ChkAud.IsChecked == true)    ? "true" : "false";
            Properties.Settings.Default.QC_ChkPFT    = (ChkPFT.IsChecked == true)    ? "true" : "false";
            Properties.Settings.Default.QC_ChkXRay   = (ChkXRay.IsChecked == true)   ? "true" : "false";
            Properties.Settings.Default.QC_ChkFit    = (ChkFit.IsChecked == true)    ? "true" : "false";
            Properties.Settings.Default.Save();

            Utilities.SaveUiSettings(new System.Collections.Generic.Dictionary<string, string>
            {
                { "QC_CompCode", cmbCompanycode.Text ?? "" },
                { "QC_CompName", cmbcompname.Text ?? "" },
                { "QC_RefNo",    txtrefno.Text ?? "" },
                { "QC_ChkHeader", Properties.Settings.Default.QC_ChkHeader },
                { "QC_ChkFB",     Properties.Settings.Default.QC_ChkFB },
                { "QC_ChkL1",     Properties.Settings.Default.QC_ChkL1 },
                { "QC_ChkL2",     Properties.Settings.Default.QC_ChkL2 },
                { "QC_ChkL3",     Properties.Settings.Default.QC_ChkL3 },
                { "QC_ChkL4",     Properties.Settings.Default.QC_ChkL4 },
                { "QC_ChkL5",     Properties.Settings.Default.QC_ChkL5 },
                { "QC_ChkL6",     Properties.Settings.Default.QC_ChkL6 },
                { "QC_ChkUri",    Properties.Settings.Default.QC_ChkUri },
                { "QC_ChkAud",    Properties.Settings.Default.QC_ChkAud },
                { "QC_ChkPFT",    Properties.Settings.Default.QC_ChkPFT },
                { "QC_ChkXRay",   Properties.Settings.Default.QC_ChkXRay },
                { "QC_ChkFit",    Properties.Settings.Default.QC_ChkFit }
            });
        }

    }

}

