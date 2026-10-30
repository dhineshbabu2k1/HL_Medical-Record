using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MedicalRecord.Presentation.UserControls;
using MedicalRecord.Presentation.WPF;

namespace MedicalRecord
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        #region 
        StaffManagementUserControl ObjStaffDetails;
        WorkStatusbyStaffUserControl ObjWorkStatusbystaff;
        QCManagementUserControl ObjQuManagement;
        CorrectionManagementUserControl ObjCorrectionManagement;
        PrintReadyUserControl ObjPrintRdy;
        AccessRightsUserControl ObjAccessRights;
        OrgSettingsUserControl ObjOrganization;
        EmpolyeeMasterUserControl ObjEmployee;
        MedicalMasterUserControl Objmedicalmaster;
        MedicalMasterUserControl2 Objmedicalmaster2;
        CompanySettingsUserControl Objcompanydetails;
        DynamicRangeSettingUserControl Objdynamicsettings;
        BackOfficeUserControl ObjBackofficeUC;
        ReportSettingUserControl ObjreportSetting;
        AbnormalReportsUserControl Objabnormalreport;


        MissingDetailsRandomQC ObjMissRandQC = new MissingDetailsRandomQC();
        SearchUserControl ObjSearch = new SearchUserControl();
        
        
        Utilities Objuti = new Utilities();
        #endregion 

        public MainWindow()
        {
            System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
            dispatcherTimer.Tick += new EventHandler(timer_tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
            dispatcherTimer.Start();
            InitializeComponent();
            this.Left = SystemParameters.WorkArea.Left;
            this.Top = SystemParameters.WorkArea.Top;
            this.Height = SystemParameters.WorkArea.Height;
            this.Width = SystemParameters.WorkArea.Width;
            this.MaxHeight = SystemParameters.WorkArea.Height;
            this.MaxWidth = SystemParameters.WorkArea.Width;
            this.StateChanged += (s, ev) =>
            {
                if (this.WindowState == WindowState.Maximized)
                {
                    this.WindowState = WindowState.Normal;
                    this.Left = SystemParameters.WorkArea.Left;
                    this.Top = SystemParameters.WorkArea.Top;
                    this.Height = SystemParameters.WorkArea.Height;
                    this.Width = SystemParameters.WorkArea.Width;
                }
            };
            tbkwelcomename.Text = " Welcome, " + Utilities.UserName;
            txttimer.Text = Convert.ToString(DateTime.Now.ToString("hh:mm:ss tt"));
            Tbkday.Text = Convert.ToString(DateTime.Now.ToString("ddd dd MMM yyyy")).ToUpper();
            Objuti.Bind();

        }
        private void timer_tick(object sender, EventArgs e)
        {
            try
            {
                txttimer.Text = Convert.ToString(DateTime.Now.ToString("hh:mm:ss tt"));
                Tbkday.Text = Convert.ToString(DateTime.Now.ToString("ddd dd MMM yyyy")).ToUpper();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message); 
            }
        }

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LogoutMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MedicalRecord.Presentation.Login ObjLogin = new Presentation.Login();
                this.Close();
                ObjLogin.ShowDialog();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BackupMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string backupDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
                if (!System.IO.Directory.Exists(backupDir))
                {
                    System.IO.Directory.CreateDirectory(backupDir);
                }

                string connStr = MedicalRecord.Properties.Settings.Default.MConnectionString;
                System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(connStr);
                string databaseName = builder.InitialCatalog;

                string fileName = "Backup_" + databaseName + "_" + DateTime.Now.ToString("dd_MM_yyyy_hh_mm_tt") + ".bak";
                string fullPath = System.IO.Path.Combine(backupDir, fileName);

                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    con.Open();
                    string query = string.Format("BACKUP DATABASE [{0}] TO DISK = '{1}'", databaseName, fullPath);
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Backup Successfully Completed\nLocation: " + fullPath, "Backup", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : Backup Failed - " + ex.Message + "\r\n" + ex.StackTrace);
                MessageBox.Show("Backup failed. Please check the logs.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StaffManagement_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjStaffDetails = new StaffManagementUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjStaffDetails);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);               
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void WorkStatusMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjWorkStatusbystaff = new WorkStatusbyStaffUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjWorkStatusbystaff);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void QualityCheckMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjQuManagement = new QCManagementUserControl(gridMainArea);
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjQuManagement);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void CorrectionMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjCorrectionManagement = new CorrectionManagementUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjCorrectionManagement);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void PrintReadyMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjPrintRdy = new PrintReadyUserControl(gridMainArea);
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjPrintRdy);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void StaffPermission_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjAccessRights = new AccessRightsUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjAccessRights);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void organization_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjOrganization = new OrgSettingsUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjOrganization);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Employee_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjEmployee = new EmpolyeeMasterUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjEmployee);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void MedicalMasterMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Objmedicalmaster = new MedicalMasterUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(Objmedicalmaster);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void MedicalMasterContinuedMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Objmedicalmaster2 = new MedicalMasterUserControl2();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(Objmedicalmaster2);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void CompanyMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Objcompanydetails = new CompanySettingsUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(Objcompanydetails);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void RangeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Objdynamicsettings = new DynamicRangeSettingUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(Objdynamicsettings);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BackOfficeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjBackofficeUC = new BackOfficeUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjBackofficeUC);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void ReportSettingMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {                 
                ObjreportSetting = new ReportSettingUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjreportSetting);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void MissingRandQCMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ObjMissRandQC = new MissingDetailsRandomQC();
                ObjMissRandQC.ShowDialog();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void ReportMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Objabnormalreport = new AbnormalReportsUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(Objabnormalreport);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void SearchMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //ObjSearch = new SearchUserControl();

                ObjSearch = new SearchUserControl();
                gridMainArea.Children.Clear();
                gridMainArea.Children.Add(ObjSearch);
                gridMainArea.Children[0].SetValue(WidthProperty, gridMainArea.Width);
                gridMainArea.Children[0].SetValue(HeightProperty, gridMainArea.Height);
                
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }        
    }
}
