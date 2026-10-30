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
using System.Windows.Shapes;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        StaffDetailsBO ObjstaffdetBO = new StaffDetailsBO();

        public Login()
        {
            InitializeComponent();
            TxtUName.Focus();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MedicalRecord.Properties.Settings.Default.MConnectionString != "")
            {
                if (TxtUName.Text == string.Empty)
                {
                    Utilities.Message("Please Enter UserName");
                    TxtUName.Focus();
                    return;
                }
                if (TxtPwd.Password.Trim() == string.Empty)
                {
                    Utilities.Message("Please Enter Password");
                    TxtPwd.Focus();
                    return;
                }
                string StaffId = ObjstaffdetBO.GetLoginDetailsBO(TxtUName.Text, TxtPwd.Password.Trim(), "GetAdminDetails");
                if (StaffId == "")
                {
                    StaffId = ObjstaffdetBO.GetLoginDetailsBO(TxtUName.Text, TxtPwd.Password.Trim(), "GetStaffDetails");
                    if (StaffId == "")
                    {
                        Utilities.Message("UserName and Password In-Valid");
                        TxtUName.Clear();
                        TxtPwd.Clear();
                        TxtUName.Focus();
                        return;
                    }
                    else
                    {
                        string[] result = StaffId.ToString().Split(new char[] { ',' });
                        string StaffId1 = result[0];
                        string Name = result[1];
                        Utilities.UserName = Name;
                        Utilities.PermissionID = 2;
                        MedicalRecord.Properties.Settings.Default.SId = int.Parse(StaffId1);
                        MedicalRecord.Properties.Settings.Default.Save();
                        MainWindow ObjMainWin = new MainWindow();
                        this.Close();
                        ObjMainWin.ShowDialog();

                    }
                }
                else
                {
                    string[] result = StaffId.ToString().Split(new char[] { ',' });
                    string StaffId1 = result[0];
                    string Name = result[1];
                    Utilities.UserName = Name;
                    MedicalRecord.Properties.Settings.Default.SId = int.Parse(StaffId1);
                    MedicalRecord.Properties.Settings.Default.Save();
                    Utilities.PermissionID = 1;
                    MainWindow ObjMainWin = new MainWindow();
                    this.Close();
                    ObjMainWin.ShowDialog();

                }
            } 
            else
            {
                ServerConfiguration ObjserverConfig = new ServerConfiguration();
                this.Close();
                ObjserverConfig.ShowDialog();
            }
            }
             catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ServerConfiguration ObjserverConfig = new ServerConfiguration();
            this.Close();
            ObjserverConfig.ShowDialog();
        }
    }
}
