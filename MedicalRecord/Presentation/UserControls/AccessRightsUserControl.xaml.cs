using System.Windows;
using System.Windows.Controls;
using System.Data;
using System;
using System.Windows.Media;
using System.Windows.Input;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for AccessRightsUserControl.xaml
    /// </summary>
    public partial class AccessRightsUserControl : UserControl
    {
        string StaffId = string.Empty;
        accessrightsBO Objaccessrights = new accessrightsBO();

        public AccessRightsUserControl()
        {
            InitializeComponent();
        }
        public void LoadStaffList()
        {
            try
            {
                DataSet Ds = Objaccessrights.GetStaffNameBO(0);
                LstStaff.ItemsSource = Ds.Tables[0].AsDataView();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }



        private void LstStaff_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    StaffId = ((DataRowView)((ListView)sender).SelectedItem)["Id"].ToString();                   
                }
            }
            catch (Exception ex)
            {
               Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }



        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LstStaff.SelectedIndex = 0;
                DataView Dv = ((DataRowView)LstStaff.SelectedValue).DataView;

                for (int i = 0; i <= Dv.Table.Rows.Count - 1; i++)
                {                                                                                                                                                                                                                                                                            
                    DataSet Ds = Objaccessrights.GetStaffAccessBO(Convert.ToInt32(Dv[i]["Id"].ToString()));
                    if (Ds.Tables[0].Rows.Count == 0)
                    {
                        Objaccessrights.InsAccessRightsBO(Convert.ToInt32(Dv[i]["Id"].ToString()), Dv[i]["settings"].ToString(), Dv[i]["staffmngmt"].ToString(), Dv[i]["staffaccess"].ToString(), Dv[i]["orgmngmt"].ToString(), Dv[i]["empmngmt"].ToString(), Dv[i]["medmaster"].ToString(), Dv[i]["qcmngmt"].ToString(), Dv[i]["correction"].ToString(), Dv[i]["printmngmt"].ToString(), Dv[i]["workstatus"].ToString(),Dv[i]["reports"].ToString());
                    }
                    else
                    {
                        Objaccessrights.EditAccessRightsBO(Convert.ToInt32(Dv[i]["Id"].ToString()), Dv[i]["settings"].ToString(), Dv[i]["staffmngmt"].ToString(), Dv[i]["staffaccess"].ToString(), Dv[i]["orgmngmt"].ToString(), Dv[i]["empmngmt"].ToString(), Dv[i]["medmaster"].ToString(), Dv[i]["qcmngmt"].ToString(), Dv[i]["correction"].ToString(), Dv[i]["printmngmt"].ToString(), Dv[i]["workstatus"].ToString(), Dv[i]["reports"].ToString());
                    }
                }
                Utilities.Message("Saved Successfully.");
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadStaffList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LstStaff_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstStaff.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["FName"].ToString();
                        LstStaff.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }
        }

        private void LstStaff_MouseEnter(object sender, MouseEventArgs e)
        {
            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstStaff.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["FName"].ToString();
                        LstStaff.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }
        }

        private void LstStaff_MouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstStaff.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["FName"].ToString();
                        LstStaff.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }

        }

        private void LstStaff_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstStaff.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["FName"].ToString();
                        LstStaff.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

            }
        }

        private void UserControl_Loaded_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
