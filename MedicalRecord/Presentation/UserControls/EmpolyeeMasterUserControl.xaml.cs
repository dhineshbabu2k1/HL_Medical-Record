using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MedicalRecord.Bussiness_Logic;
using System.Data;
using System.IO;
using System.Windows.Controls.Primitives;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data.SqlClient;


namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for EmpolyeeMasterUserControl.xaml
    /// </summary>
    public partial class EmpolyeeMasterUserControl : UserControl
    {
        EmployeeMasterBO objEM = new EmployeeMasterBO();
        MedicalMasterBO objMedMasBO = new MedicalMasterBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        WebCam webcam;
        byte[] ImageData = null;
        private SqlConnection Conn = Utilities.GetConnection();

        public EmpolyeeMasterUserControl()
        {
            InitializeComponent();
            webcam = new WebCam();
            webcam.InitializeWebCam(ref imgemp);
            RdbMale.IsChecked = true;
            txtrefno.SelectAll();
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

        public void clear()
        {
            try
            {
                txtage.Text = "";
                txtagent.Text = "";
                //cmbCompanycode.Text = "";
                txtempid.Text = "";
                txtname.Text = "";
                cmbplant.Text = "";
                txtrefno.Text = "";
                lblid.Content = "0";
                txtdept.Text = "";
                txtgrade.Text = "";
                imgemp.Source = null;
                ImageData = null;
                RdbMale.IsChecked = true;
                //cmbCompanycode.Text = "";
                //cmbcompname.Text = "";
                lvStaffDetails.SelectedIndex = -1;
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
                clear();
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
                if (txtrefno.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Refno");
                    txtrefno.Focus();
                    return;
                }

                if (txtempid.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Emp Id");
                    txtempid.Focus();
                    return;
                }
                if (txtname.Text.Trim() == "")
                {
                    Utilities.Message("Please enter name");
                    txtname.Focus();
                    return;
                }
            
                string gender="";
                if(RdbMale.IsChecked==true)
                {
                    gender="Male";
                }
                else
                {
                     gender="Female";
                }
                if(lblid.Content.ToString()=="0")
                {
                    if (Conn.State == ConnectionState.Closed)
                    {
                        Conn.Open();
                    }

                    SqlCommand cd = new SqlCommand("select isnull(max(id),0)  as ids from tbl_EmployeeMaster where Emp_Id='" + txtempid.Text + "' ", Conn);
                    cd.ExecuteNonQuery();
                    SqlDataReader dr = cd.ExecuteReader();

                    dr.Read();
                    if (dr["ids"].ToString() == "0") 
                    {
                    }
                     
                    else
                    {

                        Utilities.Message("Employee Id Already Exist");
                        return; 
                    }
                    dr.Close() ;
                    if (Conn.State == ConnectionState.Open)
                    {
                        Conn.Close();
                    }


                    objEM.SaveEmployeeDetails(cmbcompname.Text, cmbCompanycode.Text, txtrefno.Text, txtdept.Text, txtname.Text, gender, cmbplant.Text, txtempid.Text, txtgrade.Text, txtage.Text, txtagent.Text, ImageData, _Calendar.DisplayDate);
                }
                else if (lblid.Content.ToString() != "0")
                {
                    objEM.UpdateEmployeeDetails(cmbcompname.Text, lblid.Content.ToString(), cmbCompanycode.Text, txtrefno.Text, txtdept.Text, txtname.Text, gender, cmbplant.Text, txtempid.Text, txtgrade.Text, txtage.Text, txtagent.Text, ImageData, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year));
                }
                clear();
                bind();
              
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
                objEM.DelEmployeedetails(int.Parse(lblid.Content.ToString()));
                bind();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Btncapture_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                 if (txtrefno.Text.Trim() == "")
                {
                   Utilities.Message("Please enter Refno");
                   txtrefno.Focus();
                    return;
                }
                if (txtname.Text.Trim() == "")
                {
                   Utilities.Message("Please enter name");
                    txtname.Focus();
                    return;
                }
                    ImageData = Helper.SaveImageCapture((BitmapSource)imgemp.Source, txtname.Text + "_" + txtrefno.Text+"_"+txtempid.Text);                    
                BtnSave_Click( sender, e);
                webcam.Stop();
                imgemp.Source = null;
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
               // ImageData = null;
                imgemp.Source = null;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnimport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Microsoft.Win32.OpenFileDialog FileLocn = new Microsoft.Win32.OpenFileDialog();
                FileLocn.Title = "Choose Location";
                FileLocn.InitialDirectory = "C:\\";
                FileLocn.Filter = "File (*.csv;*.xls;*.xlsx)|*.csv;*.xls;*.xlsx|All files (*.*)|*.*";
                Nullable<bool> result = FileLocn.ShowDialog();
                if (result == true)
                {
                    string strpath = FileLocn.FileName;
                    DataTable dt = new DataTable();
                    dt = ExcelToDataTable("Select * FROM [sheet1$]", strpath);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow dr = default(DataRow);
                            dr = dt.Rows[i];
                            ImageData = null;
                            objEM.SaveEmployeeDetails(dr["CompanyName"].ToString(), dr["CompanyCode"].ToString(), dr["Ref_No"].ToString(), dr["Department"].ToString(), dr["LastName"].ToString(), dr["Sex"].ToString(), dr["Plant"].ToString(), dr["Emp_ID"].ToString(), dr["Grade"].ToString(), dr["Age"].ToString(), dr["Agent"].ToString(), ImageData, _Calendar.DisplayDate);                     
                        }
                    }
                    bind();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnexport_Click(object sender, RoutedEventArgs e)
        {
            try
            {                
                    string FileName = "Details" + DateTime.Now.ToBinary().ToString();

                    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                    // creating new WorkBook within Excel application
                    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                    // creating new Excelsheet in workbook
                    Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                    // see the excel sheet behind the program
                    app.Visible = true;

                    // get the reference of first sheet. By default its name is Sheet1.
                    // store its reference to worksheet
                    worksheet = workbook.Sheets["Sheet1"];
                    worksheet = workbook.ActiveSheet;


                    // changing the name of active sheet
                    worksheet.Name = "sheet1";

                    DataTable dt1 = new DataTable();
                    dt1 = objEM.getEmployeeDetails(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                    

                    // storing header part in Excel
                    for (int i = 1; i < dt1.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[1, i] = dt1.Columns[i - 1].ColumnName;
                    }

                    // storing Each row and column value to excel sheet
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt1.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1] = dt1.Rows[i][j].ToString();
                        }
                    }

                    // save the application
                    workbook.SaveAs("D:\\" + FileName + ".xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                    // Exit from the application
                    app.Quit();
                    Utilities.Message("File export to this location 'D:\\" + FileName + ".xls'");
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
                _Calendar.SelectedDate = DateTime.Now;
                clear();              
                bindcombo();
                cmbCompanycode.Text = Properties.Settings.Default.CompCode;
                cmbcompname.Text = Properties.Settings.Default.CompName;
                
                bind();
            }
            catch(Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        
        }

        private void bind()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = objEM.getEmployeeDetails(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year),cmbCompanycode.Text);
                if (dt.Rows.Count > 0)
                {
                    lvStaffDetails.ItemsSource = "";
                    lvStaffDetails.ItemsSource = dt.DefaultView;
                    lblid.Content = "0";
                    imgemp.Source = null;
                    ImageData = null;
                }
                else
                {
                    lvStaffDetails.ItemsSource = "";
                    lblid.Content = "0";
                    imgemp.Source = null;
                    ImageData = null;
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

        private void lvStaffDetails_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                    var Id = ((DataRowView)((ListView)sender).SelectedItem)["ID"].ToString();
                    lblid.Content = Id;

                    if (((DataRowView)((ListView)sender).SelectedItem)["Sex"].ToString() != "Male")
                    {
                        RdbFemale.IsChecked = true;
                    }
                    else
                    {
                        RdbMale.IsChecked = true;
                    }

                    if (((DataRowView)((ListView)sender).SelectedItem)["Photo"].ToString() != "")
                    {
                         ImageData = (byte[])((DataRowView)((ListView)sender).SelectedItem)["Photo"];

                         using (MemoryStream strm = new MemoryStream(ImageData, 0, ImageData.Length))
                        {

                            strm.Write(ImageData, 0, ImageData.Length);

                            strm.Position = 0;

                            System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

                            BitmapImage bi = new BitmapImage();

                            bi.BeginInit();

                            MemoryStream ms = new MemoryStream();

                            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                            ms.Seek(0, SeekOrigin.Begin);

                            bi.StreamSource = ms;

                            bi.EndInit();

                            imgemp.Source = bi;
                        }
                    }
                    else
                    {
                        imgemp.Source = null;
                    }

                    txtrefno.Focus();
                    txtrefno.SelectAll();
                }
               
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void _Calendar_DisplayModeChanged(object sender, CalendarModeChangedEventArgs e)
        {
            try
            {
                if (_Calendar.DisplayMode == CalendarMode.Month)
                {
                    _Calendar.DisplayMode = CalendarMode.Year;
                }              
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void _Calendar_DisplayDateChanged(object sender, CalendarDateChangedEventArgs e)
        {
            try
            {
                clear();
                bind();             
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void _Calendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (Mouse.Captured is CalendarItem)
                {
                    Mouse.Capture(null);
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }      

        private void cmbCompanycode_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
                clear();
                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;
                Properties.Settings.Default.CompCode = cmbCompanycode.Text;
                Properties.Settings.Default.CompName = cmbcompname.Text;
                Properties.Settings.Default.Save();
                filterbind();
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
                clear();
                cmbCompanycode.SelectedValue = cmbcompname.SelectedValue;
                Properties.Settings.Default.CompCode = cmbCompanycode.Text;
                Properties.Settings.Default.CompName = cmbcompname.Text;
                Properties.Settings.Default.Save();
                filterbind();                
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void filterbind()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = objEM.getEmployeeDetails(Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                if(dt.Rows.Count>0)
                {
                lvStaffDetails.ItemsSource = "";
                lvStaffDetails.ItemsSource = dt.DefaultView;
                }
                else
                {
                    lvStaffDetails.ItemsSource = "";
                    lblid.Content = "0";
                    imgemp.Source = null;
                    ImageData = null;

                }

                dt = new DataTable();
                dt = ObjOrgBO.getcombobindDetails("GetPlantcombobinddet", cmbCompanycode.Text);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    //dr[0] = 0;
                    //dr[1] = "--- Select ---";
                    //dt.Rows.InsertAt(dr, 0);
                    cmbplant.ItemsSource = ((IListSource)dt).GetList();
                    cmbplant.DisplayMemberPath = "PlantName";
                    cmbplant.SelectedValuePath = "id";
                    // cmborgname.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private DataTable ExcelToDataTable(string qry, string strfilelocation)
        {
            OleDbConnection excelConn = new OleDbConnection();
            DataTable dtPatterns = new DataTable();
            try
            {

                DataSet ds = new DataSet();
                OleDbCommand excelCommand = new OleDbCommand();
                OleDbDataAdapter excelDataAdapter = new OleDbDataAdapter();
                string excelConnStr = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + strfilelocation + ";Extended Properties=Excel 12.0;Persist Security Info=False";
                excelConn = new OleDbConnection(excelConnStr);
                excelConn.Open();
                excelCommand = new OleDbCommand(qry, excelConn);
                excelDataAdapter.SelectCommand = excelCommand;
                excelDataAdapter.Fill(dtPatterns);
                //"dtPatterns.TableName = Patterns";    
                ds.Tables.Add(dtPatterns);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return new DataTable();
            }
            finally
            {
                excelConn.Close();
            }
            return dtPatterns;
        }

        private void btnstart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                webcam.Start();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnstop_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                webcam.Stop();
                imgemp.Source = null;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void lvStaffDetails_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (((DataRowView)((ListView)sender).SelectedItem) != null)
                {
                  
                    var Id = ((DataRowView)((ListView)sender).SelectedItem)["ID"].ToString();
                    lblid.Content = Id;

                    if (((DataRowView)((ListView)sender).SelectedItem)["Sex"].ToString() != "Male")
                    {
                        RdbFemale.IsChecked = true;
                    }
                    else
                    {
                        RdbMale.IsChecked = true;
                    }

                    if (((DataRowView)((ListView)sender).SelectedItem)["Photo"].ToString() != "")
                    {
                        ImageData = (byte[])((DataRowView)((ListView)sender).SelectedItem)["Photo"];

                        using (MemoryStream strm = new MemoryStream(ImageData, 0, ImageData.Length))
                        {

                            strm.Write(ImageData, 0, ImageData.Length);

                            strm.Position = 0;

                            System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

                            BitmapImage bi = new BitmapImage();

                            bi.BeginInit();

                            MemoryStream ms = new MemoryStream();

                            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                            ms.Seek(0, SeekOrigin.Begin);

                            bi.StreamSource = ms;

                            bi.EndInit();

                            imgemp.Source = bi;
                        }
                    }
                    else
                    {
                        imgemp.Source = null;
                    }
                    txtrefno.Focus();
                    txtrefno.SelectAll();
                }

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void txtrefno_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    DataSet ds = new DataSet();
                    ds = objMedMasBO.GetEmployeeDetailsBO(txtrefno.Text, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempid.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
                        {
                            RdbFemale.IsChecked = true;
                        }
                        else
                        {
                            RdbMale.IsChecked = true;
                        }
                        txtname.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        cmbplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                        txtagent.Text = ds.Tables[0].Rows[0]["Grade"].ToString();

                        if (ds.Tables[0].Rows[0]["Photo"].ToString() != "")
                        {
                            byte[] imageData = (byte[])ds.Tables[0].Rows[0]["Photo"];
                            using (MemoryStream strm = new MemoryStream(imageData, 0, imageData.Length))
                            {

                                strm.Write(imageData, 0, imageData.Length);

                                strm.Position = 0;

                                System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

                                BitmapImage bi = new BitmapImage();

                                bi.BeginInit();

                                MemoryStream ms = new MemoryStream();

                                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                                ms.Seek(0, SeekOrigin.Begin);

                                bi.StreamSource = ms;

                                bi.EndInit();

                                imgemp.Source = bi;
                            }
                        }
                        else
                        {
                            imgemp.Source = null;
                        }
                    }
                    else
                    {
                        clear();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    DataSet ds = new DataSet();
                    ds = objMedMasBO.GetEmployeeDetailsByIdBO(txtempid.Text, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempid.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
                        {
                            RdbFemale.IsChecked = true;
                        }
                        else
                        {
                            RdbMale.IsChecked = true;
                        }
                        txtname.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        cmbplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                        txtagent.Text = ds.Tables[0].Rows[0]["Grade"].ToString();

                        if (ds.Tables[0].Rows[0]["Photo"].ToString() != "")
                        {
                            byte[] imageData = (byte[])ds.Tables[0].Rows[0]["Photo"];
                            using (MemoryStream strm = new MemoryStream(imageData, 0, imageData.Length))
                            {

                                strm.Write(imageData, 0, imageData.Length);

                                strm.Position = 0;

                                System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

                                BitmapImage bi = new BitmapImage();

                                bi.BeginInit();

                                MemoryStream ms = new MemoryStream();

                                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                                ms.Seek(0, SeekOrigin.Begin);

                                bi.StreamSource = ms;

                                bi.EndInit();

                                imgemp.Source = bi;
                            }
                        }
                        else
                        {
                            imgemp.Source = null;
                        }
                    }
                    else
                    {
                        clear();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void cmbCompanycode_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                clear();
                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;
                Properties.Settings.Default.CompCode = cmbCompanycode.Text;
                Properties.Settings.Default.CompName = cmbcompname.Text;
                Properties.Settings.Default.Save();
                filterbind();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnPhoto_Click(object sender, RoutedEventArgs e)
        {
            //return;
            if (Conn.State == ConnectionState.Closed)
            {
                Conn.Open();
            }

            SqlCommand cd = new SqlCommand("select emp_id,Cast(isnull(Ref_No,0) as decimal(18)) as refNO,companycode,companyname from tbl_EmployeeMaster where CompanyCode='Nellore' order by refno", Conn);
            cd.ExecuteNonQuery();
            SqlDataReader dr = cd.ExecuteReader();
            SqlCommand command = Conn.CreateCommand();
            //dr.Read();
            while (dr.Read())
            {
                //MessageBox.Show( @"E:\Gamesa_" +  dr[2].ToString() + "\\" + dr[1].ToString() + ".Jpg");

                string filename = @"E:\SGRE_" + dr[2].ToString() + "_Edited\\" + dr[1].ToString() + ".Jpg";
                ImageSourceConverter isc = new ImageSourceConverter();
                if (File.Exists(filename))
                {
                imgemp.SetValue(Image.SourceProperty, isc.ConvertFromString(filename));
                ImageData = ReadFile(filename);
                command = Conn.CreateCommand();
                command.CommandText = "Update tbl_EmployeeMaster set photo=@phot where emp_id=@empid and Ref_no=@Ref_no and CompanyName=@companyname";

                command.Parameters.AddWithValue("@phot", ImageData);
                command.Parameters.AddWithValue("@empid", dr[0].ToString());
                command.Parameters.AddWithValue("@Ref_no", dr[1].ToString());
                command.Parameters.AddWithValue("@companyname", dr[3].ToString());
                command.ExecuteNonQuery();
                }
            }
            
                //DataTable dt = new DataTable();
                //SqlCommand cmd = new SqlCommand("select * from tempempelig order by empid", Conn);
                //SqlDataReader dr = cmd.ExecuteReader();
                ////dt.Load(myReader);
                //dr.Read();
                //{
                //    MessageBox.Show(dt.Rows[1].ToString());
                //}
        
        }

        void cmbplant_KeyDown(object sender, KeyEventArgs e)
        {
            
            try
            {
                if (e.Key == Key.Return)
                {
                    BtnSave_Click(sender, e);
                    txtrefno.Focus();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }      
     
    }
}
