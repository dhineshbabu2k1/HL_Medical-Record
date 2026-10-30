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
using System.Data;
using MedicalRecord.Bussiness_Logic;


namespace MedicalRecord.Presentation.WPF
{
    /// <summary>
    /// Interaction logic for StaffDetails.xaml
    /// </summary>
    /// 
    public partial class StaffDetails : Window
    {
        StaffDetailsBO ObjStaffdetBo = new StaffDetailsBO();

        public StaffDetails()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                RdbMale.IsChecked = true;
                if (int.Parse(lblId.Content.ToString()) != 0)
                {
                    Clear();
                    Bind();
                }
                else
                {
                    Clear();
                    txtStaffId.Focus();
                }              
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void Bind()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjStaffdetBo.GetDEtailsBO(int.Parse(lblId.Content.ToString()), "", "GetDetailsById");
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = default(DataRow);
                    dr = dt.Rows[0];
                    txtStaffId.Text = dr["Staff_Id"].ToString();
                    txtFName.Text = dr["FName"].ToString();
                    txtLName.Text = dr["SurName"].ToString();
                    txtAddress1.Text = dr["Address1"].ToString();
                    txtAddress2.Text = dr["Address2"].ToString();
                    txtCity.Text = dr["City"].ToString();
                    TxtState.Text = dr["State"].ToString();
                    TxtCountry.Text = dr["Country"].ToString();
                    TxtPostcode.Text = dr["PostCode"].ToString();
                    TxtPhone.Text = dr["TelNo"].ToString();
                    TxtMobile.Text = dr["MobNo"].ToString();
                    if (dr["Sex"].ToString() == "Male")
                    {
                        RdbMale.IsChecked = true;
                    }
                    else
                    {
                        RdbFemale.IsChecked = true;
                    }
                    DtpDOb.SelectedDate = DateTime.Parse(dr["DOB"].ToString());
                    TxtUname.Text = dr["User_Name"].ToString();
                    TxtPwd.Text = dr["Password"].ToString();
                    TxtEmailId.Text = dr["EmailId"].ToString();
                }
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
                if (txtStaffId.Text.Trim() == "")
                {
                    Utilities.Message("Please enter staffid");
                    txtStaffId.Focus();
                    return;
                }
                if (txtStaffId.Text.Trim() != "")
                {
                    ObjStaffdetBo = new StaffDetailsBO();
                    DataSet Ds = ObjStaffdetBo.CheckStaffIDBO(int.Parse(lblId.Content.ToString()), txtStaffId.Text.Trim().ToString(), "CheckStaffId");
                    if (Ds.Tables[0].Rows.Count > 0)
                    {
                        Utilities.Message("This staff id already exists, Please enter another staffid");
                        txtStaffId.Clear();
                        txtStaffId.Focus();
                        return;
                    }
                }
                if (txtFName.Text.Trim() == "")
                {
                    Utilities.Message("Please enter name");
                    txtFName.Focus();
                    return;
                }
                if (DtpDOb.SelectedDate >= DateTime.Now.Date)
                {
                    Utilities.Message("Date of birth invalid");
                    DtpDOb.Focus();
                    return;
                }

                if (TxtUname.Text.Trim() == "")
                {
                    Utilities.Message("Please enter login userid");
                    TxtUname.Focus();
                    return;
                }
                if (TxtPwd.Text.Trim() == "")
                {
                    Utilities.Message("Please enter login password");
                    TxtPwd.Focus();
                    return;
                }               
                if (int.Parse(lblId.Content.ToString()) != 0)
                {

                    ObjStaffdetBo.UpdateBA(int.Parse(lblId.Content.ToString()),txtStaffId.Text.Trim().ToString(),txtFName.Text.Trim().ToString(),txtLName.Text.Trim().ToString(),txtAddress1.Text.Trim().ToString(),txtAddress2.Text.Trim().ToString(),txtCity.Text.Trim().ToString(),TxtState.Text.Trim().ToString(),TxtCountry.Text.Trim().ToString(),TxtPostcode.Text.Trim().ToString(),TxtPhone.Text.Trim().ToString(),TxtMobile.Text.Trim().ToString(),RdbMale.IsChecked == true ? "Male" : "Female", DateTime.Parse(DtpDOb.SelectedDate.ToString()),TxtUname.Text.Trim().ToString(),TxtPwd.Text.Trim().ToString(),TxtEmailId.Text.Trim().ToString());
                }
                else
                {
                    ObjStaffdetBo.InsertBA(txtStaffId.Text.Trim().ToString(), txtFName.Text.Trim().ToString(), txtLName.Text.Trim().ToString(), txtAddress1.Text.Trim().ToString(), txtAddress2.Text.Trim().ToString(), txtCity.Text.Trim().ToString(), TxtState.Text.Trim().ToString(), TxtCountry.Text.Trim().ToString(), TxtPostcode.Text.Trim().ToString(), TxtPhone.Text.Trim().ToString(), TxtMobile.Text.Trim().ToString(), RdbMale.IsChecked == true ? "Male" : "Female", DateTime.Parse(DtpDOb.SelectedDate.ToString()), TxtUname.Text.Trim().ToString(), TxtPwd.Text.Trim().ToString(), TxtEmailId.Text.Trim().ToString());

                }
                this.Close();

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public void Clear()
        {
            txtStaffId.Clear();
            txtFName.Clear();
            txtLName.Clear();
            DtpDOb.SelectedDate = DateTime.Now.Date;
            TxtPhone.Clear();
            TxtMobile.Clear();
            TxtEmailId.Clear();
            txtAddress1.Clear();
            txtAddress2.Clear();
            TxtPostcode.Clear();
            TxtState.Clear();
            TxtCountry.Clear();
            TxtUname.Clear();
            TxtPwd.Clear();
            txtCity.Clear();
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
               MoveToNextUIElement(e);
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
    }
}
