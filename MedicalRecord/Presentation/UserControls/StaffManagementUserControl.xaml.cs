using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MedicalRecord.Presentation.WPF;
using System.Data;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for StaffManagementUserControl.xaml
    /// </summary>
    public partial class StaffManagementUserControl : UserControl
    {
        StaffDetailsBO ObjStaffdetBo = new StaffDetailsBO();

        public StaffManagementUserControl()
        {
            InitializeComponent();
        }      
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadstaffList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void ListView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((DataRowView)((ListView)sender).SelectedItem) != null)
            {
                var itemname = ((DataRowView)((ListView)sender).SelectedItem)["Id"].ToString();
                btnEdit.Tag = itemname;
                btnDelete.Tag = itemname;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StaffDetails ObjStaffdet = new StaffDetails();
                ObjStaffdet.ShowDialog();
                LoadstaffList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ListView1.SelectedItems.Count != 0)
                {
                    Button _button = (Button)sender;
                    if (_button.Tag != null)
                    {
                        var id = _button.Tag;
                        MedicalRecord.Presentation.WPF.StaffDetails objStaffDetails = new MedicalRecord.Presentation.WPF.StaffDetails();
                        objStaffDetails.lblId.Content = id;
                        objStaffDetails.ShowDialog();
                    }
                }
                else
                {
                    Utilities.Message("Please select a item to edit");
                    return;
                }
                LoadstaffList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void LoadstaffList()
        {
            DataTable dt = new DataTable();
            dt = ObjStaffdetBo.GetDEtailsBO(0, "", "GetDetails");
            ListView1.ItemsSource = dt.AsDataView();
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ListView1.SelectedItems.Count != 0)
                {
                    Button _button = (Button)sender;
                    if (_button.Tag != null)
                    {
                        var id = _button.Tag;
                        Utilities.ConfirmMessage("Are you sure to delete this item?");
                        if (Utilities.CMessage == "Yes")
                        {
                            ObjStaffdetBo.DeleteBA(int.Parse(id.ToString()));
                        }
                    }
                }
                else
                {
                    Utilities.Message("Please select a item to delete");
                    return;
                }
                LoadstaffList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void ListView1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    var itemname = ((DataRowView)((ListView)sender).SelectedItem)["Id"].ToString();
                    btnEdit.Tag = itemname;
                    MedicalRecord.Presentation.WPF.StaffDetails objStaffDetails = new MedicalRecord.Presentation.WPF.StaffDetails();
                    objStaffDetails.lblId.Content = itemname;
                    objStaffDetails.ShowDialog();
                    LoadstaffList();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }
}
