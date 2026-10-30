using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MedicalRecord.Bussiness_Logic;
using System.Data;
using System.IO;
using System.ComponentModel;
using System.Data.OleDb;
using Microsoft.Reporting.WinForms;
using System.Threading;
using AForge.Video;
using AForge.Video.DirectShow;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace MedicalRecord.Presentation.UserControls
{

    /// <summary>
    /// Interaction logic for SearchUserControl.xaml
    /// </summary>
    /// 

    public partial class SearchUserControl : UserControl
    {

        EmployeeMasterBO objEM = new EmployeeMasterBO();
        MedicalMasterBO objMedMasBO = new MedicalMasterBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        clsPrint objprint = new clsPrint();
        //BitmapImage bi = new BitmapImage();
        //bool webexists = false;
        byte[] ImgData = null;
        string EmpID = string.Empty;
        string BarNo = string.Empty;
        string area = string.Empty;
        string grad = string.Empty;
        string eligibility = string.Empty;
        VideoCaptureDevice LocalWebCam;
        public FilterInfoCollection LoaclWebCamsCollection;


        private Dictionary<string, object> _items;
        private Dictionary<string, object> _selectedItems;

        public Dictionary<string, object> Items
        {
            get
            {
                return _items;
            }
            set
            {
                _items = value;

            }
        }
        public Dictionary<string, object> SelectedItems
        {
            get
            {
                return _selectedItems;
            }
            set
            {
                _selectedItems = value;

            }
        }

        void Cam_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                System.Drawing.Image img = (Bitmap)eventArgs.Frame.Clone();

                MemoryStream ms = new MemoryStream();
                img.Save(ms, ImageFormat.Bmp);
                ms.Seek(0, SeekOrigin.Begin);
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = ms;
                bi.EndInit();

                bi.Freeze();
                Dispatcher.BeginInvoke(new ThreadStart(delegate
                {
                    imgemp.Source = bi;
                }));
            }
            catch (Exception ex)
            {
            }
        }

        public SearchUserControl()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            //txtempno.Focus();
            EmpMasUsrContMultiSelCmb();
            //lbldate.Content = DateTime.Now.ToString();
            timmer();
        }
        public void EmpMasUsrContMultiSelCmb()
        {
            //Items = new Dictionary<string, object>();
            //Items.Add("BACK PAIN", " 1");
            //Items.Add("BODY PAIN", " 2");
            //Items.Add("CHEST PAIN", " 3");
            //Items.Add("CHOLESTROL", " 4");
            //Items.Add("COLD AND COUGH", " 5");
            //Items.Add("DIABETIES ON MEDICATION", " 6");
            //Items.Add("DIABETIES ON NON MEDICATION", " 7");
            //Items.Add("EYE PROBLEM", " 8");
            //Items.Add("FEVER", " 9");
            //Items.Add("GASTRITIS", " 10");
            //Items.Add("HEAD ACHE", " 11");
            //Items.Add("EAR PROBLEM", " 12");
            //Items.Add("HYPERTENSION ON MEDICATION", " 13");
            //Items.Add("HYPERTENSION ON NON MEDICATION", " 14");
            //Items.Add("IRREGULAR PERIODS ON MEDICATION", " 15");
            //Items.Add("IRREGULAR PERIODS ON NON MEDICATION", " 16");
            //Items.Add("LEGPAIN/KNEE-JOINT PAIN", " 17");
            //Items.Add("NECK PAIN", " 18");
            //Items.Add("SHOULDER PAIN", " 19");
            //Items.Add("STOMACH PAIN", " 20");
            //Items.Add("TYROID ON MEDICATION", " 21");
            //Items.Add("TYROID ON NON MEDICATION", " 22");
            //Items.Add("WHEEZING", " 23");
            //Items.Add("ASTHMA ON MEDICATION", " 23");
            //Items.Add("ASTHMA ON NON MEDICATION", " 24");
            //Items.Add("NOSE BLEEDING", " 25");
            //Items.Add("SINUS ON MEDICATION", " 26");
            //Items.Add("SINUS ON NON MEDICATION", " 27");
            //Items.Add("PILES", " 28");
            //Items.Add("ACIDITY", " 29");
            //Items.Add("ULCER", " 30");
            //Items.Add("HAND PAIN LEFT", " 31");
            //Items.Add("HAND PAIN RIGHT", " 32");
            //Items.Add("BONE PAIN", " 33");
            //Items.Add("NERVOUS DISORDER", " 34");
            //Items.Add("SHIVERING", " 35");




            //SelectedItems = new Dictionary<string, object>();

            //txtpresenting.ItemsSource = Items;
            //txtpresenting.SelectedItems = SelectedItems;
        }
        public void PhotoConv()
        {
            using (MemoryStream strm = new MemoryStream(ImgData, 0, ImgData.Length))
            {

                strm.Write(ImgData, 0, ImgData.Length);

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
        public void PhotoGetPrevDB()
        {
            SqlConnection connhd = new SqlConnection();
            //connhd.ConnectionString = "Data Source=./;Initial Catalog=AmaraRaja2017;Integrated Security=True";
            //connhd.ConnectionString = "Data Source=DESKTOP-784T5FP\\SQLEXPRESS;Initial Catalog=Amararaja2017;User ID=sa;Password=admin123";
            connhd.ConnectionString = "Data Source=DESKTOP-I9D3GU3\\SQLEXPRESS;Initial Catalog=Amararaja2017;User ID=sa;Password=admin123";
            //Data Source=DESKTOP-I9D3GU3\SQLEXPRESS;Initial Catalog=Amararaja2018;User ID=sa;Password=admin123
            //Data Source=./;Initial Catalog=AmaraRaja2018;Integrated Security=True
            connhd.Open();
            SqlDataAdapter dahd = new SqlDataAdapter();
            DataSet dshd = new DataSet();
            DataTable dthd = new DataTable();

            dahd.SelectCommand = new SqlCommand(@"SELECT *  FROM tbl_EmployeeMaster where Emp_ID='" + txtempno.Text + "'", connhd);
            dahd.Fill(dshd, "tbl_EmployeeMaster");
            dthd = dshd.Tables["tbl_EmployeeMaster"];

            if ((dshd.Tables[0].Rows.Count > 0) && (dshd.Tables[0].Rows[0]["photo"].ToString() != ""))
            {
                ImgData = (byte[])dshd.Tables[0].Rows[0]["Photo"];
                PhotoConv();
                connhd.Close();
            }
            else
            {
                imgemp.Source = null;
            }
        }

        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoaclWebCamsCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            LocalWebCam = new VideoCaptureDevice(LoaclWebCamsCollection[0].MonikerString);
            LocalWebCam.NewFrame += new NewFrameEventHandler(Cam_NewFrame);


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
            //    EmpID = "";
            //    txtKsheet.Text = "";
            //    lblid.Content = "0";
            //    lblPid.Content = "0";
            //    txtempno.Text = "";
            //    txtage.Text = "";
            //    txtexperience.Text = "";
            //    txtempame.Text = "";
            //    txtsex.Text = "Male";
            //    txtagentplant.Text = "";
            //    // txtrefno.Text = "";               
            //    txtdept.Text = "";
            //    txtgrade.Text = "";
            //    //LocalWebCam.Stop();
            //    imgemp.Source = null;
            //    ImgData = null;

            //    cmbmaritalstatus.Text = "MARRIED";
            //    txtnoofchildrens.Text = "";

            //    cmbcigarettes.Text = "No";
            //    cmbdiet.Text = "NON VEG";
            //    cmbalcohol.Text = "No";
            //    cmbtobacco.Text = "No";

            //    txtpresenting.Text = "";
            //    txtpresentmed.Text = "NIL";
            //    txtallergic.Text = "NIL";
            //    txtobstric.Text = "NIL";

            //    /*Family History*/
            //    cmbfatasthma.Text = "NO";
            //    cmbfathypertension.Text = "NO";
            //    cmbfatDiabetes.Text = "NO";
            //    cmbfatheartdisease.Text = "NO";
            //    // cmbfatepilepsy.Text = "NO";
            //    //cmbfatcancer.Text = "NO";
            //    cmbfatstroke.Text = "NO";
            //    cmbMotasthma.Text = "NO";
            //    cmbMothypertension.Text = "NO";
            //    cmbMotDiabetes.Text = "NO";
            //    cmbmotheartdisease.Text = "NO";
            //    //cmbMotepilepsy.Text = "NO";
            //    //cmbMotcancer.Text = "NO";
            //    cmbMotstroke.Text = "NO";
            //    cmbBroasthma.Text = "NO";
            //    cmbBrohypertension.Text = "NO";
            //    cmbbroDiabetes.Text = "NO";
            //    cmbBroheartdisease.Text = "NO";
            //    //cmbbroepilepsy.Text = "NO";
            //    //cmbbrocancer.Text = "NO";
            //    cmbBrostroke.Text = "NO";
            //    cmbsisasthma.Text = "NO";
            //    cmbSishypertension.Text = "NO";
            //    cmbsisDiabetes.Text = "NO";
            //    cmbsisheartdisease.Text = "NO";
            //    //cmbsisepilepsy.Text = "NO";
            //    //cmbsiscancer.Text = "NO";
            //    cmbsisstroke.Text = "NO";
            //    TxtPwd.Visibility = Visibility.Hidden;
            //    btnPrint.Visibility = Visibility.Hidden;

            //    LBLELIGIBLE.Visibility = Visibility.Hidden;
            //    dispatcherTimer.Stop();
            //    EmpMasUsrContMultiSelCmb();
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

        private void txtempno_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (txtempno.Text.Trim() == "")
                {
                    return;
                }
         
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select * from tbl_abnormal where emp_id like '%" + txtempno.Text.Trim() + "%' order by lastname,department,emp_id";
                //Ref_No='" + txtempno.Text.Trim() + "'"
                cmd.Connection = Conn;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("tbl_abnormal");
                da.Fill(dt);

                Dg1.ItemsSource = dt.DefaultView;
                //lblid.Content = "0";
                //if (txtempno.Text.Length < 14)
                //{
                //    EmpID = txtempno.Text;
                //    BarNo = "0";
                //    return;
                //}
                //else
                //{
                //    EmpID = "";
                //    BarNo = txtempno.Text;
                //    //RefID = txtempno.Text;
                //    lbldate.Content = DateTime.Now.ToString();

                //    DataSet ds = new DataSet();
                //    ds = objMedMasBO.GetEmployeeDetailsBO(txtempno.Text, 0, 0, cmbCompanycode.Text);
                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        if (ds.Tables[0].Rows[0]["Year"].ToString() != "")
                //        {
                //            lbldate.Content = Convert.ToDateTime(ds.Tables[0].Rows[0]["Year"].ToString());
                //        }
                //        else
                //        {
                //            lbldate.Content = DateTime.Now;
                //        }
                //        lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
                //        txtKsheet.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //        EmpID = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                //        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                //        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                //        if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
                //        {
                //            txtsex.Text = "Female";
                //        }
                //        else
                //        {
                //            txtsex.Text = "Male";
                //        }
                //        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                //        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                //        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                //        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                //        txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();
                //        cmbcompname.Text = ds.Tables[0].Rows[0]["companyname"].ToString();
                //        cmbCompanycode.Text = ds.Tables[0].Rows[0]["companycode"].ToString();
                //        cmbTitle.Text = ds.Tables[0].Rows[0]["Title"].ToString();
                //        area = ds.Tables[0].Rows[0]["area"].ToString();
                //        eligibility = ds.Tables[0].Rows[0]["Eligibility"].ToString();
                //        LBLELIGIBLE.Visibility = Visibility.Hidden;
                //        dispatcherTimer.Stop();
                //        if (eligibility == "NOT ELIGIBLE")
                //        {
                //            Utilities.ConfirmMessage("This person is not elgible for this camp! Do you want to continue?");
                //            if (Utilities.CMessage == "No")
                //            {
                //                clear();
                //            }

                //            else
                //            {
                //                dispatcherTimer.Start();

                //            }

                //        }
                //        grad = ds.Tables[0].Rows[0]["gra"].ToString();
                //        if (ds.Tables[0].Rows[0]["photo"].ToString() != "")
                //        {
                //            ImgData = (byte[])ds.Tables[0].Rows[0]["Photo"];

                //            PhotoConv();
                //        }

                //        else
                //        {

                //            PhotoGetPrevDB();
                //        }

                //        DataTable dt = new DataTable();
                //        dt = objMedMasBO.GetPersonalDetails(EmpID, "", "GetDetailsByEmpId", DateTime.Now, cmbCompanycode.Text);
                //        if (dt.Rows.Count > 0)
                //        {
                //            lblPid.Content = ds.Tables[0].Rows[0]["id"].ToString();
                //            txtempno.Text = dt.Rows[0]["Emp_Id"].ToString();
                //            txtKsheet.Text = dt.Rows[0]["Ref_No"].ToString();

                //            cmbmaritalstatus.Text = dt.Rows[0]["Marital_Status"].ToString();
                //            cmbcigarettes.Text = dt.Rows[0]["Cigarettes"].ToString();
                //            txtpresenting.Text = dt.Rows[0]["Presenting_Complaints"].ToString();
                //            txtallergic.Text = dt.Rows[0]["AllergicTo"].ToString();

                //            txtnoofchildrens.Text = dt.Rows[0]["No_of_Childrens"].ToString();
                //            cmbtobacco.Text = dt.Rows[0]["Tobacco_snuff"].ToString();
                //            txtpresentmed.Text = dt.Rows[0]["Present_Medications"].ToString();
                //            cmbdiet.Text = dt.Rows[0]["Diet"].ToString();
                //            cmbalcohol.Text = dt.Rows[0]["Alcohol"].ToString();
                //            txtobstric.Text = dt.Rows[0]["Obstric_Menstrual_History"].ToString();
                //            cmbfatasthma.Text = dt.Rows[0]["FATHER_ASTHMA"].ToString();
                //            cmbfathypertension.Text = dt.Rows[0]["FATHER_HYPERTENSION"].ToString();
                //            cmbfatDiabetes.Text = dt.Rows[0]["FATHER_DIABETES"].ToString();
                //            cmbfatheartdisease.Text = dt.Rows[0]["FATHER_HEART_DISEASE"].ToString();
                //            cmbfatstroke.Text = dt.Rows[0]["FATHER_STROKE"].ToString();
                //            cmbMotasthma.Text = dt.Rows[0]["MOTHER_ASTHMA"].ToString();
                //            cmbMothypertension.Text = dt.Rows[0]["MOTHER_HYPERTENSION"].ToString();
                //            cmbMotDiabetes.Text = dt.Rows[0]["MOTHER_DIABETES"].ToString();
                //            cmbmotheartdisease.Text = dt.Rows[0]["MOTHER_HEART_DISEASE"].ToString();
                //            cmbMotstroke.Text = dt.Rows[0]["MOTHER_STROKE"].ToString();
                //            cmbBroasthma.Text = dt.Rows[0]["BROTHER_ASTHMA"].ToString();
                //            cmbBrohypertension.Text = dt.Rows[0]["BROTHER_HYPERTENSION"].ToString();
                //            cmbbroDiabetes.Text = dt.Rows[0]["BROTHER_DIABETES"].ToString();
                //            cmbBroheartdisease.Text = dt.Rows[0]["BROTHER_HEART_DISEASE"].ToString();
                //            cmbBrostroke.Text = dt.Rows[0]["BROTHER_STROKE"].ToString();
                //            cmbsisasthma.Text = dt.Rows[0]["SISTER_ASTHMA"].ToString();
                //            cmbSishypertension.Text = dt.Rows[0]["SISTER_HYPERTENSION"].ToString();
                //            cmbsisDiabetes.Text = dt.Rows[0]["SISTER_DIABETES"].ToString();
                //            cmbsisheartdisease.Text = dt.Rows[0]["SISTER_HEART_DISEASE"].ToString();
                //            cmbsisstroke.Text = dt.Rows[0]["SISTER_STROKE"].ToString();
                //        }
                //    }
                //    else
                //    {
                //        clear();
                //    }

                //}

                //int eAge = 0;

                //eAge = Convert.ToInt32(txtage.Text);

                ////if ((eAge > 35 && eAge <= 45 && area == "office") || grad == "AT" || grad == "TT" || grad == "TAT" || grad == "GET" || grad == "MT")
                ////{
                ////    Utilities.ConfirmMessage("This person is not elgible for this camp! Do you want to continue?");
                ////    if (Utilities.CMessage == "No")
                ////    {
                ////        clear();
                ////    }                    
                ////}
                //LBLELIGIBLE.Visibility = Visibility.Hidden;
                //dispatcherTimer.Stop();
                //if (eligibility == "NOT ELIGIBLE")
                //{
                //    Utilities.ConfirmMessage("This person is not elgible for this camp! Do you want to continue?");
                //    if (Utilities.CMessage == "No")
                //    {
                //        clear();
                //    }

                //    else
                //    {
                //        dispatcherTimer.Start();

                //    }

                //}

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
        public void timmer()
        {

            dispatcherTimer.Tick += dispatcherTimer_Tick;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
            dispatcherTimer.Start();

        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            //if (LBLELIGIBLE.Visibility == Visibility.Visible)
            //{
            //    LBLELIGIBLE.Visibility = Visibility.Hidden;
            //}
            //else
            //{
            //    LBLELIGIBLE.Visibility = Visibility.Visible;
            //}
                       
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                bool result = false;

                if (txtKsheet.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Case Sheet No");
                    txtKsheet.Focus();
                    return;
                }
                if (txtKsheet.Text.Trim() == "0")
                {
                    Utilities.Message("Please enter Case Sheet No");
                    txtKsheet.Focus();
                    return;
                }
                if (txtempno.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Emp No");
                    txtempno.Focus();
                    return;
                }
                if (txtempno.Text.Trim() == "0")
                {
                    Utilities.Message("Please enter Emp No");
                    txtempno.Focus();
                    return;
                }
                
                if (txtempame.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Name");
                    txtempame.Focus();
                    return;
                } 

                //if (txtagentplant.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Plant");
                //    txtagentplant.Focus();
                //    return;
                //}
                
                //if (txtgrade.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Grade");
                //    txtgrade.Focus();
                //    return;
                //}
                


                //if (txtKsheet.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Refno");
                //    txtKsheet.Focus();
                //    return;
                //}

                //if (txtempno.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Emp Id");
                //    txtempno.Focus();
                //    return;
                //}
                //if (txtempame.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter name");
                //    txtempame.Focus();
                //    return;
                //}
                //string gender = "";
                //if (txtsex.Text == "Male")
                //{
                //    gender = "Male";
                //}
                //else
                //{
                //    gender = "Female";
                //}

                //if (txtnoofchildrens.Text.Length > 1)
                //{
                //    Utilities.Message("Please Check No.of Childrens");
                //    txtnoofchildrens.Focus();
                //    return;
                //}

                



                //foreach (Control C in this.Controls)
                //{
                //    if (C.GetType() == typeof(System.Windows.Forms.TextBox))
                //    {
                //        C.TextChanged += new EventHandler(C_TextChanged);
                //    }
                //}

                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                SqlCommand cd = new SqlCommand("select Emp_ID from tbl_EmployeeMaster where Ref_No='" + txtKsheet.Text.Trim() + "'", Conn);

                SqlDataReader dr = cd.ExecuteReader();

                if (dr.Read())
                {
                    string cs = dr[0].ToString();
                    if (cs != "")
                    {
                        MessageBox.Show("Case Sheet no already exist. Unable Save");
                        lblid.Content = "0";
                        //txtKsheet.Text = "";
                        txtKsheet.Focus();
                        Conn.Close();
                        return;
                    }

                }
                Conn.Close();


                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                SqlCommand cda = new SqlCommand("select Emp_ID from tbl_PersonalDetails where emp_id='" + txtempno.Text.Trim() + "' or ref_no='" + txtKsheet.Text.Trim() + "'", Conn);

                SqlDataReader dra = cda.ExecuteReader();

                if (dra.Read())
                {
                    string csa = dra[0].ToString();
                    if (csa != "")
                    {
                        MessageBox.Show("Emp ID already exist. Unable Save");
                        lblid.Content = "0";
                        //txtKsheet.Text = "";
                        txtempno.Focus();
                        Conn.Close();
                        return;
                    }

                }
                Conn.Close();
                if (lblid.Content.ToString() == "0")
                {
                    BarNo = txtKsheet.Text.Trim();
                    //objEM.SaveEmployeeDetails(cmbcompname.Text, cmbCompanycode.Text, txtKsheet.Text, txtdept.Text, txtempame.Text, gender, txtagentplant.Text, txtempno.Text, txtgrade.Text, txtage.Text, cmbTitle.Text, "", "", "", "", "", ImgData, txtexperience.Text, Convert.ToDateTime(lbldate.Content), BarNo, "ELIGIBLE");

                }
                else if (lblid.Content.ToString() != "0")
                {
                    if (BarNo == "")
                    {
                        //objEM.UpdateEmployeeDetails(cmbcompname.Text, lblid.Content.ToString(), cmbCompanycode.Text, txtKsheet.Text, txtdept.Text, txtempame.Text, gender, txtagentplant.Text, txtempno.Text, txtgrade.Text, txtage.Text, cmbCompanycode.Text, ImgData, txtexperience.Text, Convert.ToDateTime(lbldate.Content), BarNo);
                    }
                    else
                    {
                        //objEM.UpdateEmployeeDetailsBarcode(cmbcompname.Text, lblid.Content.ToString(), cmbCompanycode.Text, txtKsheet.Text, txtdept.Text, txtempame.Text, gender, txtagentplant.Text, EmpID, txtgrade.Text, txtage.Text, cmbCompanycode.Text, ImgData, txtexperience.Text, Convert.ToDateTime(lbldate.Content), BarNo);
                    }
                }

                if (lblPid.Content.ToString() == "0")
                {
                    //result = objMedMasBO.MedPersonalDetailsInsertionBO(txtKsheet.Text, EmpID, cmbmaritalstatus.Text, cmbcigarettes.Text,
                    //   txtpresenting.Text, txtallergic.Text, txtnoofchildrens.Text, cmbtobacco.Text,
                    //   txtpresentmed.Text, cmbdiet.Text, cmbalcohol.Text, txtobstric.Text,
                    //    cmbfatasthma.Text, cmbfathypertension.Text, cmbfatDiabetes.Text, cmbfatheartdisease.Text, cmbfatstroke.Text,
                    //   cmbMotasthma.Text, cmbMothypertension.Text, cmbMotDiabetes.Text, cmbmotheartdisease.Text, cmbMotstroke.Text, cmbBroasthma.Text,
                    //   cmbBrohypertension.Text, cmbbroDiabetes.Text, cmbBroheartdisease.Text, cmbBrostroke.Text, cmbsisasthma.Text, cmbSishypertension.Text,
                    //   cmbsisDiabetes.Text, cmbsisheartdisease.Text, cmbsisstroke.Text,
                    //   cmbcompname.Text, cmbCompanycode.Text, Convert.ToDateTime(lbldate.Content));

                }
                else
                {
                    //result = objMedMasBO.MedPersonalDetailsUpdationBO(txtKsheet.Text, EmpID, cmbmaritalstatus.Text, cmbcigarettes.Text,
                    //   txtpresenting.Text, txtallergic.Text, txtnoofchildrens.Text, cmbtobacco.Text,
                    //   txtpresentmed.Text, cmbdiet.Text, cmbalcohol.Text, txtobstric.Text,
                    //    cmbfatasthma.Text, cmbfathypertension.Text, cmbfatDiabetes.Text, cmbfatheartdisease.Text, cmbfatstroke.Text,
                    //   cmbMotasthma.Text, cmbMothypertension.Text, cmbMotDiabetes.Text, cmbmotheartdisease.Text, cmbMotstroke.Text, cmbBroasthma.Text,
                    //   cmbBrohypertension.Text, cmbbroDiabetes.Text, cmbBroheartdisease.Text, cmbBrostroke.Text, cmbsisasthma.Text, cmbSishypertension.Text,
                    //   cmbsisDiabetes.Text, cmbsisheartdisease.Text, cmbsisstroke.Text,
                    //   cmbcompname.Text, cmbCompanycode.Text, Convert.ToDateTime(lbldate.Content));
                }
                //rptviewerKpPrint.Visibility = Visibility.Visible;


                //updateinout(txtKsheet.Text, txtempno.Text, Convert.ToDateTime(lbldate.Content).ToString());



                if (txtempno.Text.Substring(0, 2) == "CL")
                {
                    Utilities.Message("1.Please Inform system admin for LFT, Location, Area");
                    //return;
                }

                GeneralDetbind();
                objprint = new clsPrint();
                objprint.Export(reportViewer.LocalReport);
                objprint.Print();
                objprint.Dispose();
                clear();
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
                if (txtKsheet.Text.Trim() == "")
                {
                    Utilities.Message("Please enter Case Sheet No");
                    txtKsheet.Focus();
                    return;
                }
                if (txtKsheet.Text.Trim() == "0")
                {
                    Utilities.Message("Please enter Case Sheet No");
                    txtKsheet.Focus();
                    return;
                }
                //if (txtempno.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Emp No");
                //    txtempno.Focus();
                //    return;
                //}
                //if (txtempno.Text.Trim() == "0")
                //{
                //    Utilities.Message("Please enter Emp No");
                //    txtempno.Focus();
                //    return;
                //}
                //if (cmbTitle.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Emp Title (Mr.,Mrs.,Ms)");
                //    cmbTitle.Focus();
                //    return;
                //}
                //if (txtempame.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Name");
                //    txtempame.Focus();
                //    return;
                //} if (txtage.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Age");
                //    txtage.Focus();
                //    return;
                //}
                //if (txtsex.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Sex");
                //    txtsex.Focus();
                //    return;
                //}
                //if (txtagentplant.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Plant");
                //    txtagentplant.Focus();
                //    return;
                //}
                //if (txtexperience.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Experience");
                //    txtexperience.Focus();
                //    return;
                //}

                //if (txtdept.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Department");
                //    txtdept.Focus();
                //    return;
                //}
                //if (txtgrade.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Grade");
                //    txtgrade.Focus();
                //    return;
                //}
                //if (cmbmaritalstatus.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Marital Status");
                //    cmbmaritalstatus.Focus();
                //    return;
                //}
                //if (cmbdiet.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Diet");
                //    cmbdiet.Focus();
                //    return;
                //}
                //if (cmbcigarettes.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Cigarettes");
                //    cmbcigarettes.Focus();
                //    return;
                //}
                //if (cmbtobacco.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Tobacco snuff");
                //    cmbtobacco.Focus();
                //    return;
                //}
                //if (cmbalcohol.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Alcohol");
                //    cmbalcohol.Focus();
                //    return;
                //}
                //if (txtpresentmed.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Present Medications");
                //    txtpresentmed.Focus();
                //    return;
                //}

                //if (txtobstric.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Obstric/Mensrual History");
                //    txtobstric.Focus();
                //    return;
                //}
                //if (txtallergic.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Allergic To");
                //    txtallergic.Focus();
                //    return;
                //}
                //if (cmbfatasthma.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Father Asthma");
                //    cmbfatasthma.Focus();
                //    return;
                //}
                //if (cmbfathypertension.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Father Hypertension");
                //    cmbfathypertension.Focus();
                //    return;
                //}
                //if (cmbfatDiabetes.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Father Diabetes");
                //    cmbfatDiabetes.Focus();
                //    return;
                //}
                //if (cmbfatheartdisease.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Father Heartdisease");
                //    cmbfatheartdisease.Focus();
                //    return;
                //}
                //if (cmbfatstroke.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Father Stroke");
                //    cmbfatstroke.Focus();
                //    return;
                //}
                //if (cmbMotasthma.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Mother Asthma");
                //    cmbMotasthma.Focus();
                //    return;
                //}
                //if (cmbMothypertension.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Mother Hypertension");
                //    cmbMothypertension.Focus();
                //    return;
                //}
                //if (cmbMotDiabetes.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Mother Diabetes");
                //    cmbMotDiabetes.Focus();
                //    return;
                //}
                //if (cmbmotheartdisease.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Mother Heartdisease");
                //    cmbmotheartdisease.Focus();
                //    return;
                //}
                //if (cmbMotstroke.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Mother Stroke");
                //    cmbMotstroke.Focus();
                //    return;
                //}


                //if (txtKsheet.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Refno");
                //    txtKsheet.Focus();
                //    return;
                //}

                //if (txtempno.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter Emp Id");
                //    txtempno.Focus();
                //    return;
                //}
                //if (txtempame.Text.Trim() == "")
                //{
                //    Utilities.Message("Please enter name");
                //    txtempame.Focus();
                //    return;
                //}
                //string gender = "";
                //if (txtsex.Text == "Male")
                //{
                //    gender = "Male";
                //}
                //else
                //{
                //    gender = "Female";
                //}

                //if (txtnoofchildrens.Text.Length > 1)
                //{
                //    Utilities.Message("Please Check No.of Childrens");
                //    txtnoofchildrens.Focus();
                //    return;
                //}


                //foreach (Control C in this.Controls)
                //{
                //    if (C.GetType() == typeof(System.Windows.Forms.TextBox))
                //    {
                //        C.TextChanged += new EventHandler(C_TextChanged);
                //    }
                //}



                ImgData = Helper.SaveImageCapture((BitmapSource)imgemp.Source, txtKsheet.Text);
                //BtnSave_Click(sender, e);
                //LocalWebCam.Stop();
                imgemp.Source = null;
                txtKsheet.Text = (Convert.ToInt64(txtKsheet.Text) + 1).ToString();
                txtKsheet.Focus();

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
                    imgemp.SetValue(System.Windows.Controls.Image.SourceProperty, isc.ConvertFromString(filename));
                    ImgData = ReadFile(filename);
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
                // ImgData = null;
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
                            ImgData = null;
                            //objEM.SaveEmployeeDetails(dr["CompanyName"].ToString(), dr["CompanyCode"].ToString(), dr["Ref_No"].ToString(), dr["Department"].ToString(), dr["Name"].ToString(), dr["Sex"].ToString(), dr["Plant"].ToString(), dr["Emp_ID"].ToString(), dr["Grade"].ToString(), dr["Age"].ToString(), dr["Title"].ToString(), dr["bloodgroup"].ToString(), dr["Area"].ToString(), dr["Branch"].ToString(), dr["Division"].ToString(), dr["Designation"].ToString(), ImgData, dr["Experience"].ToString(), Convert.ToDateTime(lbldate.Content), dr["CardNo"].ToString(), dr["Eligibility"].ToString());
                        }
                        if (Conn.State == ConnectionState.Closed)
                        {
                            Conn.Open();
                        }
                        SqlCommand cd = new SqlCommand("update tbl_EmployeeMaster set YEAR= NULL", Conn);
                        cd.ExecuteNonQuery();
                        Conn.Close();
                        Utilities.Message("Imported Successfully..!");
                    }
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
                string FileName = "Details" + Convert.ToString(DateTime.Now.ToString("ddMMyyyy hhmmss tt"));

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
                dt1 = objEM.getEmployeeDetails(0, 0, cmbCompanycode.Text);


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
                // _Calendar.SelectedDate = DateTime.Now;
                clear();
                bindcombo();
                cmbCompanycode.Text = Properties.Settings.Default.CompCode;
                cmbcompname.Text = Properties.Settings.Default.CompName;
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

        private void cmbCompanycode_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
                clear();
                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;
                Properties.Settings.Default.CompCode = cmbCompanycode.Text;
                Properties.Settings.Default.CompName = cmbcompname.Text;
                Properties.Settings.Default.Save();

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
                LocalWebCam.Start();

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

                LocalWebCam.Stop();
                Utilities.Message("Camera Stopped. Previous Photo will Display");
                //imgemp.Source = null;
                PhotoConv();

            }

            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        //private void txtrefno_KeyDown(object sender, KeyEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
        //        {
        //             DataSet ds = new DataSet();
        //            ds = objMedMasBO.GetEmployeeDetailsBO(txtrefno.Text,0 , 0, cmbCompanycode.Text);
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                if (ds.Tables[0].Rows[0]["Year"].ToString()!="")
        //                {
        //                lbldate.Content = Convert.ToDateTime(ds.Tables[0].Rows[0]["Year"].ToString());
        //                }
        //                else
        //                {
        //                    lbldate.Content = DateTime.Now;
        //                }
        //                lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
        //                //txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
        //                txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
        //                txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
        //                if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
        //                {
        //                   txtsex.Text="Female";
        //                }
        //                else
        //                {
        //                    txtsex.Text="Male";
        //                }
        //                txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
        //                txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
        //                txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
        //                txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
        //                txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();                       
        //                if (ds.Tables[0].Rows[0]["Photo"].ToString() != "")
        //                {
        //                    byte[] ImgData = (byte[])ds.Tables[0].Rows[0]["Photo"];
        //                    using (MemoryStream strm = new MemoryStream(ImgData, 0, ImgData.Length))
        //                    {

        //                        strm.Write(ImgData, 0, ImgData.Length);

        //                        strm.Position = 0;

        //                        System.Drawing.Image img = System.Drawing.Image.FromStream(strm);

        //                        BitmapImage bi = new BitmapImage();

        //                        bi.BeginInit();

        //                        MemoryStream ms = new MemoryStream();

        //                        img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

        //                        ms.Seek(0, SeekOrigin.Begin);

        //                        bi.StreamSource = ms;

        //                        bi.EndInit();

        //                        imgemp.Source = bi;
        //                    }                            
        //                }
        //                else
        //                {
        //                    imgemp.Source = null;
        //                }
        //                MoveToNextUIElement(e);
        //            }
        //            else
        //            {
        //                Utilities.Message("No Record Found..!");
        //                clear();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
        //    }

        //}

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                //{
                //    if (txtempno.Text.Length < 14)
                //    {

                //        EmpID = "";
                //        BarNo = txtempno.Text;
                //        //RefID = txtempno.Text;
                //        lbldate.Content = DateTime.Now.ToString();

                //        DataSet ds = new DataSet();
                //        ds = objMedMasBO.GetEmployeeDetailsByIdBO(txtempno.Text, 0, 0, cmbCompanycode.Text);
                //        if (ds.Tables[0].Rows.Count > 0)
                //        {
                //            EmpID = txtempno.Text;
                //            BarNo = "";
                //            if (ds.Tables[0].Rows[0]["Year"].ToString() != "")
                //            {
                //                lbldate.Content = Convert.ToDateTime(ds.Tables[0].Rows[0]["Year"].ToString());
                //            }
                //            else
                //            {
                //                lbldate.Content = DateTime.Now;
                //            }
                //            lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
                //            txtKsheet.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //            //txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //            txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                //            txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                //            if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
                //            {
                //                txtsex.Text = "Female";
                //            }
                //            else
                //            {
                //                txtsex.Text = "Male";
                //            }
                //            txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                //            txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                //            txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                //            txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                //            txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();
                //            cmbcompname.Text = ds.Tables[0].Rows[0]["companyname"].ToString();
                //            cmbCompanycode.Text = ds.Tables[0].Rows[0]["companycode"].ToString();
                //            cmbTitle.Text = ds.Tables[0].Rows[0]["Title"].ToString();
                //            area = ds.Tables[0].Rows[0]["area"].ToString();
                //            grad = ds.Tables[0].Rows[0]["gra"].ToString();
                //            eligibility = ds.Tables[0].Rows[0]["Eligibility"].ToString();
                //            if (ds.Tables[0].Rows[0]["photo"].ToString() != "")
                //            {
                //                ImgData = (byte[])ds.Tables[0].Rows[0]["Photo"];
                //                PhotoConv();
                //            }

                //            else
                //            {


                //                PhotoGetPrevDB();
                //            }

                //            DataTable dt = new DataTable();
                //            dt = objMedMasBO.GetPersonalDetails(txtempno.Text, "", "GetDetailsByEmpId", DateTime.Now, cmbCompanycode.Text);
                //            if (dt.Rows.Count > 0)
                //            {
                //                lblPid.Content = ds.Tables[0].Rows[0]["id"].ToString();
                //                txtempno.Text = dt.Rows[0]["Emp_Id"].ToString();
                //                txtKsheet.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //                cmbmaritalstatus.Text = dt.Rows[0]["Marital_Status"].ToString();
                //                cmbcigarettes.Text = dt.Rows[0]["Cigarettes"].ToString();
                //                txtpresenting.Text = dt.Rows[0]["Presenting_Complaints"].ToString();
                //                txtallergic.Text = dt.Rows[0]["AllergicTo"].ToString();

                //                txtnoofchildrens.Text = dt.Rows[0]["No_of_Childrens"].ToString();
                //                cmbtobacco.Text = dt.Rows[0]["Tobacco_snuff"].ToString();
                //                txtpresentmed.Text = dt.Rows[0]["Present_Medications"].ToString();
                //                cmbdiet.Text = dt.Rows[0]["Diet"].ToString();
                //                cmbalcohol.Text = dt.Rows[0]["Alcohol"].ToString();
                //                txtobstric.Text = dt.Rows[0]["Obstric_Menstrual_History"].ToString();
                //                cmbfatasthma.Text = dt.Rows[0]["FATHER_ASTHMA"].ToString();
                //                cmbfathypertension.Text = dt.Rows[0]["FATHER_HYPERTENSION"].ToString();
                //                cmbfatDiabetes.Text = dt.Rows[0]["FATHER_DIABETES"].ToString();
                //                cmbfatheartdisease.Text = dt.Rows[0]["FATHER_HEART_DISEASE"].ToString();
                //                cmbfatstroke.Text = dt.Rows[0]["FATHER_STROKE"].ToString();
                //                cmbMotasthma.Text = dt.Rows[0]["MOTHER_ASTHMA"].ToString();
                //                cmbMothypertension.Text = dt.Rows[0]["MOTHER_HYPERTENSION"].ToString();
                //                cmbMotDiabetes.Text = dt.Rows[0]["MOTHER_DIABETES"].ToString();
                //                cmbmotheartdisease.Text = dt.Rows[0]["MOTHER_HEART_DISEASE"].ToString();
                //                cmbMotstroke.Text = dt.Rows[0]["MOTHER_STROKE"].ToString();
                //                cmbBroasthma.Text = dt.Rows[0]["BROTHER_ASTHMA"].ToString();
                //                cmbBrohypertension.Text = dt.Rows[0]["BROTHER_HYPERTENSION"].ToString();
                //                cmbbroDiabetes.Text = dt.Rows[0]["BROTHER_DIABETES"].ToString();
                //                cmbBroheartdisease.Text = dt.Rows[0]["BROTHER_HEART_DISEASE"].ToString();
                //                cmbBrostroke.Text = dt.Rows[0]["BROTHER_STROKE"].ToString();
                //                cmbsisasthma.Text = dt.Rows[0]["SISTER_ASTHMA"].ToString();
                //                cmbSishypertension.Text = dt.Rows[0]["SISTER_HYPERTENSION"].ToString();
                //                cmbsisDiabetes.Text = dt.Rows[0]["SISTER_DIABETES"].ToString();
                //                cmbsisheartdisease.Text = dt.Rows[0]["SISTER_HEART_DISEASE"].ToString();
                //                cmbsisstroke.Text = dt.Rows[0]["SISTER_STROKE"].ToString();
                //            }
                //            MoveToNextUIElement(e);
                //        }
                //        else
                //        {
                //            Utilities.Message("No Record Found..!");
                //            clear();
                //        }
                //    }
                //    int eAge = 0;


                //    eAge = Convert.ToInt32(txtage.Text);


                //    //if ((eAge > 35 && eAge <= 45 && area == "office") || grad == "AT" || grad == "TT" || grad == "TAT" || grad == "GET" || grad == "MT")
                //    //{
                //    //    Utilities.ConfirmMessage("This person is not elgible for this camp! Do you want to continue?");
                //    //    if (Utilities.CMessage == "No")
                //    //    {
                //    //        clear();
                //    //    }
                //    //}

                //    LBLELIGIBLE.Visibility = Visibility.Hidden;
                //    dispatcherTimer.Stop();
                //    if (eligibility == "NOT ELIGIBLE")
                //    {
                //        Utilities.ConfirmMessage("This person is not elgible for this camp! Do you want to continue?");
                //        if (Utilities.CMessage == "No")
                //        {
                //            clear();
                //        }
                //        else
                //        {
                //            dispatcherTimer.Start();

                //        }

                //    }
                //}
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

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void txt_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            TextBox textBox = e.OriginalSource as TextBox;
            if (textBox != null)
            {
                textBox.SelectAll();
            }
        }

        private void cmbmaritalstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                //if (cmbmaritalstatus.SelectedIndex == 1)
                //{
                //    txtnoofchildrens.Text = "-";
                //    txtnoofchildrens.IsEnabled = false;
                //}
                //else
                //{
                //    txtnoofchildrens.IsEnabled = true;
                //    txtnoofchildrens.Text = "";
                //}
            }
            catch (Exception ex)
            { }
        }

        private void cmbmaritalstatus_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
                //if (cmbmaritalstatus.SelectedIndex == 1)
                //{
                //    txtnoofchildrens.Text = "-";
                //}
                //else
                //{
                //    txtnoofchildrens.Text = "";
                //}
            }
            catch (Exception ex)
            { }
        }

        private void cmbmaritalstatus_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                //if (cmbmaritalstatus.SelectedIndex == 1)
                //{
                //    txtnoofchildrens.Text = "-";
                //}
                //else
                //{
                //    txtnoofchildrens.Text = "";
                //}
            }
            catch (Exception ex)
            { }
        }

        private void GeneralDetbind()
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objEM.getCatDetBO(EmpID, "GetEligiblityreport");

                if (ds.Tables[0].Rows.Count > 0)
                {
                    reportViewer.Reset();
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportViewer.LocalReport.DataSources.Clear();
                    reportViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DSElgibliyrpt", ds.Tables[0]));
                    reportViewer.LocalReport.ReportEmbeddedResource = "MedicalRecord.Presentation.Eligiblityrpt.rdlc";// Path of the rdlc file
                    // reportViewer.RenderingComplete += new RenderingCompleteEventHandler(reportViewer_RenderingComplete);
                    reportViewer.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        void reportViewer_RenderingComplete(object sender, RenderingCompleteEventArgs e)
        {
            reportViewer.PrintDialog();
        }

        public SqlConnection Conn = Utilities.GetConnection();
        public void updateinout(string refno, string empid, string intime)
        {
            try
            {
                Conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = Conn;
                cmd.CommandText = "Insert into tbl_EmployeeInOut(CaseSheetno,Emp_ID,InTime,name) values('" + refno + "','" + empid + "','" + intime + "','" + txtempame.Text + "')";
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Conn.Close();
            }
        }


        private void txtKsheet_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                //{
                //    lblid.Content = "0";

                //    DataSet ds = new DataSet();
                //    ds = objMedMasBO.GetEmployeeDetailsBycasesheetBO(txtKsheet.Text, 0, 0, cmbCompanycode.Text);
                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        // EmpID = txtempno.Text;
                //        // BarNo = "";
                //        if (ds.Tables[0].Rows[0]["Year"].ToString() != "")
                //        {
                //            lbldate.Content = Convert.ToDateTime(ds.Tables[0].Rows[0]["Year"].ToString());
                //        }
                //        else
                //        {
                //            lbldate.Content = DateTime.Now;
                //        }
                //        lblid.Content = ds.Tables[0].Rows[0]["Id"].ToString();
                //        txtKsheet.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //        //txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                //        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                //        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                //        if (ds.Tables[0].Rows[0]["Sex"].ToString() != "Male")
                //        {
                //            txtsex.Text = "Female";
                //        }
                //        else
                //        {
                //            txtsex.Text = "Male";
                //        }
                //        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                //        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                //        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                //        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                //        txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();
                //        cmbcompname.Text = ds.Tables[0].Rows[0]["companyname"].ToString();
                //        cmbCompanycode.Text = ds.Tables[0].Rows[0]["companycode"].ToString();
                //        cmbTitle.Text = ds.Tables[0].Rows[0]["Title"].ToString();
                //        area = ds.Tables[0].Rows[0]["area"].ToString();
                //        grad = ds.Tables[0].Rows[0]["gra"].ToString();
                //        eligibility = ds.Tables[0].Rows[0]["Eligibility"].ToString();
                //        if (ds.Tables[0].Rows[0]["photo"].ToString() != "")
                //        {
                //            ImgData = (byte[])ds.Tables[0].Rows[0]["Photo"];
                //            PhotoConv();
                //        }
                //        else
                //        {
                //            PhotoGetPrevDB();
                //        }
                //    }
                //    else
                //    {
                //        lblid.Content = "0";
                //    }
                //}
            }
            catch (Exception ex)
            {
                Conn.Close();
            }
            //try
            //{
            //    if (txtKsheet.Text.Length > 5)
            //    {
            //    }
            //    else
            //    {
            //        if (Conn.State == ConnectionState.Closed)
            //        {
            //            Conn.Open();
            //        }

            //        SqlCommand cd = new SqlCommand("select Emp_ID from tbl_EmployeeMaster where Ref_No='" + txtKsheet.Text + "'", Conn);

            //        SqlDataReader dr = cd.ExecuteReader();

            //        if (dr.Read())
            //        {
            //            string cs = dr[0].ToString();
            //            if (cs != "")
            //            {
            //                MessageBox.Show("Case Sheet no already exit");
            //                //txtKsheet.Text = "";
            //                //txtKsheet.Focus();
            //            }
            //            else
            //            {

            //            }

            //        }

            //    }

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    Conn.Close();
            //}
        }

        private void txtKsheet_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (txtKsheet.Text.Length > 5)
            //    {
            //    }
            //    else
            //    {
            //        if (Conn.State == ConnectionState.Closed)
            //        {
            //            Conn.Open();
            //        }

            //        SqlCommand cd = new SqlCommand("select Emp_ID from tbl_EmployeeMaster where Ref_No='"+txtKsheet.Text+"'",Conn);

            //        SqlDataReader dr =cd.ExecuteReader();

            //        if (dr.Read())
            //        {
            //            string cs = dr[0].ToString();
            //            if (cs!= "")
            //            {
            //                MessageBox.Show("Case Sheet no already exit");
            //                txtKsheet.Text = "";
            //                //txtKsheet.Focus();
            //            }
            //            else
            //            { 

            //            }

            //        }

            //    }

            //}
            //catch(Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    Conn.Close();
            //}
        }

        private void txtnoofchildrens_PreviewKeyDown(object sender, KeyEventArgs e)
        {


            int key = (int)e.Key;

            e.Handled = !(key >= 34 && key <= 43 ||
                key >= 74 && key <= 83 || key == 2 || key == 3);



        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
            Conn.Open();
            if (TxtPwd.Password.Trim() != "admin123" || txtempno.Text.Trim()=="")
            {
                MessageBox.Show("Check Password or Emp Number");
                //Conn.Close();
                return;
            }

            SqlCommand cd = new SqlCommand("select id  from tbl_EmployeeMaster where  Emp_ID='" + txtempno.Text.Trim() + "'", Conn);
            SqlDataAdapter dr = new SqlDataAdapter(cd);
            DataTable dt = new DataTable("tbl_EmployeeMaster");

            dr.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Employee not saved");
                TxtPwd.Password = "";

                TxtPwd.Visibility = Visibility.Hidden;
                btnPrint.Visibility = Visibility.Hidden;
                //Conn.Close();
                return;
                
                //dataGrid1.Items.Add(dt.Rows[0].ToString(),dt.Rows[1].ToString(),dt.Rows[2].ToString(),dt.Rows[3].ToString()).ToString();


            }

            EmpID = txtempno.Text;
            GeneralDetbind();
            objprint = new clsPrint();
            objprint.Export(reportViewer.LocalReport);
            objprint.Print();
            objprint.Dispose();
            clear();
            TxtPwd.Password = "";

            //TxtPwd.Visibility = Visibility.Hidden ;
            //btnPrint.Visibility = Visibility.Hidden;

            //Conn.Open();
            }
        catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Conn.Close();
            }
        }
        

        private void btnDupPrint_Click(object sender, RoutedEventArgs e)
        {
            TxtPwd.Visibility = Visibility.Visible;
            btnPrint.Visibility = Visibility.Visible;
            TxtPwd.Focus();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("DATE DiagonizeDate ");
            //return;
            SqlConnection connhd = new SqlConnection();
            //connhd.ConnectionString = "Data Source=./;Initial Catalog=ARNEWSER;Integrated Security=True;MultipleActiveResultSets=True";
            connhd.ConnectionString = "Data Source=DESKTOP-I9D3GU3\\SQLEXPRESS;Initial Catalog=Amararaja2018;User ID=sa;Password=admin123;MultipleActiveResultSets=True";
            //Data Source=DESKTOP-I9D3GU3\SQLEXPRESS;Initial Catalog=Amararaja2018;User ID=sa;Password=admin123;MultipleActiveResultSets=True
            //Data Source=./;Initial Catalog=AmaraRaja2018;Integrated Security=True;MultipleActiveResultSets=True
            connhd.Open();

            Conn.Open();

            string strsavupdpers;
            string strsavupdemp;

            SqlCommand cmdcn = new SqlCommand("select * from  tbl_PersonalDetails WHERE DiagonizeDate>@Dt AND (REF_NO!='' OR EMP_ID!='') Order By ID", connhd); // EMP_ID=@DT
            cmdcn.Parameters.AddWithValue("@DT", "2018-08-06 00:00:00");
            SqlDataReader dr = cmdcn.ExecuteReader();

            while (dr.Read())
            {


                if (dr["EMP_ID"].ToString().Trim() == "" || dr["REF_NO"].ToString().Trim() == "")
                {
                }
                else
                {

                    //MessageBox.Show(dr["EMP_ID"].ToString());

                    SqlCommand cd = new SqlCommand("select * from tbl_PersonalDetails where EMP_ID='" + dr["EMP_ID"].ToString() + "'", Conn);

                    SqlDataAdapter dra = new SqlDataAdapter(cd);
                    DataTable dt = new DataTable("tbl_PersonalDetails");

                    dra.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        strsavupdpers = "insert into tbl_PersonalDetails (Ref_No,Emp_id,Marital_Status,Cigarettes,Bp_at_rest,Weight,Typhoid_Vaccination,Presenting_Complaints,AllergicTo,Defects_Disability,No_of_Childrens,Tobacco_snuff,Pulse_rate_at_rest,Blood_Group,TT_Injection,Present_Medications,Oral_Cavity,Lymph_Nodes,Diet,Alcohol,Height,BMI,De_Worming,Obstric_Menstrual_History,Tuning_Fork_Test,Pallor,FATHER_ASTHMA,FATHER_HYPERTENSION,FATHER_DIABETES,FATHER_HEART_DISEASE,FATHER_EPILEPSY,FATHER_CANCER,FATHER_STROKE,MOTHER_ASTHMA,MOTHER_HYPERTENSION,MOTHER_DIABETES,MOTHER_HEART_DISEASE,MOTHER_EPILEPSY,MOTHER_CANCER,MOTHER_STROKE,BROTHER_ASTHMA,BROTHER_HYPERTENSION,BROTHER_DIABETES,BROTHER_HEART_DISEASE,BROTHER_EPILEPSY,BROTHER_CANCER,BROTHER_STROKE,SISTER_ASTHMA,SISTER_HYPERTENSION,SISTER_DIABETES,SISTER_HEART_DISEASE,SISTER_EPILEPSY,SISTER_CANCER,SISTER_STROKE,Heamogram,Total_WBC,VDRL,Salmonella_typhi_O,Salmonella_typhi_H,Salmonella_typhi_AH,Salmonella_typhi_BH,Neutrophils,Lymphocytes,Eosinophils,Basiphil,Monocytes,Red_Blood_Cells,P_C_V,M_C_V,M_C_H,M_C_H_C,E_S_R_1hour,BLOOD_SUGAR_RANDOM,SerumCreatinine,Urea,BLOOD_SUGAR_FASTING,TOTAL_CHOLESTROL,HDL_CHOLESTROL,VLDL,LDH,TRIGLYCERIDERS,LDL_CHOLESTROL,CHOLESTROL_RATIO,S_BILIRUBIN,SGPT,TOTAL_PROTEIN,GLOBULIN,SGOT,SAP,LFT_ALBUMIN,AG_RATIO,Colour,Appearance,Reaction,ALBUMIN,SUGAR,Micro_PUS_Cell,Micro_EPITHELIAL_CELLS,Micro_RBC_CAST,Micro_CRYSTALS,Micro_OTHERS,Stool_PUS_CELL,Stool_RBCS,Stool_MUCUS,Stool_TROPHOZOITES,Stool_OVA,Stool_CYST,Stool_MICRO_ORGANISM,Stool_Others,Stool_CULTURE_and_SENSITIVITY,RESPIRATORY_SYSTEM,CARDIO_VASCULAR_SYSTEM,CENTRAL_NERVOUS_SYSTEM,ABDOMEN,SKIN,ECG,PFT,AUDIO,XRAY,Refer_To_Eye_pecialist_of_DV_Correction,Decrease_Stress_With_Relaxation_Excercise,Avoid_Spicy_Oliy_Foods,Drink_Plenty_Of_Fluids,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,Maintain_Healthy_Weight,Eat_Nutritious_And_Balanced_Diet,Advice_Specialist_Opinion,RIGHT_dv,RIGHT_NV,RIGHT_COLOUR_VISION,RIGHT_CORRECTION,LEFT_dv,LEFT_NV,LEFT_COLOUR_VISION,LEFT_CORRECTION,IMPRESSION_RECOMMENDATION,COLOUR_VISION,TYPE1,TYPE2,ACTIVITY1,ACTIVITY2,TOTAL_KCALS1,TOTAL_KCALS2,DIETARYADVICE,Heamogramnormal,Heamogramempty,LipidEmpty,LipidNormal,LFTEmpty,LipidOverallEmpty,UrineNormal,UrineEmpty,Familyhistory,CompanyName,CompanyCode,Year,StaffId,DiagonizeDate,ScoreCard,ScorePFT,ScoreChronic,ScoreExc,ScoreEcg,ScoreFamHis,ScoreAduio,HtUnit,Barcode) values (@Ref_No,@Emp_id,@Marital_Status,@Cigarettes,@Bp_at_rest,@Weight,@Typhoid_Vaccination,@Presenting_Complaints,@AllergicTo,@Defects_Disability,@No_of_Childrens,@Tobacco_snuff,@Pulse_rate_at_rest,@Blood_Group,@TT_Injection,@Present_Medications,@Oral_Cavity,@Lymph_Nodes,@Diet,@Alcohol,@Height,@BMI,@De_Worming,@Obstric_Menstrual_History,@Tuning_Fork_Test,@Pallor,@FATHER_ASTHMA,@FATHER_HYPERTENSION,@FATHER_DIABETES,@FATHER_HEART_DISEASE,@FATHER_EPILEPSY,@FATHER_CANCER,@FATHER_STROKE,@MOTHER_ASTHMA,@MOTHER_HYPERTENSION,@MOTHER_DIABETES,@MOTHER_HEART_DISEASE,@MOTHER_EPILEPSY,@MOTHER_CANCER,@MOTHER_STROKE,@BROTHER_ASTHMA,@BROTHER_HYPERTENSION,@BROTHER_DIABETES,@BROTHER_HEART_DISEASE,@BROTHER_EPILEPSY,@BROTHER_CANCER,@BROTHER_STROKE,@SISTER_ASTHMA,@SISTER_HYPERTENSION,@SISTER_DIABETES,@SISTER_HEART_DISEASE,@SISTER_EPILEPSY,@SISTER_CANCER,@SISTER_STROKE,@Heamogram,@Total_WBC,@VDRL,@Salmonella_typhi_O,@Salmonella_typhi_H,@Salmonella_typhi_AH,@Salmonella_typhi_BH,@Neutrophils,@Lymphocytes,@Eosinophils,@Basiphil,@Monocytes,@Red_Blood_Cells,@P_C_V,@M_C_V,@M_C_H,@M_C_H_C,@E_S_R_1hour,@BLOOD_SUGAR_RANDOM,@SerumCreatinine,@Urea,@BLOOD_SUGAR_FASTING,@TOTAL_CHOLESTROL,@HDL_CHOLESTROL,@VLDL,@LDH,@TRIGLYCERIDERS,@LDL_CHOLESTROL,@CHOLESTROL_RATIO,@S_BILIRUBIN,@SGPT,@TOTAL_PROTEIN,@GLOBULIN,@SGOT,@SAP,@LFT_ALBUMIN,@AG_RATIO,@Colour,@Appearance,@Reaction,@ALBUMIN,@SUGAR,@Micro_PUS_Cell,@Micro_EPITHELIAL_CELLS,@Micro_RBC_CAST,@Micro_CRYSTALS,@Micro_OTHERS,@Stool_PUS_CELL,@Stool_RBCS,@Stool_MUCUS,@Stool_TROPHOZOITES,@Stool_OVA,@Stool_CYST,@Stool_MICRO_ORGANISM,@Stool_Others,@Stool_CULTURE_and_SENSITIVITY,@RESPIRATORY_SYSTEM,@CARDIO_VASCULAR_SYSTEM,@CENTRAL_NERVOUS_SYSTEM,@ABDOMEN,@SKIN,@ECG,@PFT,@AUDIO,@XRAY,@Refer_To_Eye_pecialist_of_DV_Correction,@Decrease_Stress_With_Relaxation_Excercise,@Avoid_Spicy_Oliy_Foods,@Drink_Plenty_Of_Fluids,@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,@Maintain_Healthy_Weight,@Eat_Nutritious_And_Balanced_Diet,@Advice_Specialist_Opinion,@RIGHT_dv,@RIGHT_NV,@RIGHT_COLOUR_VISION,@RIGHT_CORRECTION,@LEFT_dv,@LEFT_NV,@LEFT_COLOUR_VISION,@LEFT_CORRECTION,@IMPRESSION_RECOMMENDATION,@COLOUR_VISION,@TYPE1,@TYPE2,@ACTIVITY1,@ACTIVITY2,@TOTAL_KCALS1,@TOTAL_KCALS2,@DIETARYADVICE,@Heamogramnormal,@Heamogramempty,@LipidEmpty,@LipidNormal,@LFTEmpty,@LipidOverallEmpty,@UrineNormal,@UrineEmpty,@Familyhistory,@CompanyName,@CompanyCode,@Year,@StaffId,@DiagonizeDate,@ScoreCard,@ScorePFT,@ScoreChronic,@ScoreExc,@ScoreEcg,@ScoreFamHis,@ScoreAduio,@HtUnit,@Barcode)";
                        //SqlCommand cm = new SqlCommand("insert into tbl_PersonalDetails (Ref_No,Emp_id,Marital_Status,Cigarettes,Bp_at_rest,Weight,Typhoid_Vaccination,Presenting_Complaints,AllergicTo,Defects_Disability,No_of_Childrens,Tobacco_snuff,Pulse_rate_at_rest,Blood_Group,TT_Injection,Present_Medications,Oral_Cavity,Lymph_Nodes,Diet,Alcohol,Height,BMI,De_Worming,Obstric_Menstrual_History,Tuning_Fork_Test,Pallor,FATHER_ASTHMA,FATHER_HYPERTENSION,FATHER_DIABETES,FATHER_HEART_DISEASE,FATHER_EPILEPSY,FATHER_CANCER,FATHER_STROKE,MOTHER_ASTHMA,MOTHER_HYPERTENSION,MOTHER_DIABETES,MOTHER_HEART_DISEASE,MOTHER_EPILEPSY,MOTHER_CANCER,MOTHER_STROKE,BROTHER_ASTHMA,BROTHER_HYPERTENSION,BROTHER_DIABETES,BROTHER_HEART_DISEASE,BROTHER_EPILEPSY,BROTHER_CANCER,BROTHER_STROKE,SISTER_ASTHMA,SISTER_HYPERTENSION,SISTER_DIABETES,SISTER_HEART_DISEASE,SISTER_EPILEPSY,SISTER_CANCER,SISTER_STROKE,Heamogram,Total_WBC,VDRL,Salmonella_typhi_O,Salmonella_typhi_H,Salmonella_typhi_AH,Salmonella_typhi_BH,Neutrophils,Lymphocytes,Eosinophils,Basiphil,Monocytes,Red_Blood_Cells,P_C_V,M_C_V,M_C_H,M_C_H_C,E_S_R_1hour,BLOOD_SUGAR_RANDOM,SerumCreatinine,Urea,BLOOD_SUGAR_FASTING,TOTAL_CHOLESTROL,HDL_CHOLESTROL,VLDL,LDH,TRIGLYCERIDERS,LDL_CHOLESTROL,CHOLESTROL_RATIO,S_BILIRUBIN,SGPT,TOTAL_PROTEIN,GLOBULIN,SGOT,SAP,LFT_ALBUMIN,AG_RATIO,Colour,Appearance,Reaction,ALBUMIN,SUGAR,Micro_PUS_Cell,Micro_EPITHELIAL_CELLS,Micro_RBC_CAST,Micro_CRYSTALS,Micro_OTHERS,Stool_PUS_CELL,Stool_RBCS,Stool_MUCUS,Stool_TROPHOZOITES,Stool_OVA,Stool_CYST,Stool_MICRO_ORGANISM,Stool_Others,Stool_CULTURE_and_SENSITIVITY,RESPIRATORY_SYSTEM,CARDIO_VASCULAR_SYSTEM,CENTRAL_NERVOUS_SYSTEM,ABDOMEN,SKIN,ECG,PFT,AUDIO,XRAY,Refer_To_Eye_pecialist_of_DV_Correction,Decrease_Stress_With_Relaxation_Excercise,Avoid_Spicy_Oliy_Foods,Drink_Plenty_Of_Fluids,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,Maintain_Healthy_Weight,Eat_Nutritious_And_Balanced_Diet,Advice_Specialist_Opinion,RIGHT_dv,RIGHT_NV,RIGHT_COLOUR_VISION,RIGHT_CORRECTION,LEFT_dv,LEFT_NV,LEFT_COLOUR_VISION,LEFT_CORRECTION,IMPRESSION_RECOMMENDATION,COLOUR_VISION,TYPE1,TYPE2,ACTIVITY1,ACTIVITY2,TOTAL_KCALS1,TOTAL_KCALS2,DIETARYADVICE,Heamogramnormal,Heamogramempty,LipidEmpty,LipidNormal,LFTEmpty,LipidOverallEmpty,UrineNormal,UrineEmpty,Familyhistory,CompanyName,CompanyCode,Year,StaffId,DiagonizeDate,ScoreCard,ScorePFT,ScoreChronic,ScoreExc,ScoreEcg,ScoreFamHis,ScoreAduio,HtUnit,Barcode) values (@Ref_No,@Emp_id,@Marital_Status,@Cigarettes,@Bp_at_rest,@Weight,@Typhoid_Vaccination,@Presenting_Complaints,@AllergicTo,@Defects_Disability,@No_of_Childrens,@Tobacco_snuff,@Pulse_rate_at_rest,@Blood_Group,@TT_Injection,@Present_Medications,@Oral_Cavity,@Lymph_Nodes,@Diet,@Alcohol,@Height,@BMI,@De_Worming,@Obstric_Menstrual_History,@Tuning_Fork_Test,@Pallor,@FATHER_ASTHMA,@FATHER_HYPERTENSION,@FATHER_DIABETES,@FATHER_HEART_DISEASE,@FATHER_EPILEPSY,@FATHER_CANCER,@FATHER_STROKE,@MOTHER_ASTHMA,@MOTHER_HYPERTENSION,@MOTHER_DIABETES,@MOTHER_HEART_DISEASE,@MOTHER_EPILEPSY,@MOTHER_CANCER,@MOTHER_STROKE,@BROTHER_ASTHMA,@BROTHER_HYPERTENSION,@BROTHER_DIABETES,@BROTHER_HEART_DISEASE,@BROTHER_EPILEPSY,@BROTHER_CANCER,@BROTHER_STROKE,@SISTER_ASTHMA,@SISTER_HYPERTENSION,@SISTER_DIABETES,@SISTER_HEART_DISEASE,@SISTER_EPILEPSY,@SISTER_CANCER,@SISTER_STROKE,@Heamogram,@Total_WBC,@VDRL,@Salmonella_typhi_O,@Salmonella_typhi_H,@Salmonella_typhi_AH,@Salmonella_typhi_BH,@Neutrophils,@Lymphocytes,@Eosinophils,@Basiphil,@Monocytes,@Red_Blood_Cells,@P_C_V,@M_C_V,@M_C_H,@M_C_H_C,@E_S_R_1hour,@BLOOD_SUGAR_RANDOM,@SerumCreatinine,@Urea,@BLOOD_SUGAR_FASTING,@TOTAL_CHOLESTROL,@HDL_CHOLESTROL,@VLDL,@LDH,@TRIGLYCERIDERS,@LDL_CHOLESTROL,@CHOLESTROL_RATIO,@S_BILIRUBIN,@SGPT,@TOTAL_PROTEIN,@GLOBULIN,@SGOT,@SAP,@LFT_ALBUMIN,@AG_RATIO,@Colour,@Appearance,@Reaction,@ALBUMIN,@SUGAR,@Micro_PUS_Cell,@Micro_EPITHELIAL_CELLS,@Micro_RBC_CAST,@Micro_CRYSTALS,@Micro_OTHERS,@Stool_PUS_CELL,@Stool_RBCS,@Stool_MUCUS,@Stool_TROPHOZOITES,@Stool_OVA,@Stool_CYST,@Stool_MICRO_ORGANISM,@Stool_Others,@Stool_CULTURE_and_SENSITIVITY,@RESPIRATORY_SYSTEM,@CARDIO_VASCULAR_SYSTEM,@CENTRAL_NERVOUS_SYSTEM,@ABDOMEN,@SKIN,@ECG,@PFT,@AUDIO,@XRAY,@Refer_To_Eye_pecialist_of_DV_Correction,@Decrease_Stress_With_Relaxation_Excercise,@Avoid_Spicy_Oliy_Foods,@Drink_Plenty_Of_Fluids,@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,@Maintain_Healthy_Weight,@Eat_Nutritious_And_Balanced_Diet,@Advice_Specialist_Opinion,@RIGHT_dv,@RIGHT_NV,@RIGHT_COLOUR_VISION,@RIGHT_CORRECTION,@LEFT_dv,@LEFT_NV,@LEFT_COLOUR_VISION,@LEFT_CORRECTION,@IMPRESSION_RECOMMENDATION,@COLOUR_VISION,@TYPE1,@TYPE2,@ACTIVITY1,@ACTIVITY2,@TOTAL_KCALS1,@TOTAL_KCALS2,@DIETARYADVICE,@Heamogramnormal,@Heamogramempty,@LipidEmpty,@LipidNormal,@LFTEmpty,@LipidOverallEmpty,@UrineNormal,@UrineEmpty,@Familyhistory,@CompanyName,@CompanyCode,@Year,@StaffId,@DiagonizeDate,@ScoreCard,@ScorePFT,@ScoreChronic,@ScoreExc,@ScoreEcg,@ScoreFamHis,@ScoreAduio,@HtUnit,@Barcode) ", Conn);

                        //cm.ExecuteNonQuery();
                        //SqlDataAdapter ad = new SqlDataAdapter(cm);
                        //DataTable d = new DataTable();
                        //ad.Fill(d);

                        //MessageBox.Show("tbl_PersonalDetails NO insert");

                    }
                    else
                    {

                        strsavupdpers = "update tbl_PersonalDetails set Ref_No=@Ref_No,Marital_Status=@Marital_Status,Cigarettes=@Cigarettes,Bp_at_rest=@Bp_at_rest,Weight=@Weight,Typhoid_Vaccination=@Typhoid_Vaccination,Presenting_Complaints=@Presenting_Complaints,AllergicTo=@AllergicTo,Defects_Disability=@Defects_Disability,No_of_Childrens=@No_of_Childrens,Tobacco_snuff=@Tobacco_snuff,Pulse_rate_at_rest=@Pulse_rate_at_rest,Blood_Group=@Blood_Group,TT_Injection=@TT_Injection,Present_Medications=@Present_Medications,Oral_Cavity=@Oral_Cavity,Lymph_Nodes=@Lymph_Nodes,Diet=@Diet,Alcohol=@Alcohol,Height=@Height,BMI=@BMI,De_Worming=@De_Worming,Obstric_Menstrual_History=@Obstric_Menstrual_History,Tuning_Fork_Test=@Tuning_Fork_Test,Pallor=@Pallor,FATHER_ASTHMA=@FATHER_ASTHMA,FATHER_HYPERTENSION=@FATHER_HYPERTENSION,FATHER_DIABETES=@FATHER_DIABETES,FATHER_HEART_DISEASE=@FATHER_HEART_DISEASE,FATHER_EPILEPSY=@FATHER_EPILEPSY,FATHER_CANCER=@FATHER_CANCER,FATHER_STROKE=@FATHER_STROKE,MOTHER_ASTHMA=@MOTHER_ASTHMA,MOTHER_HYPERTENSION=@MOTHER_HYPERTENSION,MOTHER_DIABETES=@MOTHER_DIABETES,MOTHER_HEART_DISEASE=@MOTHER_HEART_DISEASE,MOTHER_EPILEPSY=@MOTHER_EPILEPSY,MOTHER_CANCER=@MOTHER_CANCER,MOTHER_STROKE=@MOTHER_STROKE,BROTHER_ASTHMA=@BROTHER_ASTHMA,BROTHER_HYPERTENSION=@BROTHER_HYPERTENSION,BROTHER_DIABETES=@BROTHER_DIABETES,BROTHER_HEART_DISEASE=@BROTHER_HEART_DISEASE,BROTHER_EPILEPSY=@BROTHER_EPILEPSY,BROTHER_CANCER=@BROTHER_CANCER,BROTHER_STROKE=@BROTHER_STROKE,SISTER_ASTHMA=@SISTER_ASTHMA,SISTER_HYPERTENSION=@SISTER_HYPERTENSION,SISTER_DIABETES=@SISTER_DIABETES,SISTER_HEART_DISEASE=@SISTER_HEART_DISEASE,SISTER_EPILEPSY=@SISTER_EPILEPSY,SISTER_CANCER=@SISTER_CANCER,SISTER_STROKE=@SISTER_STROKE,Heamogram=@Heamogram,Total_WBC=@Total_WBC,VDRL=@VDRL,Salmonella_typhi_O=@Salmonella_typhi_O,Salmonella_typhi_H=@Salmonella_typhi_H,Salmonella_typhi_AH=@Salmonella_typhi_AH,Salmonella_typhi_BH=@Salmonella_typhi_BH,Neutrophils=@Neutrophils,Lymphocytes=@Lymphocytes,Eosinophils=@Eosinophils,Basiphil=@Basiphil,Monocytes=@Monocytes,Red_Blood_Cells=@Red_Blood_Cells,P_C_V=@P_C_V,M_C_V=@M_C_V,M_C_H=@M_C_H,M_C_H_C=@M_C_H_C,E_S_R_1hour=@E_S_R_1hour,BLOOD_SUGAR_RANDOM=@BLOOD_SUGAR_RANDOM,SerumCreatinine=@SerumCreatinine,Urea=@Urea,BLOOD_SUGAR_FASTING=@BLOOD_SUGAR_FASTING,TOTAL_CHOLESTROL=@TOTAL_CHOLESTROL,HDL_CHOLESTROL=@HDL_CHOLESTROL,VLDL=@VLDL,LDH=@LDH,TRIGLYCERIDERS=@TRIGLYCERIDERS,LDL_CHOLESTROL=@LDL_CHOLESTROL,CHOLESTROL_RATIO=@CHOLESTROL_RATIO,S_BILIRUBIN=@S_BILIRUBIN,SGPT=@SGPT,TOTAL_PROTEIN=@TOTAL_PROTEIN,GLOBULIN=@GLOBULIN,SGOT=@SGOT,SAP=@SAP,LFT_ALBUMIN=@LFT_ALBUMIN,AG_RATIO=@AG_RATIO,Colour=@Colour,Appearance=@Appearance,Reaction=@Reaction,ALBUMIN=@ALBUMIN,SUGAR=@SUGAR,Micro_PUS_Cell=@Micro_PUS_Cell,Micro_EPITHELIAL_CELLS=@Micro_EPITHELIAL_CELLS,Micro_RBC_CAST=@Micro_RBC_CAST,Micro_CRYSTALS=@Micro_CRYSTALS,Micro_OTHERS=@Micro_OTHERS,Stool_PUS_CELL=@Stool_PUS_CELL,Stool_RBCS=@Stool_RBCS,Stool_MUCUS=@Stool_MUCUS,Stool_TROPHOZOITES=@Stool_TROPHOZOITES,Stool_OVA=@Stool_OVA,Stool_CYST=@Stool_CYST,Stool_MICRO_ORGANISM=@Stool_MICRO_ORGANISM,Stool_Others=@Stool_Others,Stool_CULTURE_and_SENSITIVITY=@Stool_CULTURE_and_SENSITIVITY,RESPIRATORY_SYSTEM=@RESPIRATORY_SYSTEM,CARDIO_VASCULAR_SYSTEM=@CARDIO_VASCULAR_SYSTEM,CENTRAL_NERVOUS_SYSTEM=@CENTRAL_NERVOUS_SYSTEM,ABDOMEN=@ABDOMEN,SKIN=@SKIN,ECG=@ECG,PFT=@PFT,AUDIO=@AUDIO,XRAY=@XRAY,Refer_To_Eye_pecialist_of_DV_Correction=@Refer_To_Eye_pecialist_of_DV_Correction,Decrease_Stress_With_Relaxation_Excercise=@Decrease_Stress_With_Relaxation_Excercise,Avoid_Spicy_Oliy_Foods=@Avoid_Spicy_Oliy_Foods,Drink_Plenty_Of_Fluids=@Drink_Plenty_Of_Fluids,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol=@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,Maintain_Healthy_Weight=@Maintain_Healthy_Weight,Eat_Nutritious_And_Balanced_Diet=@Eat_Nutritious_And_Balanced_Diet,Advice_Specialist_Opinion=@Advice_Specialist_Opinion,RIGHT_dv=@RIGHT_dv,RIGHT_NV=@RIGHT_NV,RIGHT_COLOUR_VISION=@RIGHT_COLOUR_VISION,RIGHT_CORRECTION=@RIGHT_CORRECTION,LEFT_dv=@LEFT_dv,LEFT_NV=@LEFT_NV,LEFT_COLOUR_VISION=@LEFT_COLOUR_VISION,LEFT_CORRECTION=@LEFT_CORRECTION,IMPRESSION_RECOMMENDATION=@IMPRESSION_RECOMMENDATION,COLOUR_VISION=@COLOUR_VISION,TYPE1=@TYPE1,TYPE2=@TYPE2,ACTIVITY1=@ACTIVITY1,ACTIVITY2=@ACTIVITY2,TOTAL_KCALS1=@TOTAL_KCALS1,TOTAL_KCALS2=@TOTAL_KCALS2,DIETARYADVICE=@DIETARYADVICE,Heamogramnormal=@Heamogramnormal,Heamogramempty=@Heamogramempty,LipidEmpty=@LipidEmpty,LipidNormal=@LipidNormal,LFTEmpty=@LFTEmpty,LipidOverallEmpty=@LipidOverallEmpty,UrineNormal=@UrineNormal,UrineEmpty=@UrineEmpty,Familyhistory=@Familyhistory,CompanyName=@CompanyName,CompanyCode=@CompanyCode,Year=@Year,StaffId=@StaffId,DiagonizeDate=@DiagonizeDate,ScoreCard=@ScoreCard,ScorePFT=@ScorePFT,ScoreChronic=@ScoreChronic,ScoreExc=@ScoreExc,ScoreEcg=@ScoreEcg,ScoreFamHis=@ScoreFamHis,ScoreAduio=@ScoreAduio,HtUnit=@HtUnit,Barcode=@Barcode  where EMP_ID='" + dr["EMP_ID"].ToString() + "'";
                        //SqlCommand cm = new SqlCommand("update tbl_PersonalDetails set Ref_No=@Ref_No,Marital_Status=@Marital_Status,Cigarettes=@Cigarettes,Bp_at_rest=@Bp_at_rest,Weight=@Weight,Typhoid_Vaccination=@Typhoid_Vaccination,Presenting_Complaints=@Presenting_Complaints,AllergicTo=@AllergicTo,Defects_Disability=@Defects_Disability,No_of_Childrens=@No_of_Childrens,Tobacco_snuff=@Tobacco_snuff,Pulse_rate_at_rest=@Pulse_rate_at_rest,Blood_Group=@Blood_Group,TT_Injection=@TT_Injection,Present_Medications=@Present_Medications,Oral_Cavity=@Oral_Cavity,Lymph_Nodes=@Lymph_Nodes,Diet=@Diet,Alcohol=@Alcohol,Height=@Height,BMI=@BMI,De_Worming=@De_Worming,Obstric_Menstrual_History=@Obstric_Menstrual_History,Tuning_Fork_Test=@Tuning_Fork_Test,Pallor=@Pallor,FATHER_ASTHMA=@FATHER_ASTHMA,FATHER_HYPERTENSION=@FATHER_HYPERTENSION,FATHER_DIABETES=@FATHER_DIABETES,FATHER_HEART_DISEASE=@FATHER_HEART_DISEASE,FATHER_EPILEPSY=@FATHER_EPILEPSY,FATHER_CANCER=@FATHER_CANCER,FATHER_STROKE=@FATHER_STROKE,MOTHER_ASTHMA=@MOTHER_ASTHMA,MOTHER_HYPERTENSION=@MOTHER_HYPERTENSION,MOTHER_DIABETES=@MOTHER_DIABETES,MOTHER_HEART_DISEASE=@MOTHER_HEART_DISEASE,MOTHER_EPILEPSY=@MOTHER_EPILEPSY,MOTHER_CANCER=@MOTHER_CANCER,MOTHER_STROKE=@MOTHER_STROKE,BROTHER_ASTHMA=@BROTHER_ASTHMA,BROTHER_HYPERTENSION=@BROTHER_HYPERTENSION,BROTHER_DIABETES=@BROTHER_DIABETES,BROTHER_HEART_DISEASE=@BROTHER_HEART_DISEASE,BROTHER_EPILEPSY=@BROTHER_EPILEPSY,BROTHER_CANCER=@BROTHER_CANCER,BROTHER_STROKE=@BROTHER_STROKE,SISTER_ASTHMA=@SISTER_ASTHMA,SISTER_HYPERTENSION=@SISTER_HYPERTENSION,SISTER_DIABETES=@SISTER_DIABETES,SISTER_HEART_DISEASE=@SISTER_HEART_DISEASE,SISTER_EPILEPSY=@SISTER_EPILEPSY,SISTER_CANCER=@SISTER_CANCER,SISTER_STROKE=@SISTER_STROKE,Heamogram=@Heamogram,Total_WBC=@Total_WBC,VDRL=@VDRL,Salmonella_typhi_O=@Salmonella_typhi_O,Salmonella_typhi_H=@Salmonella_typhi_H,Salmonella_typhi_AH=@Salmonella_typhi_AH,Salmonella_typhi_BH=@Salmonella_typhi_BH,Neutrophils=@Neutrophils,Lymphocytes=@Lymphocytes,Eosinophils=@Eosinophils,Basiphil=@Basiphil,Monocytes=@Monocytes,Red_Blood_Cells=@Red_Blood_Cells,P_C_V=@P_C_V,M_C_V=@M_C_V,M_C_H=@M_C_H,M_C_H_C=@M_C_H_C,E_S_R_1hour=@E_S_R_1hour,BLOOD_SUGAR_RANDOM=@BLOOD_SUGAR_RANDOM,SerumCreatinine=@SerumCreatinine,Urea=@Urea,BLOOD_SUGAR_FASTING=@BLOOD_SUGAR_FASTING,TOTAL_CHOLESTROL=@TOTAL_CHOLESTROL,HDL_CHOLESTROL=@HDL_CHOLESTROL,VLDL=@VLDL,LDH=@LDH,TRIGLYCERIDERS=@TRIGLYCERIDERS,LDL_CHOLESTROL=@LDL_CHOLESTROL,CHOLESTROL_RATIO=@CHOLESTROL_RATIO,S_BILIRUBIN=@S_BILIRUBIN,SGPT=@SGPT,TOTAL_PROTEIN=@TOTAL_PROTEIN,GLOBULIN=@GLOBULIN,SGOT=@SGOT,SAP=@SAP,LFT_ALBUMIN=@LFT_ALBUMIN,AG_RATIO=@AG_RATIO,Colour=@Colour,Appearance=@Appearance,Reaction=@Reaction,ALBUMIN=@ALBUMIN,SUGAR=@SUGAR,Micro_PUS_Cell=@Micro_PUS_Cell,Micro_EPITHELIAL_CELLS=@Micro_EPITHELIAL_CELLS,Micro_RBC_CAST=@Micro_RBC_CAST,Micro_CRYSTALS=@Micro_CRYSTALS,Micro_OTHERS=@Micro_OTHERS,Stool_PUS_CELL=@Stool_PUS_CELL,Stool_RBCS=@Stool_RBCS,Stool_MUCUS=@Stool_MUCUS,Stool_TROPHOZOITES=@Stool_TROPHOZOITES,Stool_OVA=@Stool_OVA,Stool_CYST=@Stool_CYST,Stool_MICRO_ORGANISM=@Stool_MICRO_ORGANISM,Stool_Others=@Stool_Others,Stool_CULTURE_and_SENSITIVITY=@Stool_CULTURE_and_SENSITIVITY,RESPIRATORY_SYSTEM=@RESPIRATORY_SYSTEM,CARDIO_VASCULAR_SYSTEM=@CARDIO_VASCULAR_SYSTEM,CENTRAL_NERVOUS_SYSTEM=@CENTRAL_NERVOUS_SYSTEM,ABDOMEN=@ABDOMEN,SKIN=@SKIN,ECG=@ECG,PFT=@PFT,AUDIO=@AUDIO,XRAY=@XRAY,Refer_To_Eye_pecialist_of_DV_Correction=@Refer_To_Eye_pecialist_of_DV_Correction,Decrease_Stress_With_Relaxation_Excercise=@Decrease_Stress_With_Relaxation_Excercise,Avoid_Spicy_Oliy_Foods=@Avoid_Spicy_Oliy_Foods,Drink_Plenty_Of_Fluids=@Drink_Plenty_Of_Fluids,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol=@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol,Maintain_Healthy_Weight=@Maintain_Healthy_Weight,Eat_Nutritious_And_Balanced_Diet=@Eat_Nutritious_And_Balanced_Diet,Advice_Specialist_Opinion=@Advice_Specialist_Opinion,RIGHT_dv=@RIGHT_dv,RIGHT_NV=@RIGHT_NV,RIGHT_COLOUR_VISION=@RIGHT_COLOUR_VISION,RIGHT_CORRECTION=@RIGHT_CORRECTION,LEFT_dv=@LEFT_dv,LEFT_NV=@LEFT_NV,LEFT_COLOUR_VISION=@LEFT_COLOUR_VISION,LEFT_CORRECTION=@LEFT_CORRECTION,IMPRESSION_RECOMMENDATION=@IMPRESSION_RECOMMENDATION,COLOUR_VISION=@COLOUR_VISION,TYPE1=@TYPE1,TYPE2=@TYPE2,ACTIVITY1=@ACTIVITY1,ACTIVITY2=@ACTIVITY2,TOTAL_KCALS1=@TOTAL_KCALS1,TOTAL_KCALS2=@TOTAL_KCALS2,DIETARYADVICE=@DIETARYADVICE,Heamogramnormal=@Heamogramnormal,Heamogramempty=@Heamogramempty,LipidEmpty=@LipidEmpty,LipidNormal=@LipidNormal,LFTEmpty=@LFTEmpty,LipidOverallEmpty=@LipidOverallEmpty,UrineNormal=@UrineNormal,UrineEmpty=@UrineEmpty,Familyhistory=@Familyhistory,CompanyName=@CompanyName,CompanyCode=@CompanyCode,Year=@Year,StaffId=@StaffId,DiagonizeDate=@DiagonizeDate,ScoreCard=@ScoreCard,ScorePFT=@ScorePFT,ScoreChronic=@ScoreChronic,ScoreExc=@ScoreExc,ScoreEcg=@ScoreEcg,ScoreFamHis=@ScoreFamHis,ScoreAduio=@ScoreAduio,HtUnit=@HtUnit,Barcode=@Barcode  where EMP_ID='" + dr["EMP_ID"].ToString() + "'", Conn);

                        //cm.ExecuteNonQuery();
                        //MessageBox.Show("tbl_PersonalDetails YES update");

                    }
                    //SqlCommand cm = new SqlCommand(strsavupdpers, Conn);
                    //cm.Parameters.AddWithValue("@Emp_id", dr["Emp_id"]);
                    //cm.Parameters.AddWithValue("@Ref_No", dr["Ref_No"]);
                    //cm.Parameters.AddWithValue("@Marital_Status", dr["Marital_Status"]);
                    //cm.Parameters.AddWithValue("@Cigarettes", dr["Cigarettes"]);
                    //cm.Parameters.AddWithValue("@Bp_at_rest", dr["Bp_at_rest"]);
                    //cm.Parameters.AddWithValue("@Weight", dr["Weight"]);
                    //cm.Parameters.AddWithValue("@Typhoid_Vaccination", dr["Typhoid_Vaccination"]);
                    //cm.Parameters.AddWithValue("@Presenting_Complaints", dr["Presenting_Complaints"]);
                    //cm.Parameters.AddWithValue("@AllergicTo", dr["AllergicTo"]);
                    //cm.Parameters.AddWithValue("@Defects_Disability", dr["Defects_Disability"]);
                    //cm.Parameters.AddWithValue("@No_of_Childrens", dr["No_of_Childrens"]);
                    //cm.Parameters.AddWithValue("@Tobacco_snuff", dr["Tobacco_snuff"]);
                    //cm.Parameters.AddWithValue("@Pulse_rate_at_rest", dr["Pulse_rate_at_rest"]);
                    //cm.Parameters.AddWithValue("@Blood_Group", dr["Blood_Group"]);
                    //cm.Parameters.AddWithValue("@TT_Injection", dr["TT_Injection"]);
                    //cm.Parameters.AddWithValue("@Present_Medications", dr["Present_Medications"]);
                    //cm.Parameters.AddWithValue("@Oral_Cavity", dr["Oral_Cavity"]);
                    //cm.Parameters.AddWithValue("@Lymph_Nodes", dr["Lymph_Nodes"]);
                    //cm.Parameters.AddWithValue("@Diet", dr["Diet"]);
                    //cm.Parameters.AddWithValue("@Alcohol", dr["Alcohol"]);
                    //cm.Parameters.AddWithValue("@Height", dr["Height"]);
                    //cm.Parameters.AddWithValue("@BMI", dr["BMI"]);
                    //cm.Parameters.AddWithValue("@De_Worming", dr["De_Worming"]);
                    //cm.Parameters.AddWithValue("@Obstric_Menstrual_History", dr["Obstric_Menstrual_History"]);
                    //cm.Parameters.AddWithValue("@Tuning_Fork_Test", dr["Tuning_Fork_Test"]);
                    //cm.Parameters.AddWithValue("@Pallor", dr["Pallor"]);
                    //cm.Parameters.AddWithValue("@FATHER_ASTHMA", dr["FATHER_ASTHMA"]);
                    //cm.Parameters.AddWithValue("@FATHER_HYPERTENSION", dr["FATHER_HYPERTENSION"]);
                    //cm.Parameters.AddWithValue("@FATHER_DIABETES", dr["FATHER_DIABETES"]);
                    //cm.Parameters.AddWithValue("@FATHER_HEART_DISEASE", dr["FATHER_HEART_DISEASE"]);
                    //cm.Parameters.AddWithValue("@FATHER_EPILEPSY", dr["FATHER_EPILEPSY"]);
                    //cm.Parameters.AddWithValue("@FATHER_CANCER", dr["FATHER_CANCER"]);
                    //cm.Parameters.AddWithValue("@FATHER_STROKE", dr["FATHER_STROKE"]);
                    //cm.Parameters.AddWithValue("@MOTHER_ASTHMA", dr["MOTHER_ASTHMA"]);
                    //cm.Parameters.AddWithValue("@MOTHER_HYPERTENSION", dr["MOTHER_HYPERTENSION"]);
                    //cm.Parameters.AddWithValue("@MOTHER_DIABETES", dr["MOTHER_DIABETES"]);
                    //cm.Parameters.AddWithValue("@MOTHER_HEART_DISEASE", dr["MOTHER_HEART_DISEASE"]);
                    //cm.Parameters.AddWithValue("@MOTHER_EPILEPSY", dr["MOTHER_EPILEPSY"]);
                    //cm.Parameters.AddWithValue("@MOTHER_CANCER", dr["MOTHER_CANCER"]);
                    //cm.Parameters.AddWithValue("@MOTHER_STROKE", dr["MOTHER_STROKE"]);
                    //cm.Parameters.AddWithValue("@BROTHER_ASTHMA", dr["BROTHER_ASTHMA"]);
                    //cm.Parameters.AddWithValue("@BROTHER_HYPERTENSION", dr["BROTHER_HYPERTENSION"]);
                    //cm.Parameters.AddWithValue("@BROTHER_DIABETES", dr["BROTHER_DIABETES"]);
                    //cm.Parameters.AddWithValue("@BROTHER_HEART_DISEASE", dr["BROTHER_HEART_DISEASE"]);
                    //cm.Parameters.AddWithValue("@BROTHER_EPILEPSY", dr["BROTHER_EPILEPSY"]);
                    //cm.Parameters.AddWithValue("@BROTHER_CANCER", dr["BROTHER_CANCER"]);
                    //cm.Parameters.AddWithValue("@BROTHER_STROKE", dr["BROTHER_STROKE"]);
                    //cm.Parameters.AddWithValue("@SISTER_ASTHMA", dr["SISTER_ASTHMA"]);
                    //cm.Parameters.AddWithValue("@SISTER_HYPERTENSION", dr["SISTER_HYPERTENSION"]);
                    //cm.Parameters.AddWithValue("@SISTER_DIABETES", dr["SISTER_DIABETES"]);
                    //cm.Parameters.AddWithValue("@SISTER_HEART_DISEASE", dr["SISTER_HEART_DISEASE"]);
                    //cm.Parameters.AddWithValue("@SISTER_EPILEPSY", dr["SISTER_EPILEPSY"]);
                    //cm.Parameters.AddWithValue("@SISTER_CANCER", dr["SISTER_CANCER"]);
                    //cm.Parameters.AddWithValue("@SISTER_STROKE", dr["SISTER_STROKE"]);
                    //cm.Parameters.AddWithValue("@Heamogram", dr["Heamogram"]);
                    //cm.Parameters.AddWithValue("@Total_WBC", dr["Total_WBC"]);
                    //cm.Parameters.AddWithValue("@VDRL", dr["VDRL"]);
                    //cm.Parameters.AddWithValue("@Salmonella_typhi_O", dr["Salmonella_typhi_O"]);
                    //cm.Parameters.AddWithValue("@Salmonella_typhi_H", dr["Salmonella_typhi_H"]);
                    //cm.Parameters.AddWithValue("@Salmonella_typhi_AH", dr["Salmonella_typhi_AH"]);
                    //cm.Parameters.AddWithValue("@Salmonella_typhi_BH", dr["Salmonella_typhi_BH"]);
                    //cm.Parameters.AddWithValue("@Neutrophils", dr["Neutrophils"]);
                    //cm.Parameters.AddWithValue("@Lymphocytes", dr["Lymphocytes"]);
                    //cm.Parameters.AddWithValue("@Eosinophils", dr["Eosinophils"]);
                    //cm.Parameters.AddWithValue("@Basiphil", dr["Basiphil"]);
                    //cm.Parameters.AddWithValue("@Monocytes", dr["Monocytes"]);
                    //cm.Parameters.AddWithValue("@Red_Blood_Cells", dr["Red_Blood_Cells"]);
                    //cm.Parameters.AddWithValue("@P_C_V", dr["P_C_V"]);
                    //cm.Parameters.AddWithValue("@M_C_V", dr["M_C_V"]);
                    //cm.Parameters.AddWithValue("@M_C_H", dr["M_C_H"]);
                    //cm.Parameters.AddWithValue("@M_C_H_C", dr["M_C_H_C"]);
                    //cm.Parameters.AddWithValue("@E_S_R_1hour", dr["E_S_R_1hour"]);
                    //cm.Parameters.AddWithValue("@BLOOD_SUGAR_RANDOM", dr["BLOOD_SUGAR_RANDOM"]);
                    //cm.Parameters.AddWithValue("@SerumCreatinine", dr["SerumCreatinine"]);
                    //cm.Parameters.AddWithValue("@Urea", dr["Urea"]);
                    //cm.Parameters.AddWithValue("@BLOOD_SUGAR_FASTING", dr["BLOOD_SUGAR_FASTING"]);
                    //cm.Parameters.AddWithValue("@TOTAL_CHOLESTROL", dr["TOTAL_CHOLESTROL"]);
                    //cm.Parameters.AddWithValue("@HDL_CHOLESTROL", dr["HDL_CHOLESTROL"]);
                    //cm.Parameters.AddWithValue("@VLDL", dr["VLDL"]);
                    //cm.Parameters.AddWithValue("@LDH", dr["LDH"]);
                    //cm.Parameters.AddWithValue("@TRIGLYCERIDERS", dr["TRIGLYCERIDERS"]);
                    //cm.Parameters.AddWithValue("@LDL_CHOLESTROL", dr["LDL_CHOLESTROL"]);
                    //cm.Parameters.AddWithValue("@CHOLESTROL_RATIO", dr["CHOLESTROL_RATIO"]);
                    //cm.Parameters.AddWithValue("@S_BILIRUBIN", dr["S_BILIRUBIN"]);
                    //cm.Parameters.AddWithValue("@SGPT", dr["SGPT"]);
                    //cm.Parameters.AddWithValue("@TOTAL_PROTEIN", dr["TOTAL_PROTEIN"]);
                    //cm.Parameters.AddWithValue("@GLOBULIN", dr["GLOBULIN"]);
                    //cm.Parameters.AddWithValue("@SGOT", dr["SGOT"]);
                    //cm.Parameters.AddWithValue("@SAP", dr["SAP"]);
                    //cm.Parameters.AddWithValue("@LFT_ALBUMIN", dr["LFT_ALBUMIN"]);
                    //cm.Parameters.AddWithValue("@AG_RATIO", dr["AG_RATIO"]);
                    //cm.Parameters.AddWithValue("@Colour", dr["Colour"]);
                    //cm.Parameters.AddWithValue("@Appearance", dr["Appearance"]);
                    //cm.Parameters.AddWithValue("@Reaction", dr["Reaction"]);
                    //cm.Parameters.AddWithValue("@ALBUMIN", dr["ALBUMIN"]);
                    //cm.Parameters.AddWithValue("@SUGAR", dr["SUGAR"]);
                    //cm.Parameters.AddWithValue("@Micro_PUS_Cell", dr["Micro_PUS_Cell"]);
                    //cm.Parameters.AddWithValue("@Micro_EPITHELIAL_CELLS", dr["Micro_EPITHELIAL_CELLS"]);
                    //cm.Parameters.AddWithValue("@Micro_RBC_CAST", dr["Micro_RBC_CAST"]);
                    //cm.Parameters.AddWithValue("@Micro_CRYSTALS", dr["Micro_CRYSTALS"]);
                    //cm.Parameters.AddWithValue("@Micro_OTHERS", dr["Micro_OTHERS"]);
                    //cm.Parameters.AddWithValue("@Stool_PUS_CELL", dr["Stool_PUS_CELL"]);
                    //cm.Parameters.AddWithValue("@Stool_RBCS", dr["Stool_RBCS"]);
                    //cm.Parameters.AddWithValue("@Stool_MUCUS", dr["Stool_MUCUS"]);
                    //cm.Parameters.AddWithValue("@Stool_TROPHOZOITES", dr["Stool_TROPHOZOITES"]);
                    //cm.Parameters.AddWithValue("@Stool_OVA", dr["Stool_OVA"]);
                    //cm.Parameters.AddWithValue("@Stool_CYST", dr["Stool_CYST"]);
                    //cm.Parameters.AddWithValue("@Stool_MICRO_ORGANISM", dr["Stool_MICRO_ORGANISM"]);
                    //cm.Parameters.AddWithValue("@Stool_Others", dr["Stool_Others"]);
                    //cm.Parameters.AddWithValue("@Stool_CULTURE_and_SENSITIVITY", dr["Stool_CULTURE_and_SENSITIVITY"]);
                    //cm.Parameters.AddWithValue("@RESPIRATORY_SYSTEM", dr["RESPIRATORY_SYSTEM"]);
                    //cm.Parameters.AddWithValue("@CARDIO_VASCULAR_SYSTEM", dr["CARDIO_VASCULAR_SYSTEM"]);
                    //cm.Parameters.AddWithValue("@CENTRAL_NERVOUS_SYSTEM", dr["CENTRAL_NERVOUS_SYSTEM"]);
                    //cm.Parameters.AddWithValue("@ABDOMEN", dr["ABDOMEN"]);
                    //cm.Parameters.AddWithValue("@SKIN", dr["SKIN"]);
                    //cm.Parameters.AddWithValue("@ECG", dr["ECG"]);
                    //cm.Parameters.AddWithValue("@PFT", dr["PFT"]);
                    //cm.Parameters.AddWithValue("@AUDIO", dr["AUDIO"]);
                    //cm.Parameters.AddWithValue("@XRAY", dr["XRAY"]);
                    //cm.Parameters.AddWithValue("@Refer_To_Eye_pecialist_of_DV_Correction", dr["Refer_To_Eye_pecialist_of_DV_Correction"]);
                    //cm.Parameters.AddWithValue("@Decrease_Stress_With_Relaxation_Excercise", dr["Decrease_Stress_With_Relaxation_Excercise"]);
                    //cm.Parameters.AddWithValue("@Avoid_Spicy_Oliy_Foods", dr["Avoid_Spicy_Oliy_Foods"]);
                    //cm.Parameters.AddWithValue("@Drink_Plenty_Of_Fluids", dr["Drink_Plenty_Of_Fluids"]);
                    //cm.Parameters.AddWithValue("@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol", dr["Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol"]);
                    //cm.Parameters.AddWithValue("@Maintain_Healthy_Weight", dr["Maintain_Healthy_Weight"]);
                    //cm.Parameters.AddWithValue("@Eat_Nutritious_And_Balanced_Diet", dr["Eat_Nutritious_And_Balanced_Diet"]);
                    //cm.Parameters.AddWithValue("@Advice_Specialist_Opinion", dr["Advice_Specialist_Opinion"]);
                    //cm.Parameters.AddWithValue("@RIGHT_dv", dr["RIGHT_dv"]);
                    //cm.Parameters.AddWithValue("@RIGHT_NV", dr["RIGHT_NV"]);
                    //cm.Parameters.AddWithValue("@RIGHT_COLOUR_VISION", dr["RIGHT_COLOUR_VISION"]);
                    //cm.Parameters.AddWithValue("@RIGHT_CORRECTION", dr["RIGHT_CORRECTION"]);
                    //cm.Parameters.AddWithValue("@LEFT_dv", dr["LEFT_dv"]);
                    //cm.Parameters.AddWithValue("@LEFT_NV", dr["LEFT_NV"]);
                    //cm.Parameters.AddWithValue("@LEFT_COLOUR_VISION", dr["LEFT_COLOUR_VISION"]);
                    //cm.Parameters.AddWithValue("@LEFT_CORRECTION", dr["LEFT_CORRECTION"]);
                    //cm.Parameters.AddWithValue("@IMPRESSION_RECOMMENDATION", dr["IMPRESSION_RECOMMENDATION"]);
                    //cm.Parameters.AddWithValue("@COLOUR_VISION", dr["COLOUR_VISION"]);
                    //cm.Parameters.AddWithValue("@TYPE1", dr["TYPE1"]);
                    //cm.Parameters.AddWithValue("@TYPE2", dr["TYPE2"]);
                    //cm.Parameters.AddWithValue("@ACTIVITY1", dr["ACTIVITY1"]);
                    //cm.Parameters.AddWithValue("@ACTIVITY2", dr["ACTIVITY2"]);
                    //cm.Parameters.AddWithValue("@TOTAL_KCALS1", dr["TOTAL_KCALS1"]);
                    //cm.Parameters.AddWithValue("@TOTAL_KCALS2", dr["TOTAL_KCALS2"]);
                    //cm.Parameters.AddWithValue("@DIETARYADVICE", dr["DIETARYADVICE"]);
                    //cm.Parameters.AddWithValue("@Heamogramnormal", dr["Heamogramnormal"]);
                    //cm.Parameters.AddWithValue("@Heamogramempty", dr["Heamogramempty"]);
                    //cm.Parameters.AddWithValue("@LipidEmpty", dr["LipidEmpty"]);
                    //cm.Parameters.AddWithValue("@LipidNormal", dr["LipidNormal"]);
                    //cm.Parameters.AddWithValue("@LFTEmpty", dr["LFTEmpty"]);
                    //cm.Parameters.AddWithValue("@LipidOverallEmpty", dr["LipidOverallEmpty"]);
                    //cm.Parameters.AddWithValue("@UrineNormal", dr["UrineNormal"]);
                    //cm.Parameters.AddWithValue("@UrineEmpty", dr["UrineEmpty"]);
                    //cm.Parameters.AddWithValue("@Familyhistory", dr["Familyhistory"]);
                    //cm.Parameters.AddWithValue("@CompanyName", dr["CompanyName"]);
                    //cm.Parameters.AddWithValue("@CompanyCode", dr["CompanyCode"]);
                    //cm.Parameters.AddWithValue("@Year", dr["Year"]);
                    //cm.Parameters.AddWithValue("@StaffId", dr["StaffId"]);
                    //cm.Parameters.AddWithValue("@DiagonizeDate", dr["DiagonizeDate"]);
                    //cm.Parameters.AddWithValue("@ScoreCard", dr["ScoreCard"]);
                    //cm.Parameters.AddWithValue("@ScorePFT", dr["ScorePFT"]);
                    //cm.Parameters.AddWithValue("@ScoreChronic", dr["ScoreChronic"]);
                    //cm.Parameters.AddWithValue("@ScoreExc", dr["ScoreExc"]);
                    //cm.Parameters.AddWithValue("@ScoreEcg", dr["ScoreEcg"]);
                    //cm.Parameters.AddWithValue("@ScoreFamHis", dr["ScoreFamHis"]);
                    //cm.Parameters.AddWithValue("@ScoreAduio", dr["ScoreAduio"]);
                    //cm.Parameters.AddWithValue("@HtUnit", dr["HtUnit"]);
                    //cm.Parameters.AddWithValue("@Barcode", dr["Barcode"]);
                    //cm.ExecuteNonQuery();


                    SqlCommand cmdcnc = new SqlCommand("select * from tbl_EmployeeMaster where EMP_ID='" + dr["EMP_ID"].ToString() + "'", connhd);
                    SqlDataReader drc = cmdcnc.ExecuteReader();

                    while (drc.Read())
                    {

                        //SqlCommand cm1 = new SqlCommand("select * from tbl_EmployeeMaster where EMP_ID='" + dr["EMP_ID"].ToString() + "'", connhd);
                        ////cm1.Parameters.AddWithValue("@FDt", dtFDt.EditValue);
                        //cm1.ExecuteNonQuery();
                        //SqlDataAdapter ad1 = new SqlDataAdapter(cm1);
                        //DataTable d1 = new DataTable();
                        //ad1.Fill(d1);

                        //txtOPening.Text = drc[0].ToString();


                        SqlCommand cdb = new SqlCommand("select * from tbl_EmployeeMaster where EMP_ID='" + dr["EMP_ID"].ToString() + "'", Conn);

                        SqlDataAdapter drb = new SqlDataAdapter(cdb);
                        DataTable dtb = new DataTable("tbl_EmployeeMaster");

                        drb.Fill(dtb);



                        if (dtb.Rows.Count == 0)
                        {

                            strsavupdemp = "insert into tbl_EmployeeMaster (CompanyName,CompanyCode,Emp_ID,Plant,Department,Grade,LastName,Sex,Age,Ref_No,experience,bloodgroup,EmailID,photo,BarCode,YEAR,Title,Area,Branch,Division,Designation,DOJ,DOB,gra,Eligibility,outtime,LFT) values (@CompanyName,@CompanyCode,@Emp_ID,@Plant,@Department,@Grade,@LastName,@Sex,@Age,@Ref_No,@experience,@bloodgroup,@EmailID,@photo,@BarCode,@YEAR,@Title,@Area,@Branch,@Division,@Designation,@DOJ,@DOB,@gra,@Eligibility,@outtime,@LFT)";
                            SqlCommand cma = new SqlCommand(strsavupdemp, Conn);
                            //cma.Parameters.AddWithValue("@Emp_id", drc["Emp_id"]);
                            cma.Parameters.AddWithValue("@CompanyName", drc["CompanyName"]);
                            cma.Parameters.AddWithValue("@CompanyCode", drc["CompanyCode"]);
                            cma.Parameters.AddWithValue("@Emp_ID", drc["Emp_ID"]);
                            cma.Parameters.AddWithValue("@Plant", drc["Plant"]);
                            cma.Parameters.AddWithValue("@Department", drc["Department"]);
                            cma.Parameters.AddWithValue("@Grade", drc["Grade"]);
                            cma.Parameters.AddWithValue("@LastName", drc["LastName"]);
                            cma.Parameters.AddWithValue("@Sex", drc["Sex"]);
                            cma.Parameters.AddWithValue("@Age", drc["Age"]);
                            cma.Parameters.AddWithValue("@Ref_No", drc["Ref_No"]);
                            cma.Parameters.AddWithValue("@experience", drc["experience"]);
                            cma.Parameters.AddWithValue("@bloodgroup", drc["bloodgroup"]);
                            cma.Parameters.AddWithValue("@EmailID", drc["EmailID"]);
                            cma.Parameters.AddWithValue("@photo", drc["photo"]);
                            cma.Parameters.AddWithValue("@BarCode", drc["BarCode"]);
                            cma.Parameters.AddWithValue("@YEAR", drc["YEAR"]);
                            cma.Parameters.AddWithValue("@Title", drc["Title"]);
                            cma.Parameters.AddWithValue("@Area", drc["Area"]);
                            cma.Parameters.AddWithValue("@Branch", drc["Branch"]);
                            cma.Parameters.AddWithValue("@Division", drc["Division"]);
                            cma.Parameters.AddWithValue("@Designation", drc["Designation"]);
                            cma.Parameters.AddWithValue("@DOJ", drc["DOJ"]);
                            cma.Parameters.AddWithValue("@DOB", drc["DOB"]);
                            cma.Parameters.AddWithValue("@gra", drc["gra"]);
                            cma.Parameters.AddWithValue("@Eligibility", drc["Eligibility"]);
                            cma.Parameters.AddWithValue("@outtime", drc["outtime"]);
                            cma.Parameters.AddWithValue("@LFT", drc["LFT"]);
                            //cma.Parameters.AddWithValue("@LFT", "YES");
                            cma.ExecuteNonQuery();
                            //MessageBox.Show(dr["EMP_ID"].ToString());
                            //MessageBox.Show("tbl_EmployeeMaster NO insert");

                        }
                        else
                        {

                            //strsavupdemp = "update tbl_EmployeeMaster set CompanyName=@CompanyName,CompanyCode=@CompanyCode,Plant=@Plant,Department=@Department,Grade=@Grade,LastName=@LastName,Sex=@Sex,Age=@Age,Ref_No=@Ref_No,experience=@experience,bloodgroup=@bloodgroup,EmailID=@EmailID,BarCode=@BarCode,YEAR=@YEAR,Title=@Title,Area=@Area,Branch=@Branch,Division=@Division,Designation=@Designation,DOJ=@DOJ,DOB=@DOB,gra=@gra,Eligibility=@Eligibility,outtime=@outtime  where EMP_ID='" + dr["EMP_ID"].ToString() + "'";
                            //MessageBox.Show("tbl_EmployeeMaster YES update");

                        }
                        //SqlCommand cma = new SqlCommand(strsavupdemp, Conn);
                        ////cma.Parameters.AddWithValue("@Emp_id", drc["Emp_id"]);
                        //cma.Parameters.AddWithValue("@CompanyName", drc["CompanyName"]);
                        //cma.Parameters.AddWithValue("@CompanyCode", drc["CompanyCode"]);
                        //cma.Parameters.AddWithValue("@Emp_ID", drc["Emp_ID"]);
                        //cma.Parameters.AddWithValue("@Plant", drc["Plant"]);
                        //cma.Parameters.AddWithValue("@Department", drc["Department"]);
                        //cma.Parameters.AddWithValue("@Grade", drc["Grade"]);
                        //cma.Parameters.AddWithValue("@LastName", drc["LastName"]);
                        //cma.Parameters.AddWithValue("@Sex", drc["Sex"]);
                        //cma.Parameters.AddWithValue("@Age", drc["Age"]);
                        //cma.Parameters.AddWithValue("@Ref_No", drc["Ref_No"]);
                        //cma.Parameters.AddWithValue("@experience", drc["experience"]);
                        //cma.Parameters.AddWithValue("@bloodgroup", drc["bloodgroup"]);
                        //cma.Parameters.AddWithValue("@EmailID", drc["EmailID"]);
                        ////cma.Parameters.AddWithValue("@photo", drc["photo"]);
                        //cma.Parameters.AddWithValue("@BarCode", drc["BarCode"]);
                        //cma.Parameters.AddWithValue("@YEAR", drc["YEAR"]);
                        //cma.Parameters.AddWithValue("@Title", drc["Title"]);
                        //cma.Parameters.AddWithValue("@Area", drc["Area"]);
                        //cma.Parameters.AddWithValue("@Branch", drc["Branch"]);
                        //cma.Parameters.AddWithValue("@Division", drc["Division"]);
                        //cma.Parameters.AddWithValue("@Designation", drc["Designation"]);
                        //cma.Parameters.AddWithValue("@DOJ", drc["DOJ"]);
                        //cma.Parameters.AddWithValue("@DOB", drc["DOB"]);
                        //cma.Parameters.AddWithValue("@gra", drc["gra"]);
                        //cma.Parameters.AddWithValue("@Eligibility", drc["Eligibility"]);
                        //cma.Parameters.AddWithValue("@outtime", drc["outtime"]);
                        //cma.Parameters.AddWithValue("@LFT", drc["LFT"]);
                        ////cma.Parameters.AddWithValue("@LFT", "YES");
                        //cma.ExecuteNonQuery();

                    }


                }
            }
            connhd.Close();

            Conn.Close();
            MessageBox.Show("COMPLETED ");
            //SqlDataAdapter dahd = new SqlDataAdapter();
            //DataSet dshd = new DataSet();
            //DataTable dthd = new DataTable();

            //dahd.SelectCommand = new SqlCommand(@"SELECT *  FROM tbl_EmployeeMaster where Emp_ID='" + txtempno.Text + "'", connhd);
            //dahd.Fill(dshd, "tbl_EmployeeMaster");
            //dthd = dshd.Tables["tbl_EmployeeMaster"];

            //if ((dshd.Tables[0].Rows.Count > 0) && (dshd.Tables[0].Rows[0]["photo"].ToString() != ""))
            //{
            //    ImgData = (byte[])dshd.Tables[0].Rows[0]["Photo"];
            //    PhotoConv();
            //    connhd.Close();
            //}
            //else
            //{
            //    imgemp.Source = null;
         
        }
        private bool IsNumber(string Text) 
            {
            
             int output;
             return int.TryParse(Text, out output);
            
          }
        private void txtKsheet_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text != "." && IsNumber(e.Text) == false)
            {
                e.Handled = true;
            }
            else if (e.Text == ".")
            {
                if (((TextBox)sender).Text.IndexOf(e.Text) > -1)
                {
                    e.Handled = true;
                }
            }
        }

        private void btnGridView_Click(object sender, RoutedEventArgs e)
        {            
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from tbl_abnormal where id=490";
            cmd.Connection=Conn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable("tbl_abnormal");
            da.Fill(dt);

            Dg1.ItemsSource = dt.DefaultView;
        }

        private void txtempame_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtempame.Text.Trim() == "")
            {
                return;
            }

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from tbl_abnormal where lastname like '%" + txtempame.Text.Trim() + "%' order by lastname,department,emp_id";
            //Ref_No='" + txtempno.Text.Trim() + "'"
            cmd.Connection = Conn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable("tbl_abnormal");
            da.Fill(dt);

            Dg1.ItemsSource = dt.DefaultView;
        }



    }
}
