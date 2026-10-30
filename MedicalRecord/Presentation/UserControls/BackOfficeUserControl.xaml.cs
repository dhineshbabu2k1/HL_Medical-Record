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
using System.Data;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for BackOfficeUserControl.xaml
    /// </summary>
    public partial class BackOfficeUserControl : UserControl
    {
        BackOfcBO ObjBackofc = new BackOfcBO();
        string Orgcode = "";

        public BackOfficeUserControl()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //string Orgcodedet = "";
                LstBackofc.SelectedIndex = 0;
                DataView Dv = ((DataRowView)LstBackofc.SelectedValue).DataView;

                for (int i = 0; i <= Dv.Table.Rows.Count - 1; i++)
                {
                    Orgcode = Dv[i]["OrgCode"].ToString();
                    //Orgcodedet += "," + Orgcode;
                    DataTable dt = ObjBackofc.getDetBO(Orgcode);
                    if (dt.Rows.Count == 0)
                    {
                        ObjBackofc.InsbackofcBO(Convert.ToInt32(Dv[i]["Id"].ToString()), Dv[i]["OrgCode"].ToString(), Dv[i]["LipPro"].ToString(), Dv[i]["biocheblood"].ToString(), Dv[i]["biochechol"].ToString(), Dv[i]["LFT"].ToString(), Dv[i]["Urine"].ToString(), Dv[i]["phyex"].ToString(), Dv[i]["cheex"].ToString(), Dv[i]["micex"].ToString(), Dv[i]["stool"].ToString());
                    }
                    else
                    {
                        ObjBackofc.EditbackofcBO(Convert.ToInt32(Dv[i]["Id"].ToString()), Dv[i]["OrgCode"].ToString(), Dv[i]["LipPro"].ToString(), Dv[i]["biocheblood"].ToString(), Dv[i]["biochechol"].ToString(), Dv[i]["LFT"].ToString(), Dv[i]["Urine"].ToString(), Dv[i]["phyex"].ToString(), Dv[i]["cheex"].ToString(), Dv[i]["micex"].ToString(), Dv[i]["stool"].ToString());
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
                LoadBackofficeList();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void LoadBackofficeList()
        {
            try
            {
                DataSet Ds = ObjBackofc.getBackofcBO(0);
                LstBackofc.ItemsSource = Ds.Tables[0].AsDataView();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LstBackofc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    Orgcode = ((DataRowView)((ListView)sender).SelectedItem)["OrgCode"].ToString();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LstBackofc_MouseMove(object sender, MouseEventArgs e)
        {

            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstBackofc.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["OrgName"].ToString();
                        LstBackofc.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }

        private void LstBackofc_MouseEnter(object sender, MouseEventArgs e)
        {

            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstBackofc.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["OrgName"].ToString();
                        LstBackofc.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LstBackofc_MouseDown(object sender, MouseButtonEventArgs e)
        {

            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstBackofc.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["OrgName"].ToString();
                        LstBackofc.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void LstBackofc_PreviewMouseMove(object sender, MouseEventArgs e)
        {

            try
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                while (dep != null && !(dep is ListViewItem))
                    dep = VisualTreeHelper.GetParent(dep);
                if (dep != null)
                {
                    DataRowView drv = LstBackofc.ItemContainerGenerator.ItemFromContainer(dep) as DataRowView;
                    if (drv != null)
                    {
                        DataRow dr = drv.Row;
                        string firstname = dr["OrgName"].ToString();
                        LstBackofc.ToolTip = firstname;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }
}
