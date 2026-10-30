using System.Windows;
using System.Windows.Controls;
using System.Data;
using System;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for CompanySettingsUserControl.xaml
    /// </summary>
    public partial class CompanySettingsUserControl : UserControl
    {
        CompanySettingsBO ObjCompSetBO = new CompanySettingsBO();

        public CompanySettingsUserControl()
        {
            InitializeComponent();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TxtShopId.Text.Trim() == "")
                {
                   Utilities.Message("Please enter shopid");
                    TxtShopId.Focus();
                    return;
                }
                if (TxtName.Text.Trim() == "")
                {
                   Utilities.Message("Please enter shop name");
                    TxtName.Focus();
                    return;
                }
                if (TxtAddress.Text.Trim() == "")
                {
                   Utilities.Message("Please enter contact address");
                    TxtAddress.Focus();
                    return;
                }
                if (TxtState.Text.Trim() == "")
                {
                   Utilities.Message("Please enter state");
                    TxtState.Focus();
                    return;
                }
                if (Txtcountry.Text.Trim() == "")
                {
                   Utilities.Message("Please enter country");
                    Txtcountry.Focus();
                    return;
                }
                if (TxtPhone.Text.Trim() == "")
                {
                   Utilities.Message("Please enter phone number");
                    TxtPhone.Focus();
                    return;
                }
                if (TxtUName.Text.Trim() == "")
                {
                   Utilities.Message("Please enter username");
                    TxtUName.Focus();
                    return;
                }
                if (txtGMailId.Text.Trim() == "")
                {
                   Utilities.Message("Please enter gmail id");
                    txtGMailId.Focus();
                    return;
                }
                if (txtGmailPassword.Password.Trim() == "")
                {
                   Utilities.Message("Please enter gmail password");
                    txtGmailPassword.Focus();
                    return;
                }

                ObjCompSetBO.ShopId = TxtShopId.Text.Trim().ToString();
                ObjCompSetBO.Name = TxtName.Text.Trim().ToString();
                ObjCompSetBO.Address = TxtAddress.Text.Trim().ToString();
                ObjCompSetBO.City = TxtCity.Text.Trim().ToString();
                ObjCompSetBO.Postcode = TxtPostcode.Text.Trim().ToString();
                ObjCompSetBO.State = TxtState.Text.Trim().ToString();
                ObjCompSetBO.Country = Txtcountry.Text.Trim().ToString();
                ObjCompSetBO.Phone = TxtPhone.Text.Trim().ToString();
                ObjCompSetBO.Mobile = TxtMobile.Text.Trim().ToString();
                ObjCompSetBO.Fax = TxtFax.Text.Trim().ToString();
                ObjCompSetBO.EmailId = TxtEmailId.Text.Trim().ToString();
                ObjCompSetBO.Website = TxtWebsite.Text.Trim().ToString();
                ObjCompSetBO.User_Name = TxtUName.Text.Trim().ToString();               
                ObjCompSetBO.GMailId = txtGMailId.Text.Trim().ToString();
                ObjCompSetBO.GMailPassword = txtGmailPassword.Password.Trim().ToString();
            
                ObjCompSetBO.UpdateCompanyDetails();
               Utilities.Message("Updated Successfully");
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
                DataTable Dt = ObjCompSetBO.getCompanyDetails();
                foreach (DataRow Dr in Dt.Rows)
                {
                    TxtShopId.Text = Dr["Company_Id"].ToString();
                    TxtName.Text = Dr["Name"].ToString();
                    TxtAddress.Text = Dr["Address"].ToString();
                    TxtCity.Text = Dr["City"].ToString();
                    TxtPostcode.Text = Dr["Postcode"].ToString();
                    TxtState.Text = Dr["State"].ToString();
                    Txtcountry.Text = Dr["Country"].ToString();
                    TxtPhone.Text = Dr["Phone"].ToString();
                    TxtMobile.Text = Dr["Mobile"].ToString();
                    TxtFax.Text = Dr["Fax"].ToString();
                    TxtEmailId.Text = Dr["EmailId"].ToString();
                    TxtWebsite.Text = Dr["Website"].ToString();
                    ObjCompSetBO.ID = int.Parse(Dr["ID"].ToString());                    
                    TxtUName.Text = Dr["User_Name"].ToString();
                    txtGMailId.Text = Dr["GMailId"].ToString();
                    txtGmailPassword.Password = Dr["GMailPassword"].ToString();                 
                }
            }
            catch (Exception ex)
            {
               Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Bind();
            TxtShopId.Focus();
        }
    }
}
