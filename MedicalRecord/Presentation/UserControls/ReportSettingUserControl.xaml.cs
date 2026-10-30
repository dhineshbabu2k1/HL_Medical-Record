using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using MedicalRecord.Bussiness_Logic;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using System.Windows.Controls;
using MedicalRecord.Bussiness_Logic;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for ReportSettingUserControl.xaml
    /// </summary>
    public partial class ReportSettingUserControl : System.Windows.Controls.UserControl
    {

        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        ReportSettingBO objRptSet = new ReportSettingBO();
        byte[] ImageData = null;
        DataTable dtReportSetting;
        public ReportSettingUserControl()
        {
            InitializeComponent();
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            bindcombo();
        }

        private void cmbCompanycode_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
               
                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;
                lblid.Content = objRptSet.getReportSettinguqid(cmbCompanycode.Text);
                dtReportSetting = objRptSet.getReportSettingDetails(cmbCompanycode.Text);
                txtHeader.Text = dtReportSetting.Rows[0]["Header"].ToString();
                imgemp.Source = GetImagefromByte((byte[])dtReportSetting.Rows[0]["Image"]);
                ImageData = (byte[])dtReportSetting.Rows[0]["Image"];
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
                lblid.Content = objRptSet.getReportSettinguqid(cmbCompanycode.Text);
                dtReportSetting = objRptSet.getReportSettingDetails(cmbCompanycode.Text);
                imgemp.Source = GetImagefromByte((byte[])dtReportSetting.Rows[0]["Image"]);
            }

            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Btnbrowse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
                dlg.DefaultExt = "Choose Image file";
                dlg.Filter = "File (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*";
                Nullable<bool> result = dlg.ShowDialog();
                if (result == true)
                {
                    string filename = dlg.FileName;
                    ImageSourceConverter isc = new ImageSourceConverter();
                    imgemp.SetValue(Image.SourceProperty, isc.ConvertFromString(filename));
                    ImageData = ReadFile(filename);
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }


        byte[] ReadFile(string sPath)
        {
            //Initialize byte array with a null value initially.
            byte[] data = null;

            //Use FileInfo object to get file size.
            FileInfo fInfo = new FileInfo(sPath);
            long numBytes = fInfo.Length;

            //Open FileStream to read file
            FileStream fStream = new FileStream(sPath, FileMode.Open, FileAccess.Read);

            //Use BinaryReader to read file stream into byte array.
            BinaryReader br = new BinaryReader(fStream);

            //When you use BinaryReader, you need to supply number of bytes 
            //to read from file.
            //In this case we want to read entire file. 
            //So supplying total number of bytes.
            data = br.ReadBytes((int)numBytes);

            return data;
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ImageData = null;
                imgemp.Source = null;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Clear()
        {
            try
            {
                cmbCompanycode.Text = "";
                cmbcompname.Text = "";
                txtHeader.Text = "";
                imgemp.Source = null;
                ImageData = null;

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

                if (cmbcompname.Text == "")
                {
                    Utilities.Message("Company Name Should not be Empty");
                    return;
                }
                if (cmbCompanycode.Text == "")
                {
                    Utilities.Message("Company Code Should Not be Empty");
                    return;
                }
                if (txtHeader.Text == "")
                {
                    Utilities.Message("Header Should not be Empty");
                    return;
                }
                //if (ImageData == null)
                //{
                //    Utilities.Message("Header Should not be Empty");
                //    return;
                //}
               
                if ((int)lblid.Content == 0)
                {
                    if (objRptSet.UpdateReportSettings("",cmbcompname.Text, cmbCompanycode.Text, txtHeader.Text, ImageData, "Insert"))
                    {
                        Utilities.Message("Saved Successfully");
                        Clear();
                    }
                    else
                    {
                        Utilities.Message("Updation Failed");
                        return;
                    }
                }
                else if ((int)lblid.Content== -1)
                {

                }
                else if ((int)lblid.Content > 0)
                {
                    if (objRptSet.UpdateReportSettings(lblid.Content.ToString(),cmbcompname.Text, cmbCompanycode.Text, txtHeader.Text, ImageData, "Update"))
                    {
                        Utilities.Message("Updated Successfully");
                        Clear();
                        return;
                    }
                    else
                    {
                        Utilities.Message("Updation Failed");
                        return;
                    }
                }
            }
            catch(Exception ex)
            {
            }
        }

        private BitmapImage GetImagefromByte(byte[] Image)
        {
            try
            {
                MemoryStream strm = new MemoryStream(Image, 0, Image.Length);
                strm.Write(Image, 0, Image.Length);
                strm.Position = 0;
                System.Drawing.Image img = System.Drawing.Image.FromStream(strm);
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                MemoryStream ms = new MemoryStream();
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Seek(0, SeekOrigin.Begin);
                bi.StreamSource = ms;
                bi.EndInit();
                 return bi;         
            }
            catch( Exception ex)
            {
                return new BitmapImage();
            }
         
        }
    }
}
