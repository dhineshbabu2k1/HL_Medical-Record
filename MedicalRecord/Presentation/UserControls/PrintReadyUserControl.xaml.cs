using System.Windows.Controls;
using System.Data;
using MedicalRecord.Bussiness_Logic;
using System;
using Microsoft.Reporting.WinForms;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for PrintReadyUserControl.xaml
    /// </summary>
    public partial class PrintReadyUserControl : UserControl
    {
        #region declaration

        MedicalMasterUserControl Objmedicalmaster;

        QCManageBO ObjQCBo = new QCManageBO();
        CategoryBO ObjcatBo = new CategoryBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        CorrectionManagementBO ObjCorrMag = new CorrectionManagementBO();
        clsPrint objprint = new clsPrint();
        BackOfcBO ClsObjBackofc = new BackOfcBO();

        DataTable dt = new DataTable();
        DataTable DTHidden = new DataTable();
        DataTable CheckedQcTab;
        string compcode, compname;
        DateTime yeardt;

        int clickcount = 0;
        string refno, empid;

        #endregion

        Grid _hostcontainer;
        public PrintReadyUserControl(Grid Hostcontainer)
        {
            InitializeComponent();
            _hostcontainer = Hostcontainer;
            Hidden();
            bindQCDetails();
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

        private void bindQCDetails()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjQCBo.GetQCDetailsPrintBO(dpdate.SelectedDate.Value);
                if (dt.Rows.Count > 0)
                {
                    LstPRdetails.ItemsSource = "";
                    LstPRdetails.ItemsSource = dt.DefaultView;
                }
                else
                {
                    LstPRdetails.ItemsSource = "";
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnkotno_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;              
                DataTable dt = new DataTable();
                dt = ObjCorrMag.GetPRDetails(btn.Uid);

                if (dt.Rows.Count > 0)
                {
                    yeardt = DateTime.Parse(dt.Rows[0]["Year"].ToString());
                    compcode=dt.Rows[0]["Compcode"].ToString();
                    refno = dt.Rows[0]["Refno"].ToString();
                    empid = "";
                    GeneralDetbind();
                    btnNext.IsEnabled = true;
                    btnPrevious.IsEnabled = false;
                    clickcount = 1;
                    ObjQCBo.UpdateQcPrintStatus(int.Parse(btn.Uid.ToString()));  
                    bindQCDetails();
                }
                // CheckedFunction                      
               // GetEmployeeDetails(dt.Rows[0]["Refno"].ToString(), DateTime.Parse(dt.Rows[0]["Year"].ToString()), dt.Rows[0]["Compcode"].ToString());              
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
                btnPrevious.IsEnabled = true;
                clickcount = clickcount + 1;
                if (clickcount == 2)
                {                   
                    Lab1Detbind();
                }
                if (clickcount == 3)
                {
                    if (DTHidden.Rows.Count > 0)
                        if (!(bool)DTHidden.Rows[0]["LipPro"])
                        {                         
                            SystemicDetbind();
                            btnNext.IsEnabled = false;
                           // btnPrevious.IsEnabled = true;
                            return;
                        }
                    Lab2Detbind();
                }
                if (clickcount == 4)
                {                   
                    SystemicDetbind();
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
                clickcount = clickcount - 1;
                if (clickcount == 1)
                {                   
                    GeneralDetbind();
                    btnNext.IsEnabled = true;
                    btnPrevious.IsEnabled = false;
                    return;
                }
                if (clickcount == 2)
                {                    
                    Lab1Detbind();
                }
                if (clickcount == 3)
                {
                    if (DTHidden.Rows.Count > 0)
                        if (!(bool)DTHidden.Rows[0]["LipPro"])
                        {                           
                            return;
                        }
                    Lab2Detbind();
                }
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
                clickcount = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void dpdate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjQCBo.GetQCDetailsPrintBO(dpdate.SelectedDate.Value);
                if (dt.Rows.Count > 0)
                {
                    LstPRdetails.ItemsSource = "";
                    LstPRdetails.ItemsSource = dt.DefaultView;
                }
                else
                {
                    LstPRdetails.ItemsSource = "";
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
                DataSet ds = new DataSet();
                ds = ObjcatBo.getCatDetBO(yeardt, empid, refno, "GetCatdet", compcode);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    reportViewer.Reset();
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportViewer.LocalReport.DataSources.Clear();
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSCategory", ds.Tables[0]));
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DsReport", ds.Tables[1]));
                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptGeneralDetail.rdlc";// Path of the rdlc file
                    ReportParameter[] param = new ReportParameter[1];
                    bool checkval = false;
                    if (ChkHeader.IsChecked == false)
                    {
                        checkval = false;
                    }
                    else
                    {
                        checkval = true;
                    }
                    param[0] = new ReportParameter("HeaderHidden", checkval.ToString());
                    reportViewer.LocalReport.SetParameters(param);
                    reportViewer.RefreshReport();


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
                DataSet ds = new DataSet();
                ds = ObjcatBo.getCatDetBO(yeardt, empid, refno, "GetLabrpt1", compcode);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    reportViewer.Reset();
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportViewer.LocalReport.DataSources.Clear();
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt1", ds.Tables[0]));
                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport1.rdlc";// Path of the rdlc file                   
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
                DataSet ds = new DataSet();
                ds = ObjcatBo.getCatDetBO(yeardt, empid, refno, "GetLabrpt2", compcode);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    reportViewer.Reset();
                    ReportDataSource reportDataSource = new ReportDataSource();                     
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSLabRpt2", ds.Tables[0]));                   
                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptLabReport2.rdlc";// Path of the rdlc file
                    ReportParameter[] param = new ReportParameter[3];
                    string bs, lip, lft;
                    bs = DTHidden.Rows[0]["biocheblood"].ToString();
                    lip = DTHidden.Rows[0]["biochechol"].ToString();
                    lft = DTHidden.Rows[0]["LFT"].ToString();
                    param[0] = new ReportParameter("BloodSugar", bs);
                    param[1] = new ReportParameter("Lipid", lip);
                    param[2] = new ReportParameter("LFT", lft);
                    reportViewer.LocalReport.SetParameters(param);
                    reportViewer.RefreshReport();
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
                DataSet ds = new DataSet();
                ds = ObjcatBo.getCatDetBO(yeardt, empid, refno, "GetSysReport", compcode);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    reportViewer.Reset();
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSSysRpt", ds.Tables[0]));
                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Report.RptSystemicReport.rdlc";// Path of the rdlc file
                    reportViewer.RefreshReport();
                }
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

        private void btn4print_Click(object sender, System.Windows.RoutedEventArgs e)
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
            //SystemicDetbind();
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
     
    }

}
