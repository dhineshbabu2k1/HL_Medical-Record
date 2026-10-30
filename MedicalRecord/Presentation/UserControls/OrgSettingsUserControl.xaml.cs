using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MedicalRecord.Bussiness_Logic;
using System.Data;
using System.ComponentModel;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for OrgSettingsUserControl.xaml
    /// </summary>
    public partial class OrgSettingsUserControl : UserControl
    {
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();

        DataTable dt = new DataTable();

        public OrgSettingsUserControl()
        {
            InitializeComponent();
            ClearCompany();
            ClearSubCompany();
            bindOrg();
            bindSubOrg();
            bindcombo();
        }

        #region EnterKey Focus Event

        void textbox_Keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false) MoveToNextUIElement(e);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        void Enter_Keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Return)
                {
                    MoveToNextUIElement(e);
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        void MoveToNextUIElement(KeyboardEventArgs e)
        {
            try
            {
                FocusNavigationDirection focusDirection = FocusNavigationDirection.Next;

                TraversalRequest request = new TraversalRequest(focusDirection);

                UIElement elementwithfocus = Keyboard.FocusedElement as UIElement;

                if (elementwithfocus != null)
                {
                    if (elementwithfocus.MoveFocus(request)) e.Handled = true;
                }

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #endregion

        private void ClearCompany()
        {
            try
            {
                lblcompanyid.Content = "0";
                txtorgcode.Text = "";
                txtorgname.Text = "";
                txtaddress1.Text = "";
                txtmobileno1.Text = "";
                Lstorg.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void ClearSubCompany()
        {
            try
            {
                lblcompanyid1.Content = "0";
                cmborgname.Text = "";
                txtsubcompany.Text = "";
                txtplantname.Text = "";
                txtaddress2.Text = "";
                txtmobile2.Text = "";
                cmborgname.SelectedIndex = -1;
                Lstsuborg.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void bindOrg()
        {
            try
            {
                dt = new DataTable();
                dt = ObjOrgBO.GetOrgDetailsBO();
                if (dt.Rows.Count > 0)
                {
                    Lstorg.ItemsSource = "";
                    Lstorg.ItemsSource = dt.DefaultView;
                }
                else
                {
                    Lstorg.ItemsSource = "";
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void bindSubOrg()
        {
            try
            {
                dt = new DataTable();
                dt = ObjOrgBO.GetOrgSubDetailsBO();
                if (dt.Rows.Count > 0)
                {
                    Lstsuborg.ItemsSource = "";
                    Lstsuborg.ItemsSource = dt.DefaultView;
                }
                else
                {
                    Lstsuborg.ItemsSource = "";
                }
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
                dt = new DataTable();
                dt = ObjOrgBO.getcombobindDetails("GetMainDetailcombo");
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    //dr[0] = 0;
                    //dr[1] = "--- Select ---";
                    //dt.Rows.InsertAt(dr, 0);
                    cmborgname.ItemsSource = ((IListSource)dt).GetList();
                    cmborgname.DisplayMemberPath = "OrgName";
                    cmborgname.SelectedValuePath = "id";
                   // cmborgname.SelectedIndex = 0;
                }             
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearCompany();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (txtorgcode.Text == string.Empty)
                {
                    Utilities.Message("Please Enter Organizarion Code");
                    txtorgcode.Focus();
                    return;
                }

                if (txtorgname.Text == string.Empty)
                {
                    Utilities.Message("Please Enter Organization Name");
                    txtorgname.Focus();
                    return;
                }
                bool Result = false;
                if (lblcompanyid.Content.ToString() == "0")
                {
                   Result=ObjOrgBO.AddDetails(0, txtorgcode.Text, txtorgname.Text, txtaddress1.Text, "", txtmobileno1.Text);
                   if (Result == true)
                   {
                       ClearCompany();
                       bindOrg();                      
                       bindcombo();
                   }                   
                }
                else
                {
                   Result= ObjOrgBO.updateDetails(int.Parse(lblcompanyid.Content.ToString()),0, txtorgcode.Text, txtorgname.Text, txtaddress1.Text, "", txtmobileno1.Text);
                   if (Result == true)
                   {
                       ClearCompany();
                       bindOrg();
                       bindSubOrg();
                       bindcombo();
                   }    
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (lblcompanyid.Content.ToString() != "0")
                {
                    ObjOrgBO.DelOrgDetails(int.Parse(lblcompanyid.Content.ToString()),0);
                    ClearCompany();
                    bindOrg();
                    bindSubOrg();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnAdd1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearSubCompany();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnSave1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmborgname.Text == string.Empty)
                {
                    Utilities.Message("Please Select Parent Organizarion Name");
                    cmborgname.Focus();
                    return;
                }

                if (txtsubcompany.Text == string.Empty)
                {
                    Utilities.Message("Please Enter Child Organization Name");
                    txtsubcompany.Focus();
                    return;
                }
                bool RESULT = false;
                if (lblcompanyid1.Content.ToString() == "0")
                {
                    if (cmborgname.SelectedValue != "0" && cmborgname.SelectedValue != null)
                    {
                        lblcompanyParentid.Content = cmborgname.SelectedValue;
                    }
                    RESULT = ObjOrgBO.AddDetails(int.Parse(lblcompanyParentid.Content.ToString()),"",txtsubcompany.Text, txtaddress2.Text, txtplantname.Text, txtmobile2.Text);
                    if (RESULT == true)
                    {
                        ClearSubCompany();
                        bindSubOrg();
                    }
                }
                else
                {
                    RESULT = ObjOrgBO.updateDetails(int.Parse(lblcompanyid1.Content.ToString()), int.Parse(lblcompanyParentid.Content.ToString()),"", txtsubcompany.Text, txtaddress2.Text, txtplantname.Text, txtmobile2.Text);
                    if (RESULT == true)
                    {
                        ClearSubCompany();
                        bindSubOrg();
                    }
                }
                MessageBox.Show("Please goto Backoffice setting and tick all test. 1");
                MessageBox.Show("Please goto Backoffice setting and tick all test. 2");
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnDel1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (lblcompanyid1.Content.ToString() != "0")
                {
                    ObjOrgBO.DelOrgDetails(int.Parse(lblcompanyid1.Content.ToString()), int.Parse(lblcompanyParentid.Content.ToString()));
                    ClearSubCompany();
                    bindSubOrg();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Lstsuborg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    var Id = ((DataRowView)((ListView)sender).SelectedItem)["Id"].ToString();
                    lblcompanyid1.Content = Id;
                    var ParentId = ((DataRowView)((ListView)sender).SelectedItem)["ParentId"].ToString();
                    lblcompanyParentid.Content = ParentId;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Lstorg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    var Id = ((DataRowView)((ListView)sender).SelectedItem)["Id"].ToString();
                    lblcompanyid.Content = Id;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }
}