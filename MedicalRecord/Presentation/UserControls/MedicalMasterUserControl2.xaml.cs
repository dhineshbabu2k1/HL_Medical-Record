using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MedicalRecord.Bussiness_Logic;
using System.Data;
using System.IO;
using System.Windows.Controls.Primitives;
using System.ComponentModel;
using System.Collections;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for MedicalMasterUserControl2.xaml
    /// </summary>
    public partial class MedicalMasterUserControl2 : UserControl
    {
        #region declaration
        MedicalMasterBO objMedMasBO = new MedicalMasterBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        BackOfcBO ClsObjBackofc = new BackOfcBO();
        DataTable dt = new DataTable();
        private DataRow loadedPersonalRow = null;
        #endregion

        public MedicalMasterUserControl2()
        {
            InitializeComponent();
            bindcombo();
            cmbCompanycode.Text = Properties.Settings.Default.CompCode;
            cmbcompname.Text = Properties.Settings.Default.CompName;
            clear();
        }

        private void bindcombo()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjOrgBO.getcombobindDetails("GetMainDetailcombobind");
                if (dt.Rows.Count > 0)
                {
                    cmbcompname.ItemsSource = ((IListSource)dt).GetList();
                    cmbcompname.DisplayMemberPath = "OrgName";
                    cmbcompname.SelectedValuePath = "id";
                }
                dt = new DataTable();
                dt = ObjOrgBO.getcombobindDetails("Getcombobinddet");
                if (dt.Rows.Count > 0)
                {
                    cmbCompanycode.ItemsSource = ((IListSource)dt).GetList();
                    cmbCompanycode.DisplayMemberPath = "OrgCode";
                    cmbCompanycode.SelectedValuePath = "id";
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void clear()
        {
            try
            {
                loadedPersonalRow = null;
                txtrefno.Text = "";
                lblid.Content = "0";
                txtempno.Text = "";
                txtage.Text = "";
                txtsex.Text = "";
                txtempame.Text = "";
                txtagentplant.Text = "";
                txtdept.Text = "";
                imgemp.Source = null;

                // Clear Faeces
                cmbBacFaecesConsistency.Text = "-";
                cmbBacFaecesMucus.Text = "-";
                cmbBacFaecesLeucocytes.Text = "-";
                cmbBacFaecesErythrocytes.Text = "-";
                cmbBacFaecesParasites.Text = "-";
                cmbBacFaecesShigella.Text = "-";
                cmbBacFaecesCampylobacter.Text = "-";
                cmbBacFaecesAeromonas.Text = "-";

                // Clear Urine
                cmbBacUrineAppearance.Text = "-";
                cmbBacUrinePusCells.Text = "-";
                cmbBacUrineErythrocytes.Text = "-";
                cmbBacUrineBacteria.Text = "-";
                cmbBacUrineYeastCells.Text = "-";
                cmbBacUrineCulture.Text = "-";
                cmbBacUrineCultureSensitivity.Text = "-";

                // Clear Dysentery
                cmbBacDysenterySpecimen.Text = "-";
                cmbBacDysenteryConsistency.Text = "-";
                cmbBacDysenteryMucus.Text = "-";
                cmbBacDysenteryCulture.Text = "-";
                cmbBacDysenteryGramStain.Text = "-";
                cmbBacDysenteryBiochemicalId.Text = "-";
                cmbBacDysenteryAntibioticSusceptibility.Text = "-";
                cmbBacDysenteryFinalReport.Text = "-";

                // Clear Typhoid
                cmbBioTyphoidSpecimen.Text = "-";
                cmbBioTyphoidCulture.Text = "-";
                cmbBioTyphoidOrganismIsolated.Text = "-";
                cmbBioTyphoidStain.Text = "-";
                cmbBioTyphoidBiochemicalId.Text = "-";
                cmbBioTyphoidSerotyping.Text = "-";
                cmbBioTyphoidAntibioticSusceptibility.Text = "-";
                cmbBioTyphoidFinalInterpretation.Text = "-";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private string GetLoadedVal(string colName)
        {
            if (loadedPersonalRow != null && loadedPersonalRow.Table.Columns.Contains(colName) && loadedPersonalRow[colName] != DBNull.Value)
            {
                return loadedPersonalRow[colName].ToString();
            }
            return "";
        }

        private DateTime GetLoadedDate()
        {
            if (loadedPersonalRow != null && loadedPersonalRow.Table.Columns.Contains("DiagonizeDate") && loadedPersonalRow["DiagonizeDate"] != DBNull.Value)
            {
                DateTime dtVal;
                if (DateTime.TryParse(loadedPersonalRow["DiagonizeDate"].ToString(), out dtVal))
                {
                    return dtVal;
                }
            }
            return DateTime.Now;
        }

        private bool GetLoadedBool(string colName)
        {
            if (loadedPersonalRow != null && loadedPersonalRow.Table.Columns.Contains(colName) && loadedPersonalRow[colName] != DBNull.Value)
            {
                bool bVal;
                if (bool.TryParse(loadedPersonalRow[colName].ToString(), out bVal))
                {
                    return bVal;
                }
            }
            return false;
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

        #region Events
        void Enter_Keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Return)
                {
                    MoveToNextUIElement(e);
                }
                if (e.Key == Key.F3) TabMedicalmaster2.SelectedIndex = 0;
                if (e.Key == Key.F4) TabMedicalmaster2.SelectedIndex = 1;
                if (e.Key == Key.F5) TabMedicalmaster2.SelectedIndex = 2;
                if (e.Key == Key.F6) TabMedicalmaster2.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        void textbox_Keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Return)
                {
                    MoveToNextUIElement(e);
                }
                if (e.Key == Key.F3) TabMedicalmaster2.SelectedIndex = 0;
                if (e.Key == Key.F4) TabMedicalmaster2.SelectedIndex = 1;
                if (e.Key == Key.F5) TabMedicalmaster2.SelectedIndex = 2;
                if (e.Key == Key.F6) TabMedicalmaster2.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        void shortCut_keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.F3) TabMedicalmaster2.SelectedIndex = 0;
                if (e.Key == Key.F4) TabMedicalmaster2.SelectedIndex = 1;
                if (e.Key == Key.F5) TabMedicalmaster2.SelectedIndex = 2;
                if (e.Key == Key.F6) TabMedicalmaster2.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void TabItem_PreviewMouseDown_1(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Stkpnlbtncntrl.Visibility = Visibility.Visible;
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

        private void cmbCompanycode_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                cmbcompname.SelectedValue = cmbCompanycode.SelectedValue;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void cmbCompanycode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void cmbcompname_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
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

        private void cmbcompname_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                cmbCompanycode.SelectedValue = cmbcompname.SelectedValue;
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

        private void txtrefno_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    GetEmployeeDetails(txtrefno.Text);
                    MoveToNextUIElement(e);
                }
                if (e.Key == Key.F3) TabMedicalmaster2.SelectedIndex = 0;
                if (e.Key == Key.F4) TabMedicalmaster2.SelectedIndex = 1;
                if (e.Key == Key.F5) TabMedicalmaster2.SelectedIndex = 2;
                if (e.Key == Key.F6) TabMedicalmaster2.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void txtempno_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    GetEmployeeDetailsById(txtempno.Text);
                    MoveToNextUIElement(e);
                }
                if (e.Key == Key.F3) TabMedicalmaster2.SelectedIndex = 0;
                if (e.Key == Key.F4) TabMedicalmaster2.SelectedIndex = 1;
                if (e.Key == Key.F5) TabMedicalmaster2.SelectedIndex = 2;
                if (e.Key == Key.F6) TabMedicalmaster2.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        #endregion

        #region Data Loading
        void GetEmployeeDetails(string ref_no)
        {
            try
            {
                DateTime dtyear = new DateTime(Convert.ToInt32(_Calendar.DisplayDate.Year), Convert.ToInt32(_Calendar.DisplayDate.Month), 01);
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                dt = objMedMasBO.GetPersonalDetails("", ref_no, "GetDetailsByRefNo", dtyear, cmbCompanycode.Text);
                if (dt.Rows.Count > 0)
                {
                    loadedPersonalRow = dt.Rows[0];
                    lblid.Content = dt.Rows[0]["id"].ToString();
                    txtempno.Text = dt.Rows[0]["Emp_Id"].ToString();

                    cmbBacFaecesConsistency.Text = dt.Rows[0]["BacFaeces_Consistency"].ToString();
                    cmbBacFaecesMucus.Text = dt.Rows[0]["BacFaeces_Mucus"].ToString();
                    cmbBacFaecesLeucocytes.Text = dt.Rows[0]["BacFaeces_Leucocytes"].ToString();
                    cmbBacFaecesErythrocytes.Text = dt.Rows[0]["BacFaeces_Erythrocytes"].ToString();
                    cmbBacFaecesParasites.Text = dt.Rows[0]["BacFaeces_Parasites"].ToString();
                    cmbBacFaecesShigella.Text = dt.Rows[0]["BacFaeces_Shigella"].ToString();
                    cmbBacFaecesCampylobacter.Text = dt.Rows[0]["BacFaeces_Campylobacter"].ToString();
                    cmbBacFaecesAeromonas.Text = dt.Rows[0]["BacFaeces_Aeromonas"].ToString();

                    cmbBacUrineAppearance.Text = dt.Rows[0]["BacUrine_Appearance"].ToString();
                    cmbBacUrinePusCells.Text = dt.Rows[0]["BacUrine_PusCells"].ToString();
                    cmbBacUrineErythrocytes.Text = dt.Rows[0]["BacUrine_Erythrocytes"].ToString();
                    cmbBacUrineBacteria.Text = dt.Rows[0]["BacUrine_Bacteria"].ToString();
                    cmbBacUrineYeastCells.Text = dt.Rows[0]["BacUrine_YeastCells"].ToString();
                    cmbBacUrineCulture.Text = dt.Rows[0]["BacUrine_Culture"].ToString();
                    cmbBacUrineCultureSensitivity.Text = dt.Rows[0]["BacUrine_CultureSensitivity"].ToString();

                    if (dt.Columns.Contains("BacDysentery_Specimen"))
                    {
                        cmbBacDysenterySpecimen.Text = dt.Rows[0]["BacDysentery_Specimen"].ToString();
                        cmbBacDysenteryConsistency.Text = dt.Rows[0]["BacDysentery_Consistency"].ToString();
                        cmbBacDysenteryMucus.Text = dt.Rows[0]["BacDysentery_Mucus"].ToString();
                        cmbBacDysenteryCulture.Text = dt.Rows[0]["BacDysentery_Culture"].ToString();
                        cmbBacDysenteryGramStain.Text = dt.Rows[0]["BacDysentery_GramStain"].ToString();
                        cmbBacDysenteryBiochemicalId.Text = dt.Rows[0]["BacDysentery_BiochemicalId"].ToString();
                        cmbBacDysenteryAntibioticSusceptibility.Text = dt.Rows[0]["BacDysentery_AntibioticSusceptibility"].ToString();
                        cmbBacDysenteryFinalReport.Text = dt.Rows[0]["BacDysentery_FinalReport"].ToString();

                        cmbBioTyphoidSpecimen.Text = dt.Rows[0]["BioTyphoid_Specimen"].ToString();
                        cmbBioTyphoidCulture.Text = dt.Rows[0]["BioTyphoid_Culture"].ToString();
                        cmbBioTyphoidOrganismIsolated.Text = dt.Rows[0]["BioTyphoid_OrganismIsolated"].ToString();
                        cmbBioTyphoidStain.Text = dt.Rows[0]["BioTyphoid_Stain"].ToString();
                        cmbBioTyphoidBiochemicalId.Text = dt.Rows[0]["BioTyphoid_BiochemicalId"].ToString();
                        cmbBioTyphoidSerotyping.Text = dt.Rows[0]["BioTyphoid_Serotyping"].ToString();
                        cmbBioTyphoidAntibioticSusceptibility.Text = dt.Rows[0]["BioTyphoid_AntibioticSusceptibility"].ToString();
                        cmbBioTyphoidFinalInterpretation.Text = dt.Rows[0]["BioTyphoid_FinalInterpretation"].ToString();
                    }
                }
                else
                {
                    clear();
                    MessageBox.Show("Personal Details record not found in Medical Master 1! Please fill and save Medical Record 1 before entering Bacteriological / Biological test records.", "Medical Record 1 Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                ds = objMedMasBO.GetEmployeeDetailsBO(ref_no, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        txtsex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();
                        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();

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
                        txtempno.Text = "";
                        txtage.Text = "";
                        txtsex.Text = "";
                        txtempame.Text = "";
                        txtagentplant.Text = "";
                        txtdept.Text = "";
                        imgemp.Source = null;
                    }
                }
                else
                {
                    txtrefno.Text = "";
                    txtempno.Text = "";
                    txtage.Text = "";
                    txtsex.Text = "";
                    txtempame.Text = "";
                    txtagentplant.Text = "";
                    txtdept.Text = "";
                    imgemp.Source = null;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        void GetEmployeeDetailsById(string Emp_Id)
        {
            try
            {
                DateTime dtyear = new DateTime(Convert.ToInt32(_Calendar.DisplayDate.Year), Convert.ToInt32(_Calendar.DisplayDate.Month), 01);
                DataTable dt = new DataTable();
                dt = objMedMasBO.GetPersonalDetails(Emp_Id, "", "GetDetailsByEmpId", dtyear, cmbCompanycode.Text);
                if (dt.Rows.Count > 0)
                {
                    loadedPersonalRow = dt.Rows[0];
                    lblid.Content = dt.Rows[0]["id"].ToString();
                    txtrefno.Text = dt.Rows[0]["Ref_no"].ToString();

                    cmbBacFaecesConsistency.Text = dt.Rows[0]["BacFaeces_Consistency"].ToString();
                    cmbBacFaecesMucus.Text = dt.Rows[0]["BacFaeces_Mucus"].ToString();
                    cmbBacFaecesLeucocytes.Text = dt.Rows[0]["BacFaeces_Leucocytes"].ToString();
                    cmbBacFaecesErythrocytes.Text = dt.Rows[0]["BacFaeces_Erythrocytes"].ToString();
                    cmbBacFaecesParasites.Text = dt.Rows[0]["BacFaeces_Parasites"].ToString();
                    cmbBacFaecesShigella.Text = dt.Rows[0]["BacFaeces_Shigella"].ToString();
                    cmbBacFaecesCampylobacter.Text = dt.Rows[0]["BacFaeces_Campylobacter"].ToString();
                    cmbBacFaecesAeromonas.Text = dt.Rows[0]["BacFaeces_Aeromonas"].ToString();

                    cmbBacUrineAppearance.Text = dt.Rows[0]["BacUrine_Appearance"].ToString();
                    cmbBacUrinePusCells.Text = dt.Rows[0]["BacUrine_PusCells"].ToString();
                    cmbBacUrineErythrocytes.Text = dt.Rows[0]["BacUrine_Erythrocytes"].ToString();
                    cmbBacUrineBacteria.Text = dt.Rows[0]["BacUrine_Bacteria"].ToString();
                    cmbBacUrineYeastCells.Text = dt.Rows[0]["BacUrine_YeastCells"].ToString();
                    cmbBacUrineCulture.Text = dt.Rows[0]["BacUrine_Culture"].ToString();
                    cmbBacUrineCultureSensitivity.Text = dt.Rows[0]["BacUrine_CultureSensitivity"].ToString();

                    if (dt.Columns.Contains("BacDysentery_Specimen"))
                    {
                        cmbBacDysenterySpecimen.Text = dt.Rows[0]["BacDysentery_Specimen"].ToString();
                        cmbBacDysenteryConsistency.Text = dt.Rows[0]["BacDysentery_Consistency"].ToString();
                        cmbBacDysenteryMucus.Text = dt.Rows[0]["BacDysentery_Mucus"].ToString();
                        cmbBacDysenteryCulture.Text = dt.Rows[0]["BacDysentery_Culture"].ToString();
                        cmbBacDysenteryGramStain.Text = dt.Rows[0]["BacDysentery_GramStain"].ToString();
                        cmbBacDysenteryBiochemicalId.Text = dt.Rows[0]["BacDysentery_BiochemicalId"].ToString();
                        cmbBacDysenteryAntibioticSusceptibility.Text = dt.Rows[0]["BacDysentery_AntibioticSusceptibility"].ToString();
                        cmbBacDysenteryFinalReport.Text = dt.Rows[0]["BacDysentery_FinalReport"].ToString();

                        cmbBioTyphoidSpecimen.Text = dt.Rows[0]["BioTyphoid_Specimen"].ToString();
                        cmbBioTyphoidCulture.Text = dt.Rows[0]["BioTyphoid_Culture"].ToString();
                        cmbBioTyphoidOrganismIsolated.Text = dt.Rows[0]["BioTyphoid_OrganismIsolated"].ToString();
                        cmbBioTyphoidStain.Text = dt.Rows[0]["BioTyphoid_Stain"].ToString();
                        cmbBioTyphoidBiochemicalId.Text = dt.Rows[0]["BioTyphoid_BiochemicalId"].ToString();
                        cmbBioTyphoidSerotyping.Text = dt.Rows[0]["BioTyphoid_Serotyping"].ToString();
                        cmbBioTyphoidAntibioticSusceptibility.Text = dt.Rows[0]["BioTyphoid_AntibioticSusceptibility"].ToString();
                        cmbBioTyphoidFinalInterpretation.Text = dt.Rows[0]["BioTyphoid_FinalInterpretation"].ToString();
                    }
                }
                else
                {
                    clear();
                    MessageBox.Show("Personal Details record not found in Medical Master 1! Please fill and save Medical Record 1 before entering Bacteriological / Biological test records.", "Medical Record 1 Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                DataSet ds = new DataSet();
                ds = objMedMasBO.GetEmployeeDetailsByIdBO(Emp_Id, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        txtsex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();
                        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();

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
                        txtempno.Text = "";
                        txtage.Text = "";
                        txtsex.Text = "";
                        txtempame.Text = "";
                        txtagentplant.Text = "";
                        txtdept.Text = "";
                        imgemp.Source = null;
                    }
                }
                else
                {
                    txtrefno.Text = "";
                    txtempno.Text = "";
                    txtage.Text = "";
                    txtsex.Text = "";
                    txtempame.Text = "";
                    txtagentplant.Text = "";
                    txtdept.Text = "";
                    imgemp.Source = null;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        #endregion

        #region Buttons
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            clear();
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnsave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtrefno.Text != "" && txtempno.Text != "")
                {
                    bool? result = false;
                    DateTime dtyear = new DateTime(Convert.ToInt32(_Calendar.DisplayDate.Year), Convert.ToInt32(_Calendar.DisplayDate.Month), 01);

                    if (lblid.Content.ToString() == "0" || string.IsNullOrEmpty(lblid.Content.ToString()))
                    {
                        result = objMedMasBO.MedPersonalDetailsPart2InsertionBO(
                            txtrefno.Text, txtempno.Text, cmbcompname.Text, cmbCompanycode.Text, dtyear, GetLoadedVal("HtUnit"), GetLoadedDate(),
                            cmbBacFaecesConsistency.Text, cmbBacFaecesMucus.Text, cmbBacFaecesLeucocytes.Text, cmbBacFaecesErythrocytes.Text,
                            cmbBacFaecesParasites.Text, cmbBacFaecesShigella.Text, cmbBacFaecesCampylobacter.Text, cmbBacFaecesAeromonas.Text,
                            cmbBacUrineAppearance.Text, cmbBacUrinePusCells.Text, cmbBacUrineErythrocytes.Text, cmbBacUrineBacteria.Text,
                            cmbBacUrineYeastCells.Text, cmbBacUrineCulture.Text, cmbBacUrineCultureSensitivity.Text,
                            GetLoadedVal("Stool_Colour"), GetLoadedVal("Stool_FormConsistency"), GetLoadedVal("Stool_VisibleBlood"), GetLoadedVal("Stool_OccultBlood"), GetLoadedVal("Stool_Reaction"), GetLoadedVal("Stool_ReducingSubstances"),
                            cmbBacDysenterySpecimen.Text, cmbBacDysenteryConsistency.Text, cmbBacDysenteryMucus.Text, cmbBacDysenteryCulture.Text, cmbBacDysenteryGramStain.Text, cmbBacDysenteryBiochemicalId.Text, cmbBacDysenteryAntibioticSusceptibility.Text, cmbBacDysenteryFinalReport.Text,
                            cmbBioTyphoidSpecimen.Text, cmbBioTyphoidCulture.Text, cmbBioTyphoidOrganismIsolated.Text, cmbBioTyphoidStain.Text, cmbBioTyphoidBiochemicalId.Text, cmbBioTyphoidSerotyping.Text, cmbBioTyphoidAntibioticSusceptibility.Text, cmbBioTyphoidFinalInterpretation.Text);

                        if (result == true)
                        {
                            MessageBox.Show("Saved Successfully", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                            clear();
                        }
                    }
                    else
                    {
                        result = objMedMasBO.MedPersonalDetailsPart2UpdationBO(
                            int.Parse(lblid.Content.ToString()), txtrefno.Text, txtempno.Text, cmbcompname.Text, cmbCompanycode.Text, dtyear, GetLoadedVal("HtUnit"), GetLoadedDate(),
                            cmbBacFaecesConsistency.Text, cmbBacFaecesMucus.Text, cmbBacFaecesLeucocytes.Text, cmbBacFaecesErythrocytes.Text,
                            cmbBacFaecesParasites.Text, cmbBacFaecesShigella.Text, cmbBacFaecesCampylobacter.Text, cmbBacFaecesAeromonas.Text,
                            cmbBacUrineAppearance.Text, cmbBacUrinePusCells.Text, cmbBacUrineErythrocytes.Text, cmbBacUrineBacteria.Text,
                            cmbBacUrineYeastCells.Text, cmbBacUrineCulture.Text, cmbBacUrineCultureSensitivity.Text,
                            GetLoadedVal("Stool_Colour"), GetLoadedVal("Stool_FormConsistency"), GetLoadedVal("Stool_VisibleBlood"), GetLoadedVal("Stool_OccultBlood"), GetLoadedVal("Stool_Reaction"), GetLoadedVal("Stool_ReducingSubstances"),
                            cmbBacDysenterySpecimen.Text, cmbBacDysenteryConsistency.Text, cmbBacDysenteryMucus.Text, cmbBacDysenteryCulture.Text, cmbBacDysenteryGramStain.Text, cmbBacDysenteryBiochemicalId.Text, cmbBacDysenteryAntibioticSusceptibility.Text, cmbBacDysenteryFinalReport.Text,
                            cmbBioTyphoidSpecimen.Text, cmbBioTyphoidCulture.Text, cmbBioTyphoidOrganismIsolated.Text, cmbBioTyphoidStain.Text, cmbBioTyphoidBiochemicalId.Text, cmbBioTyphoidSerotyping.Text, cmbBioTyphoidAntibioticSusceptibility.Text, cmbBioTyphoidFinalInterpretation.Text);

                        if (result == true)
                        {
                            MessageBox.Show("Updated Successfully", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                            clear();
                        }
                    }
                    txtrefno.Focus();
                }
                else
                {
                    MessageBox.Show("Please enter Ref No and Emp ID.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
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
