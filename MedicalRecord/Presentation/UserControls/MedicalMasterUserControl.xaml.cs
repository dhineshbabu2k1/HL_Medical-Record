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
using System.Data.OleDb;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for MedicalMasterUserControl.xaml
    /// </summary>
    public partial class MedicalMasterUserControl : UserControl
    {
        #region declaration
        MedicalMasterBO objMedMasBO = new MedicalMasterBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();

        BackOfcBO ClsObjBackofc = new BackOfcBO();

        DataTable dt = new DataTable();
        private DataRow loadedPersonalRow = null;
        #endregion

        double weight = 0, height = 0;
        int SCBP = 0, SCBGL = 0, SCLP = 0, SCRFT = 0, SCAGE = 0, SCSMOK = 0, SCALC = 0, SCFH = 0, SCPFT = 0, SCEX = 0, SCHAG = 0, SCSYD = 0, SCBLI = 0, SCAUDI = 0, SCECG = 0;

        public MedicalMasterUserControl()
        {
            InitializeComponent();            
            bindcombo();
            cmbCompanycode.Text = Properties.Settings.Default.CompCode;
            cmbcompname.Text=Properties.Settings.Default.CompName;            
            hidefields();
            RdbCms.IsChecked = true;

        }

        #region KeyDown Events

        /*  EnterKey Focus Event */
        void textbox_Keydown(object sender, KeyEventArgs e)
        {
          
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false) MoveToNextUIElement(e);

                /* Keydown for tab shorcut*/
                if (e.Key == Key.F3)
                {
                    TabMedicalmaster.SelectedIndex = 0;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F4)
                {
                    TabMedicalmaster.SelectedIndex = 1;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F5)
                {
                    TabMedicalmaster.SelectedIndex = 2;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F6)
                {
                    TabMedicalmaster.SelectedIndex = 3;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F7)
                {
                    TabMedicalmaster.SelectedIndex = 4;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F8)
                {
                    TabMedicalmaster.SelectedIndex = 5;
                    Stkpnlbtncntrl.Visibility = Visibility.Visible;
                }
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
                if(e.Key==Key.Return)
                {
                MoveToNextUIElement(e);                
                }
                /* Keydown for tab shorcut*/
                if (e.Key == Key.F3)
                {
                    TabMedicalmaster.SelectedIndex = 0;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F4)
                {
                    TabMedicalmaster.SelectedIndex = 1;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F5)
                {
                    TabMedicalmaster.SelectedIndex = 2;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F6)
                {
                    TabMedicalmaster.SelectedIndex = 3;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F7)
                {
                    TabMedicalmaster.SelectedIndex = 4;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F8)
                {
                    TabMedicalmaster.SelectedIndex = 5;
                    Stkpnlbtncntrl.Visibility = Visibility.Visible;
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

        void shortCut_keydown(object sender, KeyEventArgs e)
        {
            try
            {               
                /* Keydown for tab shorcut*/
                if (e.Key == Key.F3)
                {
                    TabMedicalmaster.SelectedIndex = 0;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F4)
                {
                    TabMedicalmaster.SelectedIndex = 1;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F5)
                {
                    TabMedicalmaster.SelectedIndex = 2;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F6)
                {
                    TabMedicalmaster.SelectedIndex = 3;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F7)
                {
                    TabMedicalmaster.SelectedIndex = 4;
                    Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
                }
                if (e.Key == Key.F8)
                {
                    TabMedicalmaster.SelectedIndex = 5;
                    Stkpnlbtncntrl.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #endregion 
        
        #region Hiddenregion

        void hidefields()
        {
            try
            {
                ClsObjBackofc = new BackOfcBO();
                dt = new DataTable();
                dt = ClsObjBackofc.getDetBO(cmbCompanycode.Text);
                if (dt.Rows.Count > 0)
                {
                    if (!(bool)dt.Rows[0]["LipPro"])
                    {
                        tblipid.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["biocheblood"])
                    {
                        gpbiochemblood.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["biochechol"])
                    {
                        gbbiochemchol.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["LFT"])
                    {
                        gblft.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["Urine"])
                    {
                        tburine.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["phyex"])
                    {
                        gbphyex.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["cheex"])
                    {
                        gbcheex.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["micex"])
                    {
                        gbmicex.Visibility = Visibility.Collapsed;
                    }
                    if (!(bool)dt.Rows[0]["stool"])
                    {
                        gbstool.Visibility = Visibility.Collapsed;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #endregion

        private void txtrefno_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    GetEmployeeDetails(txtrefno.Text);
                    MoveToNextUIElement(e);
                }
                /* Keydown for tab shorcut*/
                if (e.Key == Key.F3)
                {
                    TabMedicalmaster.SelectedIndex = 0;
                }
                if (e.Key == Key.F4)
                {
                    TabMedicalmaster.SelectedIndex = 1;
                }
                if (e.Key == Key.F5)
                {
                    TabMedicalmaster.SelectedIndex = 2;
                }
                if (e.Key == Key.F6)
                {
                    TabMedicalmaster.SelectedIndex = 3;
                }
                if (e.Key == Key.F7)
                {
                    TabMedicalmaster.SelectedIndex = 4;
                }
                if (e.Key == Key.F8)
                {
                    TabMedicalmaster.SelectedIndex = 5;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #region Shahul
        /*Get details based on Ref_No(K.Sheet no)*/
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
                    cmbmaritalstatus.Text = dt.Rows[0]["Marital_Status"].ToString();
                    cmbcigarettes.Text = dt.Rows[0]["Cigarettes"].ToString();
                    cmbbprest.Text = dt.Rows[0]["Bp_at_rest"].ToString();
                    if (dt.Rows[0]["HtUnit"].ToString() == "Cms")
                    {
                        RdbCms.IsChecked = true;
                    }
                    else
                    {
                        RdbFeet.IsChecked = true;
                    }
                    txtweight.Text = dt.Rows[0]["Weight"].ToString();
                    cmbtypoid.Text = dt.Rows[0]["Typhoid_Vaccination"].ToString();
                    txtpresenting.Text = dt.Rows[0]["Presenting_Complaints"].ToString();
                    txtallergic.Text = dt.Rows[0]["AllergicTo"].ToString();
                    txtdefects.Text = dt.Rows[0]["Defects_Disability"].ToString();
                    txtnoofchildrens.Text = dt.Rows[0]["No_of_Childrens"].ToString();
                    cmbtobacco.Text = dt.Rows[0]["Tobacco_snuff"].ToString();
                    txtpulserate.Text = dt.Rows[0]["Pulse_rate_at_rest"].ToString();
                    cmbbloodgroup.Text = dt.Rows[0]["Blood_Group"].ToString();
                    cmbttinjection.Text = dt.Rows[0]["TT_Injection"].ToString();
                    txtpresentmed.Text = dt.Rows[0]["Present_Medications"].ToString();
                    txtoralcavity.Text = dt.Rows[0]["Oral_Cavity"].ToString();
                    txtlymph.Text = dt.Rows[0]["Lymph_Nodes"].ToString();
                    cmbdiet.Text = dt.Rows[0]["Diet"].ToString();
                    cmbalcohol.Text = dt.Rows[0]["Alcohol"].ToString();
                    txtheight.Text = dt.Rows[0]["Height"].ToString();
                    txtbmi.Text = dt.Rows[0]["BMI"].ToString();
                    cmbdeworming.Text = dt.Rows[0]["De_Worming"].ToString();
                    txtobstric.Text = dt.Rows[0]["Obstric_Menstrual_History"].ToString();
                    txttuningfork.Text = dt.Rows[0]["Tuning_Fork_Test"].ToString();
                    txtpallor.Text = dt.Rows[0]["Pallor"].ToString();
                    if ((bool)dt.Rows[0]["FamilyHistory"] == false)
                    {
                        chkfamilyhistory.IsChecked = false;
                    }
                    else
                    {
                        chkfamilyhistory.IsChecked = true;
                    }
                    cmbfatasthma.Text = dt.Rows[0]["FATHER_ASTHMA"].ToString();
                    cmbfathypertension.Text = dt.Rows[0]["FATHER_HYPERTENSION"].ToString();
                    cmbfatDiabetes.Text = dt.Rows[0]["FATHER_DIABETES"].ToString();
                    cmbfatheartdisease.Text = dt.Rows[0]["FATHER_HEART_DISEASE"].ToString();
                    cmbfatepilepsy.Text = dt.Rows[0]["FATHER_EPILEPSY"].ToString();
                    cmbfatcancer.Text = dt.Rows[0]["FATHER_CANCER"].ToString();
                    cmbfatstroke.Text = dt.Rows[0]["FATHER_STROKE"].ToString();
                    cmbMotasthma.Text = dt.Rows[0]["MOTHER_ASTHMA"].ToString();
                    cmbMothypertension.Text = dt.Rows[0]["MOTHER_HYPERTENSION"].ToString();
                    cmbMotDiabetes.Text = dt.Rows[0]["MOTHER_DIABETES"].ToString();
                    cmbmotheartdisease.Text = dt.Rows[0]["MOTHER_HEART_DISEASE"].ToString();
                    cmbMotepilepsy.Text = dt.Rows[0]["MOTHER_EPILEPSY"].ToString();
                    cmbMotcancer.Text = dt.Rows[0]["MOTHER_CANCER"].ToString();
                    cmbMotstroke.Text = dt.Rows[0]["MOTHER_STROKE"].ToString();
                    cmbBroasthma.Text = dt.Rows[0]["BROTHER_ASTHMA"].ToString();
                    cmbBrohypertension.Text = dt.Rows[0]["BROTHER_HYPERTENSION"].ToString();
                    cmbbroDiabetes.Text = dt.Rows[0]["BROTHER_DIABETES"].ToString();
                    cmbBroheartdisease.Text = dt.Rows[0]["BROTHER_HEART_DISEASE"].ToString();
                    cmbbroepilepsy.Text = dt.Rows[0]["BROTHER_EPILEPSY"].ToString();
                    cmbbrocancer.Text = dt.Rows[0]["BROTHER_CANCER"].ToString();
                    cmbBrostroke.Text = dt.Rows[0]["BROTHER_STROKE"].ToString();
                    cmbsisasthma.Text = dt.Rows[0]["SISTER_ASTHMA"].ToString();
                    cmbSishypertension.Text = dt.Rows[0]["SISTER_HYPERTENSION"].ToString();
                    cmbsisDiabetes.Text = dt.Rows[0]["SISTER_DIABETES"].ToString();
                    cmbsisheartdisease.Text = dt.Rows[0]["SISTER_HEART_DISEASE"].ToString();
                    cmbsisepilepsy.Text = dt.Rows[0]["SISTER_EPILEPSY"].ToString();
                    cmbsiscancer.Text = dt.Rows[0]["SISTER_CANCER"].ToString();
                    cmbsisstroke.Text = dt.Rows[0]["SISTER_STROKE"].ToString();   
                    if ((bool)dt.Rows[0]["Heamogramnormal"] == false)
                    {
                        chknormalval.IsChecked = false;
                    }
                    else
                    {
                        chknormalval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Heamogramempty"] == false)
                    {
                        emptyval.IsChecked = false;
                    }
                    else
                    {
                        emptyval.IsChecked = true;
                    }
                    txtheamogram.Text = dt.Rows[0]["Heamogram"].ToString();
                    txtTotwbc.Text = dt.Rows[0]["Total_WBC"].ToString();
                    txtvdrl.Text = dt.Rows[0]["VDRL"].ToString();
                    txtsalo.Text = dt.Rows[0]["Salmonella_typhi_O"].ToString();
                    txtsalh.Text = dt.Rows[0]["Salmonella_typhi_H"].ToString();
                    txtsalah.Text = dt.Rows[0]["Salmonella_typhi_AH"].ToString();
                    txtsalbh.Text = dt.Rows[0]["Salmonella_typhi_BH"].ToString();
                    txtneutro.Text = dt.Rows[0]["Neutrophils"].ToString();
                    txtlympocytes.Text = dt.Rows[0]["Lymphocytes"].ToString();
                    txteosinophils.Text = dt.Rows[0]["Eosinophils"].ToString();
                    txtbasiphil.Text = dt.Rows[0]["Basiphil"].ToString();
                    txtmonocytes.Text = dt.Rows[0]["Monocytes"].ToString();
                    txtredbloodcells.Text = dt.Rows[0]["Red_Blood_Cells"].ToString();
                    txtpcv.Text = dt.Rows[0]["P_C_V"].ToString();
                    txtmcv.Text = dt.Rows[0]["M_C_V"].ToString();
                    txtmch.Text = dt.Rows[0]["M_C_H"].ToString();
                    txtmchc.Text = dt.Rows[0]["M_C_H_C"].ToString();
                    txtesr1hour.Text = dt.Rows[0]["E_S_R_1hour"].ToString(); 
                    if ((bool)dt.Rows[0]["LipidEmpty"] == false)
                    {
                        chklipidempty.IsChecked = false;
                    }
                    else
                    {
                        chklipidempty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LFTEmpty"] == false)
                    {
                        chklftempty.IsChecked = false;
                    }
                    else
                    {
                        chklftempty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LipidNormal"] == false)
                    {
                        chknorval.IsChecked = false;
                    }
                    else
                    {
                        chknorval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LipidOverallEmpty"] == false)
                    {
                        chkemptval.IsChecked = false;
                    }
                    else
                    {
                        chkemptval.IsChecked = true;
                    }
                    txtbloodsugarrandom.Text = dt.Rows[0]["BLOOD_SUGAR_RANDOM"].ToString();
                    txtserumcreatinine.Text = dt.Rows[0]["SerumCreatinine"].ToString();
                    txturea.Text = dt.Rows[0]["Urea"].ToString();
                    if (dt.Columns.Contains("BUN") && dt.Rows[0]["BUN"] != DBNull.Value)
                    {
                        txtbun.Text = dt.Rows[0]["BUN"].ToString();
                    }
                    txtbloodsugarfasting.Text = dt.Rows[0]["BLOOD_SUGAR_FASTING"].ToString();
                    txttotcholestrol.Text = dt.Rows[0]["TOTAL_CHOLESTROL"].ToString();
                    txthdlcholestrol.Text = dt.Rows[0]["HDL_CHOLESTROL"].ToString();
                    txtvldl.Text = dt.Rows[0]["VLDL"].ToString();
                    txtldh.Text = dt.Rows[0]["LDH"].ToString();
                    txttriglyceriders.Text = dt.Rows[0]["TRIGLYCERIDERS"].ToString();
                    txtldlcholestrol.Text = dt.Rows[0]["LDL_CHOLESTROL"].ToString();
                    txtcholestrolratio.Text = dt.Rows[0]["CHOLESTROL_RATIO"].ToString();
                    txtsbilirubin.Text = dt.Rows[0]["S_BILIRUBIN"].ToString();
                    txtsgpt.Text = dt.Rows[0]["SGPT"].ToString();
                    txttotprotein.Text = dt.Rows[0]["TOTAL_PROTEIN"].ToString();
                    txtglobulin.Text = dt.Rows[0]["GLOBULIN"].ToString();
                    txtsgot.Text = dt.Rows[0]["SGOT"].ToString();
                    txtsap.Text = dt.Rows[0]["SAP"].ToString();
                    txtalbumin.Text = dt.Rows[0]["LFT_ALBUMIN"].ToString();
                    txtagratio.Text = dt.Rows[0]["AG_RATIO"].ToString();
                    if ((bool)dt.Rows[0]["UrineNormal"] == false)
                    {
                        chknormval.IsChecked = false;
                    }
                    else
                    {
                        chknormval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["UrineEmpty"] == false)
                    {
                        chkemptyval.IsChecked = false;
                    }
                    else
                    {
                        chkemptyval.IsChecked = true;
                    }
                    cmbcolor.Text = dt.Rows[0]["Colour"].ToString();
                    cmbapperance.Text = dt.Rows[0]["Appearance"].ToString();
                    txtreaction.Text = dt.Rows[0]["Reaction"].ToString();
                    cmbalbumin.Text = dt.Rows[0]["ALBUMIN"].ToString();
                    txtsugar.Text = dt.Rows[0]["SUGAR"].ToString();
                    txtpuscell.Text = dt.Rows[0]["Micro_PUS_Cell"].ToString();
                    txtepitheialcells.Text = dt.Rows[0]["Micro_EPITHELIAL_CELLS"].ToString();
                    txtrbcscast.Text = dt.Rows[0]["Micro_RBC_CAST"].ToString();
                    txtcrystals.Text = dt.Rows[0]["Micro_CRYSTALS"].ToString();
                    txtothers.Text = dt.Rows[0]["Micro_OTHERS"].ToString();
                    txtpus.Text = dt.Rows[0]["Stool_PUS_CELL"].ToString();
                    txtrbcs.Text = dt.Rows[0]["Stool_RBCS"].ToString();
                    txtmucus.Text = dt.Rows[0]["Stool_MUCUS"].ToString();
                    txttrophozoites.Text = dt.Rows[0]["Stool_TROPHOZOITES"].ToString();
                    txtova.Text = dt.Rows[0]["Stool_OVA"].ToString();
                    txtcyst.Text = dt.Rows[0]["Stool_CYST"].ToString();
                    txtmicroorg.Text = dt.Rows[0]["Stool_MICRO_ORGANISM"].ToString();
                    txtother.Text = dt.Rows[0]["Stool_Others"].ToString();
                    txtstool.Text = dt.Rows[0]["Stool_CULTURE_and_SENSITIVITY"].ToString();
                    txtrespiratorysys.Text = dt.Rows[0]["RESPIRATORY_SYSTEM"].ToString();
                    txtcardiosys.Text = dt.Rows[0]["CARDIO_VASCULAR_SYSTEM"].ToString();
                    txtcentralsys.Text = dt.Rows[0]["CENTRAL_NERVOUS_SYSTEM"].ToString();
                    txtabdomen.Text = dt.Rows[0]["ABDOMEN"].ToString();
                    txtskin.Text = dt.Rows[0]["SKIN"].ToString();
                    txtecg.Text = dt.Rows[0]["ECG"].ToString();
                    txtpft.Text = dt.Rows[0]["PFT"].ToString();
                    txtaudio.Text = dt.Rows[0]["AUDIO"].ToString();
                    txtxray.Text = dt.Rows[0]["XRAY"].ToString();
                    if ((bool)dt.Rows[0]["Refer_To_Eye_pecialist_of_DV_Correction"] == false)
                    {
                        chkrefertoeye.IsChecked = false;
                    }
                    else
                    {
                        chkrefertoeye.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Decrease_Stress_With_Relaxation_Excercise"] == false)
                    {
                        chkdecstress.IsChecked = false;
                    }
                    else
                    {
                        chkdecstress.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Avoid_Spicy_Oliy_Foods"]== false)
                    {
                        chkavoidspicyoily.IsChecked = false;
                    }
                    else
                    {
                        chkavoidspicyoily.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Drink_Plenty_Of_Fluids"]== false)
                    {
                        chkdrinkplenty.IsChecked = false;
                    }
                    else
                    {
                        chkdrinkplenty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol"]== false)
                    {
                        chkstopsmoking.IsChecked = false;
                    }
                    else
                    {
                        chkstopsmoking.IsChecked = true;
                    }
                    if ((bool) dt.Rows[0]["Maintain_Healthy_Weight"]== false)
                    {
                        chkmaintainhealthy.IsChecked = false; 
                    }
                    else
                    {
                        chkmaintainhealthy.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Eat_Nutritious_And_Balanced_Diet"]== false)
                    {
                        chkeatnutritious.IsChecked = false;
                    }
                    else
                    {
                        chkeatnutritious.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["DIETARYADVICE"] == false)
                    {
                        chkdiet.IsChecked = false;
                    }
                    else
                    {
                        chkdiet.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Advice_Specialist_Opinion"] == false)
                    {
                        ckbopinion.IsChecked = false;
                    }
                    else
                    {
                        ckbopinion.IsChecked = true;
                    }
                    txtdvright.Text = dt.Rows[0]["RIGHT_dv"].ToString();
                    txtnvright.Text = dt.Rows[0]["RIGHT_NV"].ToString();
                    txtcolorvisionright.Text = dt.Rows[0]["RIGHT_COLOUR_VISION"].ToString();
                    txtcorrectionright.Text = dt.Rows[0]["RIGHT_CORRECTION"].ToString();
                    txtdvleft.Text = dt.Rows[0]["LEFT_dv"].ToString();
                    txtnvleft.Text = dt.Rows[0]["LEFT_NV"].ToString();
                    txtcolorvisionleft.Text = dt.Rows[0]["LEFT_COLOUR_VISION"].ToString();
                    txtcorrectionleft.Text = dt.Rows[0]["LEFT_CORRECTION"].ToString();
                    cmbimpression.Text = dt.Rows[0]["IMPRESSION_RECOMMENDATION"].ToString();
                    cmbcolorvision.Text = dt.Rows[0]["COLOUR_VISION"].ToString();
                    txttype1.Text = dt.Rows[0]["TYPE1"].ToString();
                    txttype2.Text = dt.Rows[0]["TYPE2"].ToString();
                    txtactivity1.Text = dt.Rows[0]["ACTIVITY1"].ToString();
                    txtactivity2.Text = dt.Rows[0]["ACTIVITY2"].ToString();
                    txttotcal1.Text = dt.Rows[0]["TOTAL_KCALS1"].ToString();
                    txttotcal2.Text = dt.Rows[0]["TOTAL_KCALS2"].ToString();

                    txtPFT.Text = dt.Rows[0]["ScorePFT"].ToString();
                    txtecgsc.Text = dt.Rows[0]["ScoreEcg"].ToString();
                    txtchroic.Text = dt.Rows[0]["ScoreChronic"].ToString();
                    txtexc.Text = dt.Rows[0]["ScoreExc"].ToString();
                    txtaudiome.Text = dt.Rows[0]["ScoreAduio"].ToString();
                    txtfamhis.Text = dt.Rows[0]["ScoreFamHis"].ToString();
                    dpdiadate.SelectedDate = (DateTime)dt.Rows[0]["DiagonizeDate"];

                    txtplatecount.Text = dt.Rows[0]["plateletcount"].ToString();
                    txturicacid.Text = dt.Rows[0]["uricacid"].ToString();
                    txtGammaGT.Text = dt.Rows[0]["gammagt"].ToString();
                    txttsh.Text = dt.Rows[0]["tsh"].ToString();
                    
                    txtpsa.Text = dt.Rows[0]["psa"].ToString();
                    txtVertigo.Text = dt.Rows[0]["Vertigo"].ToString();
                    txtPotentialHydrogen.Text = dt.Rows[0]["PotentialHydrogen"].ToString();
                    txtHemoglobin_A1c_HbA1c.Text = dt.Rows[0]["Hemoglobin_A1c_HbA1c"].ToString();
                    cboHBsAg.Text = dt.Rows[0]["HBsAg"].ToString();
                    cboHIV.Text = dt.Rows[0]["HIV"].ToString();
                    txtt3.Text = dt.Rows[0]["T3"].ToString();
                    txtt4.Text = dt.Rows[0]["T4"].ToString();
                    txtUrineLead.Text = dt.Rows[0]["UrineLead"].ToString();   // NEW
                    txtpBloodLead.Text = dt.Rows[0]["pBloodLead"].ToString(); // NEW
                    if (dt.Columns.Contains("SerumSodium")) txtserumsodium.Text = dt.Rows[0]["SerumSodium"].ToString();
                    if (dt.Columns.Contains("SerumPotassium")) txtserumpotassium.Text = dt.Rows[0]["SerumPotassium"].ToString();
                    if (dt.Columns.Contains("SerumChloride")) txtserumchloride.Text = dt.Rows[0]["SerumChloride"].ToString();
                    if (dt.Columns.Contains("SerumCalcium")) txtserumcalcium.Text = dt.Rows[0]["SerumCalcium"].ToString();
                    cmbHepatitisA.Text = dt.Rows[0]["Hepatitis_A"].ToString();
                    cmbHepatitisB.Text = dt.Rows[0]["Hepatitis_B"].ToString();
                    cmbStoolColour.Text = dt.Rows[0]["Stool_Colour"].ToString();
                    cmbStoolFormConsistency.Text = dt.Rows[0]["Stool_FormConsistency"].ToString();
                    cmbStoolVisibleBlood.Text = dt.Rows[0]["Stool_VisibleBlood"].ToString();
                    cmbStoolOccultBlood.Text = dt.Rows[0]["Stool_OccultBlood"].ToString();
                    cmbStoolReaction.Text = dt.Rows[0]["Stool_Reaction"].ToString();
                    cmbStoolReducingSubstances.Text = dt.Rows[0]["Stool_ReducingSubstances"].ToString();

                }
                else
                {
                    clear();
                }
                ds = objMedMasBO.GetEmployeeDetailsBO(ref_no,Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                if (ds.Tables.Count > 0 )
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        txtsex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();                       
                        txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();                        
                        //dpdiadate.SelectedDate = (DateTime)ds.Tables[0].Rows[0]["Year"];
                        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();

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
                        txtexperience.Text = "";
                       
                        dpdiadate.SelectedDate = DateTime.Now;
                        txtempame.Text = "";
                        txtagentplant.Text = "";
                        txtdept.Text = "";
                        txtgrade.Text = "";
                        imgemp.Source = null;
                    }                    
                }
                else
                {
                    txtrefno.Text = "";
                    txtempno.Text = "";
                    txtage.Text = "";
                    txtsex.Text = "";
                    txtexperience.Text = "";
                   
                    dpdiadate.SelectedDate = DateTime.Now;
                    txtempame.Text = "";
                    txtagentplant.Text = "";
                    txtdept.Text = "";
                    txtgrade.Text = "";
                    imgemp.Source = null;
                }
               
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        #endregion   
    
        /*Get details based on emp_id*/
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
                    //txtempno.Text = dt.Rows[0]["Emp_Id"].ToString();
                    cmbmaritalstatus.Text = dt.Rows[0]["Marital_Status"].ToString();
                    cmbcigarettes.Text = dt.Rows[0]["Cigarettes"].ToString();
                    cmbbprest.Text = dt.Rows[0]["Bp_at_rest"].ToString();
                    if (dt.Rows[0]["HtUnit"].ToString() == "Cms")
                    {
                        RdbCms.IsChecked = true;
                    }
                    else
                    {
                        RdbFeet.IsChecked = true;
                    }
                    txtweight.Text = dt.Rows[0]["Weight"].ToString();
                    cmbtypoid.Text = dt.Rows[0]["Typhoid_Vaccination"].ToString();
                    txtpresenting.Text = dt.Rows[0]["Presenting_Complaints"].ToString();
                    txtallergic.Text = dt.Rows[0]["AllergicTo"].ToString();
                    txtdefects.Text = dt.Rows[0]["Defects_Disability"].ToString();
                    txtnoofchildrens.Text = dt.Rows[0]["No_of_Childrens"].ToString();
                    cmbtobacco.Text = dt.Rows[0]["Tobacco_snuff"].ToString();
                    txtpulserate.Text = dt.Rows[0]["Pulse_rate_at_rest"].ToString();
                    cmbbloodgroup.Text = dt.Rows[0]["Blood_Group"].ToString();
                    cmbttinjection.Text = dt.Rows[0]["TT_Injection"].ToString();
                    txtpresentmed.Text = dt.Rows[0]["Present_Medications"].ToString();
                    txtoralcavity.Text = dt.Rows[0]["Oral_Cavity"].ToString();
                    txtlymph.Text = dt.Rows[0]["Lymph_Nodes"].ToString();
                    cmbdiet.Text = dt.Rows[0]["Diet"].ToString();
                    cmbalcohol.Text = dt.Rows[0]["Alcohol"].ToString();
                    txtheight.Text = dt.Rows[0]["Height"].ToString();
                    txtbmi.Text = dt.Rows[0]["BMI"].ToString();
                    cmbdeworming.Text = dt.Rows[0]["De_Worming"].ToString();
                    txtobstric.Text = dt.Rows[0]["Obstric_Menstrual_History"].ToString();
                    txttuningfork.Text = dt.Rows[0]["Tuning_Fork_Test"].ToString();
                    txtpallor.Text = dt.Rows[0]["Pallor"].ToString();
                    if ((bool)dt.Rows[0]["FamilyHistory"] == false)
                    {
                        chkfamilyhistory.IsChecked = false;
                    }
                    else
                    {
                        chkfamilyhistory.IsChecked = true;
                    }
                    cmbfatasthma.Text = dt.Rows[0]["FATHER_ASTHMA"].ToString();
                    cmbfathypertension.Text = dt.Rows[0]["FATHER_HYPERTENSION"].ToString();
                    cmbfatDiabetes.Text = dt.Rows[0]["FATHER_DIABETES"].ToString();
                    cmbfatheartdisease.Text = dt.Rows[0]["FATHER_HEART_DISEASE"].ToString();
                    cmbfatepilepsy.Text = dt.Rows[0]["FATHER_EPILEPSY"].ToString();
                    cmbfatcancer.Text = dt.Rows[0]["FATHER_CANCER"].ToString();
                    cmbfatstroke.Text = dt.Rows[0]["FATHER_STROKE"].ToString();
                    cmbMotasthma.Text = dt.Rows[0]["MOTHER_ASTHMA"].ToString();
                    cmbMothypertension.Text = dt.Rows[0]["MOTHER_HYPERTENSION"].ToString();
                    cmbMotDiabetes.Text = dt.Rows[0]["MOTHER_DIABETES"].ToString();
                    cmbmotheartdisease.Text = dt.Rows[0]["MOTHER_HEART_DISEASE"].ToString();
                    cmbMotepilepsy.Text = dt.Rows[0]["MOTHER_EPILEPSY"].ToString();
                    cmbMotcancer.Text = dt.Rows[0]["MOTHER_CANCER"].ToString();
                    cmbMotstroke.Text = dt.Rows[0]["MOTHER_STROKE"].ToString();
                    cmbBroasthma.Text = dt.Rows[0]["BROTHER_ASTHMA"].ToString();
                    cmbBrohypertension.Text = dt.Rows[0]["BROTHER_HYPERTENSION"].ToString();
                    cmbbroDiabetes.Text = dt.Rows[0]["BROTHER_DIABETES"].ToString();
                    cmbBroheartdisease.Text = dt.Rows[0]["BROTHER_HEART_DISEASE"].ToString();
                    cmbbroepilepsy.Text = dt.Rows[0]["BROTHER_EPILEPSY"].ToString();
                    cmbbrocancer.Text = dt.Rows[0]["BROTHER_CANCER"].ToString();
                    cmbBrostroke.Text = dt.Rows[0]["BROTHER_STROKE"].ToString();
                    cmbsisasthma.Text = dt.Rows[0]["SISTER_ASTHMA"].ToString();
                    cmbSishypertension.Text = dt.Rows[0]["SISTER_HYPERTENSION"].ToString();
                    cmbsisDiabetes.Text = dt.Rows[0]["SISTER_DIABETES"].ToString();
                    cmbsisheartdisease.Text = dt.Rows[0]["SISTER_HEART_DISEASE"].ToString();
                    cmbsisepilepsy.Text = dt.Rows[0]["SISTER_EPILEPSY"].ToString();
                    cmbsiscancer.Text = dt.Rows[0]["SISTER_CANCER"].ToString();
                    cmbsisstroke.Text = dt.Rows[0]["SISTER_STROKE"].ToString();
                    if ((bool)dt.Rows[0]["Heamogramnormal"] == false)
                    {
                        chknormalval.IsChecked = false;
                    }
                    else
                    {
                        chknormalval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Heamogramempty"] == false)
                    {
                        emptyval.IsChecked = false;
                    }
                    else
                    {
                        emptyval.IsChecked = true;
                    }
                    txtheamogram.Text = dt.Rows[0]["Heamogram"].ToString();
                    txtTotwbc.Text = dt.Rows[0]["Total_WBC"].ToString();
                    txtvdrl.Text = dt.Rows[0]["VDRL"].ToString();
                    txtsalo.Text = dt.Rows[0]["Salmonella_typhi_O"].ToString();
                    txtsalh.Text = dt.Rows[0]["Salmonella_typhi_H"].ToString();
                    txtsalah.Text = dt.Rows[0]["Salmonella_typhi_AH"].ToString();
                    txtsalbh.Text = dt.Rows[0]["Salmonella_typhi_BH"].ToString();
                    txtneutro.Text = dt.Rows[0]["Neutrophils"].ToString();
                    txtlympocytes.Text = dt.Rows[0]["Lymphocytes"].ToString();
                    txteosinophils.Text = dt.Rows[0]["Eosinophils"].ToString();
                    txtbasiphil.Text = dt.Rows[0]["Basiphil"].ToString();
                    txtmonocytes.Text = dt.Rows[0]["Monocytes"].ToString();
                    txtredbloodcells.Text = dt.Rows[0]["Red_Blood_Cells"].ToString();
                    txtpcv.Text = dt.Rows[0]["P_C_V"].ToString();
                    txtmcv.Text = dt.Rows[0]["M_C_V"].ToString();
                    txtmch.Text = dt.Rows[0]["M_C_H"].ToString();
                    txtmchc.Text = dt.Rows[0]["M_C_H_C"].ToString();
                    txtesr1hour.Text = dt.Rows[0]["E_S_R_1hour"].ToString();
                    if ((bool)dt.Rows[0]["LipidEmpty"] == false)
                    {
                        chklipidempty.IsChecked = false;
                    }
                    else
                    {
                        chklipidempty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LFTEmpty"] == false)
                    {
                        chklftempty.IsChecked = false;
                    }
                    else
                    {
                        chklftempty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LipidNormal"] == false)
                    {
                        chknorval.IsChecked = false;
                    }
                    else
                    {
                        chknorval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["LipidOverallEmpty"] == false)
                    {
                        chkemptval.IsChecked = false;
                    }
                    else
                    {
                        chkemptval.IsChecked = true;
                    }
                    txtbloodsugarrandom.Text = dt.Rows[0]["BLOOD_SUGAR_RANDOM"].ToString();
                    txtserumcreatinine.Text = dt.Rows[0]["SerumCreatinine"].ToString();
                    txturea.Text = dt.Rows[0]["Urea"].ToString();
                    if (dt.Columns.Contains("BUN") && dt.Rows[0]["BUN"] != DBNull.Value)
                    {
                        txtbun.Text = dt.Rows[0]["BUN"].ToString();
                    }
                    txtbloodsugarfasting.Text = dt.Rows[0]["BLOOD_SUGAR_FASTING"].ToString();
                    txttotcholestrol.Text = dt.Rows[0]["TOTAL_CHOLESTROL"].ToString();
                    txthdlcholestrol.Text = dt.Rows[0]["HDL_CHOLESTROL"].ToString();
                    txtvldl.Text = dt.Rows[0]["VLDL"].ToString();
                    txtldh.Text = dt.Rows[0]["LDH"].ToString();
                    txttriglyceriders.Text = dt.Rows[0]["TRIGLYCERIDERS"].ToString();
                    txtldlcholestrol.Text = dt.Rows[0]["LDL_CHOLESTROL"].ToString();
                    txtcholestrolratio.Text = dt.Rows[0]["CHOLESTROL_RATIO"].ToString();
                    txtsbilirubin.Text = dt.Rows[0]["S_BILIRUBIN"].ToString();
                    txtsgpt.Text = dt.Rows[0]["SGPT"].ToString();
                    txttotprotein.Text = dt.Rows[0]["TOTAL_PROTEIN"].ToString();
                    txtglobulin.Text = dt.Rows[0]["GLOBULIN"].ToString();
                    txtsgot.Text = dt.Rows[0]["SGOT"].ToString();
                    txtsap.Text = dt.Rows[0]["SAP"].ToString();
                    txtalbumin.Text = dt.Rows[0]["LFT_ALBUMIN"].ToString();
                    txtagratio.Text = dt.Rows[0]["AG_RATIO"].ToString();
                    if ((bool)dt.Rows[0]["UrineNormal"] == false)
                    {
                        chknormval.IsChecked = false;
                    }
                    else
                    {
                        chknormval.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["UrineEmpty"] == false)
                    {
                        chkemptyval.IsChecked = false;
                    }
                    else
                    {
                        chkemptyval.IsChecked = true;
                    }
                    cmbcolor.Text = dt.Rows[0]["Colour"].ToString();
                    cmbapperance.Text = dt.Rows[0]["Appearance"].ToString();
                    txtreaction.Text = dt.Rows[0]["Reaction"].ToString();
                    cmbalbumin.Text = dt.Rows[0]["ALBUMIN"].ToString();
                    txtsugar.Text = dt.Rows[0]["SUGAR"].ToString();
                    txtpuscell.Text = dt.Rows[0]["Micro_PUS_Cell"].ToString();
                    txtepitheialcells.Text = dt.Rows[0]["Micro_EPITHELIAL_CELLS"].ToString();
                    txtrbcscast.Text = dt.Rows[0]["Micro_RBC_CAST"].ToString();
                    txtcrystals.Text = dt.Rows[0]["Micro_CRYSTALS"].ToString();
                    txtothers.Text = dt.Rows[0]["Micro_OTHERS"].ToString();
                    txtpus.Text = dt.Rows[0]["Stool_PUS_CELL"].ToString();
                    txtrbcs.Text = dt.Rows[0]["Stool_RBCS"].ToString();
                    txtmucus.Text = dt.Rows[0]["Stool_MUCUS"].ToString();
                    txttrophozoites.Text = dt.Rows[0]["Stool_TROPHOZOITES"].ToString();
                    txtova.Text = dt.Rows[0]["Stool_OVA"].ToString();
                    txtcyst.Text = dt.Rows[0]["Stool_CYST"].ToString();
                    txtmicroorg.Text = dt.Rows[0]["Stool_MICRO_ORGANISM"].ToString();
                    txtother.Text = dt.Rows[0]["Stool_Others"].ToString();
                    txtstool.Text = dt.Rows[0]["Stool_CULTURE_and_SENSITIVITY"].ToString();
                    txtrespiratorysys.Text = dt.Rows[0]["RESPIRATORY_SYSTEM"].ToString();
                    txtcardiosys.Text = dt.Rows[0]["CARDIO_VASCULAR_SYSTEM"].ToString();
                    txtcentralsys.Text = dt.Rows[0]["CENTRAL_NERVOUS_SYSTEM"].ToString();
                    txtabdomen.Text = dt.Rows[0]["ABDOMEN"].ToString();
                    txtskin.Text = dt.Rows[0]["SKIN"].ToString();
                    txtecg.Text = dt.Rows[0]["ECG"].ToString();
                    txtpft.Text = dt.Rows[0]["PFT"].ToString();
                    txtaudio.Text = dt.Rows[0]["AUDIO"].ToString();
                    txtxray.Text = dt.Rows[0]["XRAY"].ToString();
                    if ((bool)dt.Rows[0]["Refer_To_Eye_pecialist_of_DV_Correction"] == false)
                    {
                        chkrefertoeye.IsChecked = false;
                    }
                    else
                    {
                        chkrefertoeye.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Decrease_Stress_With_Relaxation_Excercise"] == false)
                    {
                        chkdecstress.IsChecked = false;
                    }
                    else
                    {
                        chkdecstress.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Avoid_Spicy_Oliy_Foods"] == false)
                    {
                        chkavoidspicyoily.IsChecked = false;
                    }
                    else
                    {
                        chkavoidspicyoily.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Drink_Plenty_Of_Fluids"] == false)
                    {
                        chkdrinkplenty.IsChecked = false;
                    }
                    else
                    {
                        chkdrinkplenty.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol"] == false)
                    {
                        chkstopsmoking.IsChecked = false;
                    }
                    else
                    {
                        chkstopsmoking.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Maintain_Healthy_Weight"] == false)
                    {
                        chkmaintainhealthy.IsChecked = false;
                    }
                    else
                    {
                        chkmaintainhealthy.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Eat_Nutritious_And_Balanced_Diet"] == false)
                    {
                        chkeatnutritious.IsChecked = false;
                    }
                    else
                    {
                        chkeatnutritious.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["DIETARYADVICE"] == false)
                    {
                        chkdiet.IsChecked = false;
                    }
                    else
                    {
                        chkdiet.IsChecked = true;
                    }
                    if ((bool)dt.Rows[0]["Advice_Specialist_Opinion"] == false)
                    {
                        ckbopinion.IsChecked = false;
                    }
                    else
                    {
                        ckbopinion.IsChecked = true;
                    }
                    txtdvright.Text = dt.Rows[0]["RIGHT_dv"].ToString();
                    txtnvright.Text = dt.Rows[0]["RIGHT_NV"].ToString();
                    txtcolorvisionright.Text = dt.Rows[0]["RIGHT_COLOUR_VISION"].ToString();
                    txtcorrectionright.Text = dt.Rows[0]["RIGHT_CORRECTION"].ToString();
                    txtdvleft.Text = dt.Rows[0]["LEFT_dv"].ToString();
                    txtnvleft.Text = dt.Rows[0]["LEFT_NV"].ToString();
                    txtcolorvisionleft.Text = dt.Rows[0]["LEFT_COLOUR_VISION"].ToString();
                    txtcorrectionleft.Text = dt.Rows[0]["LEFT_CORRECTION"].ToString();
                    cmbimpression.Text = dt.Rows[0]["IMPRESSION_RECOMMENDATION"].ToString();
                    cmbcolorvision.Text = dt.Rows[0]["COLOUR_VISION"].ToString();
                    txttype1.Text = dt.Rows[0]["TYPE1"].ToString();
                    txttype2.Text = dt.Rows[0]["TYPE2"].ToString();
                    txtactivity1.Text = dt.Rows[0]["ACTIVITY1"].ToString();
                    txtactivity2.Text = dt.Rows[0]["ACTIVITY2"].ToString();
                    txttotcal1.Text = dt.Rows[0]["TOTAL_KCALS1"].ToString();
                    txttotcal2.Text = dt.Rows[0]["TOTAL_KCALS2"].ToString();

                    txtPFT.Text = dt.Rows[0]["ScorePFT"].ToString();
                    txtecgsc.Text = dt.Rows[0]["ScoreEcg"].ToString();
                    txtchroic.Text = dt.Rows[0]["ScoreChronic"].ToString();
                    txtexc.Text = dt.Rows[0]["ScoreExc"].ToString();
                    txtaudiome.Text = dt.Rows[0]["ScoreAduio"].ToString();
                    txtfamhis.Text = dt.Rows[0]["ScoreFamHis"].ToString();
                    dpdiadate.SelectedDate = (DateTime)dt.Rows[0]["DiagonizeDate"];

                    txtplatecount.Text = dt.Rows[0]["plateletcount"].ToString();
                    txturicacid.Text = dt.Rows[0]["uricacid"].ToString();
                    txtGammaGT.Text = dt.Rows[0]["gammagt"].ToString();
                    txttsh.Text = dt.Rows[0]["tsh"].ToString();
                    
                    txtpsa.Text = dt.Rows[0]["psa"].ToString();
                    txtVertigo.Text = dt.Rows[0]["Vertigo"].ToString();
                    txtPotentialHydrogen.Text = dt.Rows[0]["PotentialHydrogen"].ToString();
                    txtHemoglobin_A1c_HbA1c.Text = dt.Rows[0]["Hemoglobin_A1c_HbA1c"].ToString();
                    cboHBsAg.Text = dt.Rows[0]["HBsAg"].ToString();
                    cboHIV.Text = dt.Rows[0]["HIV"].ToString();
                    txtt3.Text = dt.Rows[0]["T3"].ToString();
                    txtt4.Text = dt.Rows[0]["T4"].ToString();
                    txtUrineLead.Text = dt.Rows[0]["UrineLead"].ToString();   // NEW
                    txtpBloodLead.Text = dt.Rows[0]["pBloodLead"].ToString(); // NEW
                    if (dt.Columns.Contains("SerumSodium")) txtserumsodium.Text = dt.Rows[0]["SerumSodium"].ToString();
                    if (dt.Columns.Contains("SerumPotassium")) txtserumpotassium.Text = dt.Rows[0]["SerumPotassium"].ToString();
                    if (dt.Columns.Contains("SerumChloride")) txtserumchloride.Text = dt.Rows[0]["SerumChloride"].ToString();
                    if (dt.Columns.Contains("SerumCalcium")) txtserumcalcium.Text = dt.Rows[0]["SerumCalcium"].ToString();
                    cmbHepatitisA.Text = dt.Rows[0]["Hepatitis_A"].ToString();
                    cmbHepatitisB.Text = dt.Rows[0]["Hepatitis_B"].ToString();
                    cmbStoolColour.Text = dt.Rows[0]["Stool_Colour"].ToString();
                    cmbStoolFormConsistency.Text = dt.Rows[0]["Stool_FormConsistency"].ToString();
                    cmbStoolVisibleBlood.Text = dt.Rows[0]["Stool_VisibleBlood"].ToString();
                    cmbStoolOccultBlood.Text = dt.Rows[0]["Stool_OccultBlood"].ToString();
                    cmbStoolReaction.Text = dt.Rows[0]["Stool_Reaction"].ToString();
                    cmbStoolReducingSubstances.Text = dt.Rows[0]["Stool_ReducingSubstances"].ToString();

                }
                else
                {
                    clear();
                }
                DataSet ds = new DataSet();
                ds = objMedMasBO.GetEmployeeDetailsByIdBO(Emp_Id,Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), cmbCompanycode.Text);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        txtsex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();                       
                        txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();         
                      //  dpdiadate.SelectedDate = (DateTime)ds.Tables[0].Rows[0]["Year"];
                        txtempame.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                        txtagentplant.Text = ds.Tables[0].Rows[0]["Plant"].ToString();
                        txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                        txtgrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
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
                        txtexperience.Text = "";
                        
                        dpdiadate.SelectedDate =DateTime.Now;
                        txtempame.Text = "";
                        txtagentplant.Text = "";
                        txtdept.Text = "";
                        txtgrade.Text = "-";
                        imgemp.Source = null;
                    }
                }
                else
                {
                    txtrefno.Text = "";
                    txtempno.Text = "";
                    txtage.Text = "";
                    txtsex.Text = "";
                    txtexperience.Text = "";
                    
                    dpdiadate.SelectedDate = DateTime.Now;
                    txtempame.Text = "";
                    txtagentplant.Text = "";
                    txtdept.Text = "";
                    txtgrade.Text = "-";
                    imgemp.Source = null;
                }

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Save button make visible*/
        private void TabItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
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

        /*Save button visible collapased*/
        private void TabItem_PreviewMouseDown_1(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Stkpnlbtncntrl.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }
       

        /*Fill details based on emp_no*/
        private void txtempno_KeyDown(object sender, KeyEventArgs e)
        {
            try 
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
                    GetEmployeeDetailsById(txtempno.Text);
                    MoveToNextUIElement(e);
                }
                /* Keydown for tab shorcut*/
                if (e.Key == Key.F3)
                {
                    TabMedicalmaster.SelectedIndex = 0;
                }
                if (e.Key == Key.F4)
                {
                    TabMedicalmaster.SelectedIndex = 1;
                }
                if (e.Key == Key.F5)
                {
                    TabMedicalmaster.SelectedIndex = 2;
                }
                if (e.Key == Key.F6)
                {
                    TabMedicalmaster.SelectedIndex = 3;
                }
                if (e.Key == Key.F7)
                {
                    TabMedicalmaster.SelectedIndex = 4;
                }
                if (e.Key == Key.F8)
                {
                    TabMedicalmaster.SelectedIndex = 5;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Bmi calculation based on weight focus lost*/
        private void txtweight_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (RdbFeet.IsChecked == true)
                {
                    height = double.Parse(txtheight.Text) * 30;
                }
                else
                {
                    height = double.Parse(txtheight.Text);
                }
                weight = double.Parse(txtweight.Text); 
                txtbmi.Text = Math.Round((weight/((height/100)*(height/100))),2).ToString();
                if (Convert.ToDouble(txtbmi.Text) < 18.5)
                {
                    txtscore.Text = "2";
                }
                else if (Convert.ToDouble(txtbmi.Text) >= 18.5 && Convert.ToDouble(txtbmi.Text) <= 24.9)
                {
                    txtscore.Text = "0";
                }
                else if (Convert.ToDouble(txtbmi.Text) >=25)
                {
                    txtscore.Text = "8";
                }

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
           
        }

        /*Bmi score calaculation*/
        private void txtbmi_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {               
                if (Convert.ToDouble(txtbmi.Text) < 18.5)
                {
                    txtscore.Text = "2";
                }
                else if (Convert.ToDouble(txtbmi.Text) >= 18.5 && Convert.ToDouble(txtbmi.Text) <= 24.9)
                {
                    txtscore.Text = "0";
                }
                else if (Convert.ToDouble(txtbmi.Text) >= 25)
                {
                    txtscore.Text = "8";
                }

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Marital status change*/
        private void cmbmaritalstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cmbmaritalstatus.SelectedItem.ToString() == "SINGLE")
                {
                    txtnoofchildrens.Text = "-";
                    txtnoofchildrens.IsEnabled = false;
                }
                else
                {
                    txtnoofchildrens.IsEnabled = true;
                    txtnoofchildrens.Text = "";
                }
            }
            catch (Exception ex)
            { }
        }

        private void cmbmaritalstatus_DropDownClosed(object sender, EventArgs e)
        {
            try
            {
                if (cmbmaritalstatus.SelectedIndex == 1)
                {
                    txtnoofchildrens.Text = "-";
                }
                else
                {
                    txtnoofchildrens.Text = "";
                }
            }
            catch (Exception ex)
            { }
        }

        /*Clear*/
        private void clear()
        {
            try
            {
                /*Medical Survi*/
                loadedPersonalRow = null;
                txtrefno.Text = "";
                lblid.Content = "0";
                txtempno.Text = "";
                txtage.Text = "";
                txtsex.Text = "";
                txtexperience.Text = "";
               
                dpdiadate.SelectedDate = DateTime.Now;
                txtempame.Text = "";
                txtagentplant.Text = "";
                txtdept.Text = "";
                txtgrade.Text = "-";
                cmbmaritalstatus.Text = "MARRIED";
                cmbcigarettes.Text = "NO";
                cmbbprest.Text = "";
                txtweight.Text = "";
                cmbtypoid.Text = "-";
                txtpresenting.Text = "";
                txtallergic.Text = "NIL";
                txtdefects.Text = "No Abnormality detected";
                txtnoofchildrens.Text = "";
                cmbtobacco.Text = "NO";
                txtpulserate.Text = "";
                cmbbloodgroup.Text = "";
                cmbttinjection.Text = "-";
                txtpresentmed.Text = "NIL";
                txtoralcavity.Text = "Good Hygiene";
                txtlymph.Text = "Not Palpable";
                cmbdiet.Text = "NON VEG";
                cmbalcohol.Text = "NO";
                txtheight.Text = "";
                txtbmi.Text = "";
                txtscore.Text = "";
                cmbdeworming.Text = "-";
                cmbHepatitisA.Text = "-";
                cmbHepatitisB.Text = "-";
                txtobstric.Text = "NIL";
                txttuningfork.Text = "Normal";
                txtpallor.Text = "No";
                RdbCms.IsChecked = true;

                /*Family History*/
                cmbfatasthma.Text = "NO";
                cmbfathypertension.Text = "NO";
                cmbfatDiabetes.Text = "NO";
                cmbfatheartdisease.Text = "NO";
                cmbfatepilepsy.Text = "NO";
                cmbfatcancer.Text = "NO";
                cmbfatstroke.Text = "NO";
                cmbMotasthma.Text = "NO";
                cmbMothypertension.Text = "NO";
                cmbMotDiabetes.Text = "NO";
                cmbmotheartdisease.Text = "NO";
                cmbMotepilepsy.Text = "NO";
                cmbMotcancer.Text = "NO";
                cmbMotstroke.Text = "NO";
                cmbBroasthma.Text = "NO";
                cmbBrohypertension.Text = "NO";
                cmbbroDiabetes.Text = "NO";
                cmbBroheartdisease.Text = "NO";
                cmbbroepilepsy.Text = "NO";
                cmbbrocancer.Text = "NO";
                cmbBrostroke.Text = "NO";
                cmbsisasthma.Text = "NO";
                cmbSishypertension.Text = "NO";
                cmbsisDiabetes.Text = "NO";
                cmbsisheartdisease.Text = "NO";
                cmbsisepilepsy.Text = "NO";
                cmbsiscancer.Text = "NO";
                cmbsisstroke.Text = "NO";

                /*Heamogram*/
                txtheamogram.Text = "";
                txtTotwbc.Text = "";
                txtvdrl.Text = "Negative";
                txtsalo.Text = "1:20 / dul";
                txtsalh.Text = "1:20 / dul";
                txtsalah.Text = "1:20 / dul";
                txtsalbh.Text = "1:20 / dul";
                txtneutro.Text = "";
                txtlympocytes.Text = "";
                txteosinophils.Text = "";
                txtbasiphil.Text = "";
                txtmonocytes.Text = "";
                txtredbloodcells.Text = "";
                txtpcv.Text = "";
                txtmcv.Text = "";
                txtmch.Text = "";
                txtmchc.Text = "";
                txtesr1hour.Text = "";
                txtplatecount.Text = "";

                /*Lipid*/
                txtbloodsugarrandom.Text = "";
                txtserumcreatinine.Text = "";
                txturea.Text = "";
                txtbun.Text = "";
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
                txtldh.Text = "";
                txttriglyceriders.Text = "";
                txtldlcholestrol.Text = "";
                txtcholestrolratio.Text = "";
                txtsbilirubin.Text = "";
                txtsgpt.Text = "";
                txttotprotein.Text = "";
                txtglobulin.Text = "";
                txtsgot.Text = "";
                txtsap.Text = "";
                txtalbumin.Text = "";
                txtagratio.Text = "";
                txturicacid.Text="";
                txtGammaGT.Text = "";
                txttsh.Text = "";
                txtt3.Text = "";
                txtt4.Text = "";
                txtUrineLead.Text = "";   // NEW
                txtpBloodLead.Text = "";  // NEW
                txtserumsodium.Text = "";
                txtserumpotassium.Text = "";
                txtserumchloride.Text = "";
                txtserumcalcium.Text = "";
                txtpsa.Text = "";

                /*Urine Analysis*/
                cmbcolor.Text = "PALE YELLOW";
                cmbapperance.Text = "CLEAR";
                txtreaction.Text = "ACIDIC";
                cmbalbumin.Text = "NIL";
                txtsugar.Text = "";
                txtpuscell.Text = "2-3";
                txtepitheialcells.Text = "1-2";
                txtrbcscast.Text = "NIL";
                txtcrystals.Text = "NIL";
                txtothers.Text = "NIL";
                txtpus.Text = "3-4";
                txtrbcs.Text = "";
                txtmucus.Text = "";
                txttrophozoites.Text = "";
                txtova.Text = "";
                txtcyst.Text = "";
                txtmicroorg.Text = "";
                txtother.Text = "";
                txtstool.Text = "";
                cmbStoolColour.Text = "-";
                cmbStoolFormConsistency.Text = "-";
                cmbStoolVisibleBlood.Text = "-";
                cmbStoolOccultBlood.Text = "-";
                cmbStoolReaction.Text = "-";
                cmbStoolReducingSubstances.Text = "-";

                /*SYSTEMATIC*/
                txtrespiratorysys.Text = "Normal Vasicular Breath Sounds Heard. NoRonchi . No.Crepitations";
                txtcardiosys.Text = "Apical BeatNormal  , S1+S2 Heart Normal in Apical Pulmonary Aortic & Tricuspid Areas No. Thrills/Murmers";
                txtcentralsys.Text = "Cranial Nerves are Normal No Abnormaly Detected";
                txtabdomen.Text = "Soft. No Hepatosplenomegaly";
                txtskin.Text = "Normal";
                txtecg.Text = "-";
                txtpft.Text = "Normal Expiratory Flow";
                txtaudio.Text = "Normal Hearing";
                txtxray.Text = "-";               
                chkrefertoeye.IsChecked = false;               
                chkdecstress.IsChecked = false;                
                chkavoidspicyoily.IsChecked = false;                
                chkdrinkplenty.IsChecked = false;               
                chkstopsmoking.IsChecked = false;                
                chkmaintainhealthy.IsChecked = false;                
                chkeatnutritious.IsChecked = false;                
                chkdecstress.IsChecked = false;
                txtdvright.Text = "6/6";
                txtnvright.Text = "N/6";
                txtcolorvisionright.Text = "NORMAL";
                txtcorrectionright.Text = "NORMAL";
                txtdvleft.Text = "6/6";
                txtnvleft.Text = "N/6";
                txtcolorvisionleft.Text = "NORMAL";
                txtcorrectionleft.Text = "NORMAL";
                cmbimpression.Text = "NIL";
                cmbcolorvision.Text = "NORMAL";
                txttype1.Text = "SENDENTARY WORK";
                txttype2.Text = "MODERATE WORK";
                txtactivity1.Text = "LITTLE NO EXERCISE";
                txtactivity2.Text = "MODERATE EXERCISE/SPORTS 3-5 DAYS/WEEK";
                txttotcal1.Text = "1953.72 Kcal/Days";
                txttotcal2.Text = "2523.55 Kcal/Days";
                imgemp.Source = null;                
                TabMedicalmaster.SelectedIndex = 0;
                txtVertigo.Text = "Negative";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Heamogram normal value checked*/
        private void chknormalval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                emptyval.IsChecked = false;
                Random rand= new Random();

                if (txtsex.Text.Length == 4)
                {
                    if (int.Parse(txtage.Text) < 28)
                    {                        
                        txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_malebelow28end - Utilities.Ghb_malebelow28start)+Utilities.Ghb_malebelow28start),1).ToString();
                    }
                    if (int.Parse(txtage.Text) >= 28)
                    {
                        txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_maleabove28end - Utilities.Ghb_maleabove28start) + Utilities.Ghb_maleabove28start),1).ToString(); 
                    }
                }
                else
                {
                    txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_femaleend - Utilities.Ghb_femalestart) + Utilities.Ghb_femalestart),1).ToString(); 
                }

                rand = new Random();
                //System.Windows.Forms.MessageBox.Show(Utilities.GHemoglobin_A1c_HbA1c_Start.ToString());
                txtPotentialHydrogen.Text = "7." + rand.Next(35, 45).ToString();
                rand = new Random();
                //txtHemoglobin_A1c_HbA1c.Text = txtpsa.Text = Math.Round(Utilities.GPSAStart + rand.NextDouble() * (Utilities.GPSAEnd - Utilities.GPSAStart), 1).ToString();;
                //txtHemoglobin_A1c_HbA1c.Text = Math.Round(1.1, 2.2).ToString();
                txtHemoglobin_A1c_HbA1c.Text = Math.Round((rand.NextDouble() * (Utilities.GHemoglobin_A1c_HbA1c_End - Utilities.GHemoglobin_A1c_HbA1c_Start) + Utilities.GHemoglobin_A1c_HbA1c_Start), 1).ToString();                     
                rand = new Random();
                txtTotwbc.Text = (Math.Round((rand.Next(Utilities.Gwbcstart, Utilities.Gwbcend)/100.0))*100).ToString();

                rand = new Random();
                txtneutro.Text = rand.Next(Utilities.Gneutrostart, Utilities.Gneutroend).ToString();

                rand = new Random();
                txteosinophils.Text = rand.Next(Utilities.Geosinostart, Utilities.Geosinoend).ToString();

                txtlympocytes.Text = Math.Round(Convert.ToDecimal(100 - (Convert.ToInt32(txteosinophils.Text) + Convert.ToInt32(txtneutro.Text))), 2).ToString();


                txtbasiphil.Text = "0";      
         
                txtmonocytes.Text = "0";

                txtredbloodcells.Text = Math.Round((Convert.ToDecimal(txtheamogram.Text)/3),2).ToString();

                txtpcv.Text = Math.Round((Convert.ToDecimal(txtheamogram.Text) * 3),2).ToString();

                txtmcv.Text = Math.Round(((decimal.Parse(txtpcv.Text) / decimal.Parse(txtredbloodcells.Text)) * 10),2).ToString();

                txtmch.Text = Math.Round(((Convert.ToDecimal(txtheamogram.Text) / Convert.ToDecimal(txtredbloodcells.Text)) * 10),2).ToString();

                rand = new Random();
                //txtmchc.Text = rand.Next(Utilities.Gmchcstart, Utilities.Gmchcend).ToString();
                txtmchc.Text = Math.Round(((Convert.ToDecimal(txtheamogram.Text) / Convert.ToDecimal(txtpcv.Text)) * 100), 2).ToString();
                rand = new Random();
                txtesr1hour.Text = rand.Next(Utilities.Gesrstart, Utilities.Gesrend).ToString();

                rand = new Random();
                txtplatecount.Text = Math.Round((rand.NextDouble() * (Utilities.GPlateletCountEnd - Utilities.GPlateletCountStart) + Utilities.GPlateletCountStart), 1).ToString();                     
                
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Heamogram normal value unchecked*/
        private void chknormalval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtheamogram.Text = "";
                txtTotwbc.Text = "";
                txtvdrl.Text = "Negative";
                txtsalo.Text = "1:20 / dul";
                txtsalh.Text = "1:20 / dul";
                txtsalah.Text = "1:20 / dul";
                txtsalbh.Text = "1:20 / dul";
                txtneutro.Text = "";
                txtlympocytes.Text = "";
                txteosinophils.Text = "";
                txtbasiphil.Text = "";
                txtmonocytes.Text = "";
                txtredbloodcells.Text = "";
                txtpcv.Text = "";
                txtmcv.Text = "";
                txtmch.Text = "";
                txtmchc.Text = "";
                txtesr1hour.Text = "";
                txtplatecount.Text = "";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Heamogram Empty Value Checked*/
        private void emptyval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                chknormalval.IsChecked = false;
                txtheamogram.Text = "0";
                txtTotwbc.Text = "0";
                txtvdrl.Text = "Negative";
                txtsalo.Text = "1:20 / dul";
                txtsalh.Text = "1:20 / dul";
                txtsalah.Text = "1:20 / dul";
                txtsalbh.Text = "1:20 / dul";
                txtneutro.Text = "0";
                txtlympocytes.Text = "0";
                txteosinophils.Text = "0";
                txtbasiphil.Text = "0";
                txtmonocytes.Text = "0";
                txtredbloodcells.Text = "0";
                txtpcv.Text = "0";
                txtmcv.Text = "0";
                txtmch.Text = "0";
                txtmchc.Text = "0";
                txtesr1hour.Text = "0";
                txtplatecount.Text = "0";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Heamogram empty value unchecked*/
        private void emptyval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtheamogram.Text = "";
                txtTotwbc.Text = "";
                txtvdrl.Text = "Negative";
                txtsalo.Text = "1:20 / dul";
                txtsalh.Text = "1:20 / dul";
                txtsalah.Text = "1:20 / dul";
                txtsalbh.Text = "1:20 / dul";
                txtneutro.Text = "";
                txtlympocytes.Text = "";
                txteosinophils.Text = "";
                txtbasiphil.Text = "";
                txtmonocytes.Text = "";
                txtredbloodcells.Text = "";
                txtpcv.Text = "";
                txtmcv.Text = "";
                txtmch.Text = "";
                txtmchc.Text = "";
                txtesr1hour.Text = "";
                txtplatecount.Text = "";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid empty value checked*/
        private void chklipidempty_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                txttotcholestrol.Text = "0";
                txttriglyceriders.Text = "0";
                txthdlcholestrol.Text = "0";
                txtldlcholestrol.Text = "0";
                txtvldl.Text = "0";
                txtldh.Text = "0";
                txtcholestrolratio.Text = "0";
                txtGammaGT.Text = "0";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid empty value unchecked*/
        private void chklipidempty_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txttotcholestrol.Text = "";
                txttriglyceriders.Text = "";
                txthdlcholestrol.Text = "";
                txtldlcholestrol.Text = "";
                txtvldl.Text = "";
                txtldh.Text = "";
                txtcholestrolratio.Text = "";
                if (chknorval.IsChecked == true)
                {
                    chknorval_Checked(sender, e);
                    if (chklftempty.IsChecked == true)
                    {
                        chklftempty_Checked(sender, e);
                    }
                }
                txtGammaGT.Text = "";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*LFT empty value checked*/
        private void chklftempty_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtsbilirubin.Text = "0";
                txtsgpt.Text = "0";
                txtsgot.Text = "0";
                txtsap.Text = "0";
                txttotprotein.Text = "0";
                txtalbumin.Text = "0";
                txtglobulin.Text = "0";
                txtagratio.Text = "0";
            }
            catch (Exception ex)
            {
            }
        }

        /*LFT empty value unchecked*/
        private void chklftempty_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtsbilirubin.Text = "";
                txtsgpt.Text = "";
                txtsgot.Text = "";
                txtsap.Text = "";
                txttotprotein.Text = "";
                txtalbumin.Text = "";
                txtglobulin.Text = "";
                txtagratio.Text = "";
                if (chknorval.IsChecked == true)
                {
                    chknorval_Checked(sender, e);
                    if (chklipidempty.IsChecked == true)
                    {
                        chklipidempty_Checked(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid normal value checked*/
        private void chknorval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Random rand = new Random();                

                txtbloodsugarrandom.Text = rand.Next(Utilities.Gbloodsugarrandomstart,Utilities.Gbloodsugarrandomend).ToString();

                txtbloodsugarfasting.Text = "-";

                rand = new Random();
                txtserumcreatinine.Text = Math.Round((Utilities.Gserumstart + rand.NextDouble()*(Utilities.Gserumend-Utilities.Gserumstart)),1).ToString();

                rand = new Random();
                txturea.Text = rand.Next(Utilities.GUREAstart, Utilities.GUREAend + 1).ToString();

                rand = new Random();
                double bunVal = Utilities.GBUNStart + rand.NextDouble() * (Utilities.GBUNEnd - Utilities.GBUNStart);
                txtbun.Text = Math.Round(bunVal, 2).ToString("0.00");

                rand = new Random();
                txttotcholestrol.Text = rand.Next(Utilities.Gtotalcholestrolstart, Utilities.Gtotalcholestrolend).ToString();

                rand = new Random();
                txttriglyceriders.Text = rand.Next(Utilities.Gtglstart, Utilities.Gtglend).ToString();

                rand = new Random();
                txthdlcholestrol.Text = rand.Next(Utilities.Ghdlstart, Utilities.Ghdlend).ToString();

                rand = new Random();
                txtsbilirubin.Text = Math.Round(Utilities.Gsbilirubinstart +rand.NextDouble() * (Utilities.Gsbilirubinend - Utilities.Gsbilirubinstart),1).ToString();


                rand = new Random();
                txtsgpt.Text = rand.Next(Utilities.Gsgptstart, Utilities.Gsgptend).ToString();

                txtsgot.Text = (Convert.ToInt32(txtsgpt.Text) + 4).ToString();

                rand = new Random();
                txtsap.Text = rand.Next(Utilities.Gsapstart, Utilities.Gsapend).ToString();

                rand = new Random();
                txttotprotein.Text = Math.Round(Utilities.Gtotalproteinstart + rand.NextDouble() * (Utilities.Gtotalproteinend-Utilities.Gtotalproteinstart),1).ToString();

                rand = new Random();
                txtalbumin.Text = Math.Round(Utilities.Galbuminstart + rand.NextDouble() * (Utilities.Galbuminend - Utilities.Galbuminstart), 1).ToString();

                decimal alb = decimal.Parse(txtalbumin.Text);
                decimal glb=Math.Round(decimal.Parse(txttotprotein.Text) - decimal.Parse(txtalbumin.Text), 1);

                if(alb<=glb)
                {
                    txtglobulin.Text = alb.ToString();
                    txtalbumin.Text = glb.ToString();
                }
                else
                {
                    txtglobulin.Text = glb.ToString();
                }
                //rand = new Random();
                //txtglobulin.Text = Math.Round(Utilities.Gglobuminstart + rand.NextDouble() * (Utilities.Gglobuminend - Utilities.Gglobuminstart), 1).ToString();

                //rand = new Random();
                txtagratio.Text = Math.Round(decimal.Parse(txtalbumin.Text) / decimal.Parse(txtglobulin.Text), 1).ToString();

                txtvldl.Text = Math.Round((Convert.ToDecimal(txttriglyceriders.Text) / 5),2).ToString();

                rand = new Random();

                txtldh.Text = rand.Next(Utilities.Gldhstart, Utilities.Gldhend).ToString();            


                txtldlcholestrol.Text = Math.Round((Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))),2).ToString();

                txtcholestrolratio.Text = Math.Round((Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text)),2).ToString();

                rand = new Random();
                txturicacid.Text = Math.Round(Utilities.Guricacidstart + rand.NextDouble() * (Utilities.Guricacidend - Utilities.Guricacidstart), 1).ToString();               
                
                rand = new Random();
                txtGammaGT.Text = rand.Next(Utilities.Ggammagtstart, Utilities.Ggamagtend).ToString();                

                rand = new Random();
                txttsh.Text = Math.Round(Utilities.Gthyroidprofilestart + rand.NextDouble() * (Utilities.Gthyroidprofileend - Utilities.Gthyroidprofilestart), 1).ToString();

                rand = new Random();
                txtt3.Text = Math.Round(Utilities.T3Start + rand.NextDouble() * (Utilities.T3End - Utilities.T3Start), 1).ToString();

                rand = new Random();
                txtt4.Text = Math.Round(Utilities.T4Start + rand.NextDouble() * (Utilities.T4End - Utilities.T4Start), 1).ToString();

                rand = new Random();
                txtpsa.Text = Math.Round(Utilities.GPSAStart + rand.NextDouble() * (Utilities.GPSAEnd - Utilities.GPSAStart), 1).ToString();
                rand = new Random();
                txtpBloodLead.Text = Math.Round((1.0 + (rand.NextDouble() * 9.0)), 2).ToString("0.00");    

                // Serum Sodium (136 - 146 mmol/L) -> Safe inner range (138 - 144)
                rand = new Random();
                int naStart = (int)Math.Round(Utilities.SerumSodiumStart + 2);
                int naEnd = (int)Math.Round(Utilities.SerumSodiumEnd - 2);
                txtserumsodium.Text = rand.Next(naStart, naEnd + 1).ToString();

                // Serum Potassium (3.5 - 5.1 mmol/L) -> Safe inner range (3.7 - 4.9)
                rand = new Random();
                double kStart = Utilities.SerumPotassiumStart + 0.2;
                double kEnd = Utilities.SerumPotassiumEnd - 0.2;
                txtserumpotassium.Text = Math.Round(kStart + rand.NextDouble() * (kEnd - kStart), 1).ToString("0.0");

                // Serum Chloride (98 - 107 mmol/L) -> Safe inner range (100 - 105)
                rand = new Random();
                int clStart = (int)Math.Round(Utilities.SerumChlorideStart + 2);
                int clEnd = (int)Math.Round(Utilities.SerumChlorideEnd - 2);
                txtserumchloride.Text = rand.Next(clStart, clEnd + 1).ToString();

                // Serum Calcium (8.8 - 10.6 mg/dl) -> Safe inner range (9.0 - 10.4)
                rand = new Random();
                double caStart = Utilities.SerumCalciumStart + 0.2;
                double caEnd = Utilities.SerumCalciumEnd - 0.2;
                txtserumcalcium.Text = Math.Round(caStart + rand.NextDouble() * (caEnd - caStart), 1).ToString("0.0");
                
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid normal value unchecked*/
        private void chknorval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtbloodsugarrandom.Text = "";
                txtserumcreatinine.Text = "";
                txturea.Text = "";
                txtbun.Text = "";
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
                txtldh.Text = "";
                txttriglyceriders.Text = "";
                txtldlcholestrol.Text = "";
                txtcholestrolratio.Text = "";
                txtsbilirubin.Text = "";
                txtsgpt.Text = "";
                txttotprotein.Text = "";
                txtglobulin.Text = "";
                txtsgot.Text = "";
                txtsap.Text = "";
                txtalbumin.Text = "";
                txtagratio.Text = "";

                txtGammaGT.Text = "";
                txturicacid.Text = "";
                txttsh.Text = "";
                txtt3.Text = "";
                txtt4.Text = "";
                txtpBloodLead.Text = "";  // NEW
                txtserumsodium.Text = "";
                txtserumpotassium.Text = "";
                txtserumchloride.Text = "";
                txtserumcalcium.Text = "";
                txtpsa.Text = "";

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid Overall Empty value checked*/
        private void chkemptval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                chklipidempty.IsChecked=false;
                chklftempty.IsChecked=false;
                chknorval.IsChecked = false;
                txtbloodsugarrandom.Text = "0";
                txtbloodsugarfasting.Text = "0";
                txtserumcreatinine.Text = "0";
                txturea.Text = "0";
                txttotcholestrol.Text = "0";
                txttriglyceriders.Text = "0";
                txthdlcholestrol.Text = "0";
                txtldlcholestrol.Text = "0";
                txtvldl.Text = "0";
                txtldh.Text = "0";
                txtcholestrolratio.Text = "0";
                txtsbilirubin.Text = "0";
                txtsgot.Text = "0";
                txtsgpt.Text = "0";
                txtsap.Text = "0";
                txttotprotein.Text = "0";
                txtalbumin.Text = "0";
                txtglobulin.Text = "0";
                txtagratio.Text = "0";

                txtGammaGT.Text = "0";
                txturicacid.Text = "0";
                txttsh.Text = "0";
                txtt3.Text = "0";
                txtt4.Text = "0";
                txtpBloodLead.Text = "NIL";
                txtpsa.Text = "0";
                txtserumsodium.Text = "0";
                txtserumpotassium.Text = "0";
                txtserumchloride.Text = "0";
                txtserumcalcium.Text = "0";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Lipid Overall empty value unchecked*/
        private void chkemptval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtbloodsugarrandom.Text = "";
                txtserumcreatinine.Text = "";
                txturea.Text = "";
                txtbun.Text = "";
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
                txtldh.Text = "";
                txttriglyceriders.Text = "";
                txtldlcholestrol.Text = "";
                txtcholestrolratio.Text = "";
                txtsbilirubin.Text = "";
                txtsgpt.Text = "";
                txttotprotein.Text = "";
                txtglobulin.Text = "";
                txtsgot.Text = "";
                txtsap.Text = "";
                txtalbumin.Text = "";
                txtagratio.Text = "";

                txtGammaGT.Text = "";
                txturicacid.Text = "";
                txttsh.Text = "";
                txtt3.Text = "";
                txtt4.Text = "";
                txtpBloodLead.Text = "";  // NEW
                txtserumsodium.Text = "";
                txtserumpotassium.Text = "";
                txtserumchloride.Text = "";
                txtserumcalcium.Text = "";
                txtpsa.Text = "";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Urine Normal Value Checked*/
        private void chknormval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                    chkemptyval.IsChecked = false;
                    //txtpuscell.Text = "2-3";                  
                    //txtepitheialcells.Text = "1-2";

                    txtrbcscast.Text = "NIL";
                    txtcrystals.Text = "NIL";
                    txtothers.Text = "NIL";

                    txtrbcs.Text = "NIL";
                    txtmucus.Text = "NIL";
                    txttrophozoites.Text = "NIL";
                    txtova.Text = "NIL";
                    txtcyst.Text = "NIL";
                    txtmicroorg.Text = "NIL";
                    txtother.Text = "NIL";
                    txtstool.Text = "No significant growth";
                    txtsugar.Text = "NIL";

                    Random rand = new Random();
                    txtpuscell.Text = rand.Next(2, 4).ToString();
                    txtpuscell.Text = "0" + txtpuscell.Text + "-0" + rand.Next(Convert.ToInt32(txtpuscell.Text) + 1, 5).ToString() + "/hpf";
                    txtepitheialcells.Text = rand.Next(2, 4).ToString();
                    txtepitheialcells.Text = "0" + txtepitheialcells.Text + "-0" + rand.Next(Convert.ToInt32(txtepitheialcells.Text) + 1, 5).ToString() + "/hpf";
                    txtpus.Text = rand.Next(2, 4).ToString();
                    txtpus.Text = "0" + txtpus.Text + "-0" + rand.Next(Convert.ToInt32(txtpus.Text) + 1, 5).ToString() + "/hpf";
                    rand = new Random();
                    txtUrineLead.Text = Math.Round((1.0 + (rand.NextDouble() * 139.0)), 1).ToString("0.0");
                    



            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Urine normal value unchecked*/
        private void chknormval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                txtpuscell.Text = "2-3";
                txtepitheialcells.Text = "1-2";

                txtrbcscast.Text = "NIL";
                txtcrystals.Text = "NIL";
                txtothers.Text = "NIL";

                txtpus.Text = "3-4";
                txtrbcs.Text = "";
                txtmucus.Text = "";
                txttrophozoites.Text = "";
                txtova.Text = "";
                txtcyst.Text = "";
                txtmicroorg.Text = "";
                txtother.Text = "";
                txtstool.Text = "";
                txtUrineLead.Text = "";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Urine empty value Checked*/
        private void chkemptyval_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                    chknormval.IsChecked = false;
                    cmbcolor.Text = "-";
                    cmbapperance.Text = "-";
                    txtreaction.Text = "-";
                    txtalbumin.Text = "-";
                    txtsugar.Text = "-";
                    txtpuscell.Text = "-";
                    txtepitheialcells.Text = "-";

                    txtrbcscast.Text = "-";
                    txtcrystals.Text = "-";
                    txtothers.Text = "-";
                    

                    txtpus.Text = "-";
                    txtrbcs.Text = "-";
                    txtmucus.Text = "-";
                    txttrophozoites.Text = "-";
                    txtova.Text = "-";
                    txtcyst.Text = "-";
                    txtmicroorg.Text = "-";
                    txtother.Text = "-";
                    txtstool.Text = "-";
                    txtUrineLead.Text = "NIL";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Urine empty value unchecked*/
        private void chkemptyval_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                cmbcolor.Text = "PALE YELLOW";
                cmbapperance.Text = "CLEAR";
                txtreaction.Text = "ACIDIC";
                cmbalbumin.Text = "NIL";
                txtsugar.Text = "";
                txtpuscell.Text = "2-3";
                txtepitheialcells.Text = "1-2";
                txtrbcscast.Text = "NIL";
                txtcrystals.Text = "NIL";
                txtothers.Text = "NIL";
                txtpus.Text = "3-4";
                txtrbcs.Text = "";
                txtmucus.Text = "";
                txttrophozoites.Text = "";
                txtova.Text = "";
                txtcyst.Text = "";
                txtmicroorg.Text = "";
                txtother.Text = "";
                txtstool.Text = "";                
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Cholestrol calculation*/
        private void txthdlcholestrol_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {  
                    txtvldl.Text = (Convert.ToDecimal(txttriglyceriders.Text)/5).ToString();

                    txtldlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))).ToString();

                    txtcholestrolratio.Text = (Math.Round(Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text),2)).ToString();

                   
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*decimal validation*/
        private void CheckIsNumeric(object sender, TextCompositionEventArgs e)
        {
            int result;
            if (!(int.TryParse(e.Text, out result) || e.Text == "."))
            {
                e.Handled = true;
            }
        }

        /*Export details to excel*/
        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
            //{
            //    string FileName = "Details" + DateTime.Now.ToBinary().ToString();
               
            //    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

            //    // creating new WorkBook within Excel application
            //    Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

            //    // creating new Excelsheet in workbook
            //    Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

            //    // see the excel sheet behind the program
            //    app.Visible = true;

            //    // get the reference of first sheet. By default its name is Sheet1.
            //    // store its reference to worksheet
            //    worksheet = workbook.Sheets["Sheet1"];
            //    worksheet = workbook.ActiveSheet;


            //    // changing the name of active sheet
            //    worksheet.Name = "sheet1";

            //    DataTable dt1 = new DataTable();
            //    objMedMasBO = new MedicalMasterBO();
            //    dt1 = objMedMasBO.GetExportDetails("ExportExcel");

            //    // storing header part in Excel
            //    for (int i = 1; i < dt1.Columns.Count + 1; i++)
            //    {
            //        worksheet.Cells[1, i] = dt1.Columns[i - 1].ColumnName;
            //    }

            //    // storing Each row and column value to excel sheet
            //    for (int i = 0; i < dt1.Rows.Count; i++)
            //    {
            //        for (int j = 0; j < dt1.Columns.Count; j++)
            //        {
            //            worksheet.Cells[i + 2, j + 1] = dt1.Rows[i][j].ToString();
            //        }
            //    }

            //    // save the application
            //    workbook.SaveAs("c:\\" + FileName + ".xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            //    // Exit from the application
            //    app.Quit();
            //    Utilities.Message("File export to this location 'c:\\" + FileName + ".xls'");
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }        
        }
        
        /*Import details through excel*/
        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
           //try
           // {
           //     Microsoft.Win32.OpenFileDialog FileLocn = new Microsoft.Win32.OpenFileDialog();
           //     FileLocn.Title = "Choose Location";
           //     FileLocn.InitialDirectory = "C:\\";
           //     FileLocn.Filter = "File (*.csv;*.xls;*.xlsx)|*.csv;*.xls;*.xlsx|All files (*.*)|*.*";
           //     Nullable<bool> result = FileLocn.ShowDialog();
           //     if (result == true)
           //     {
           //         string strpath = FileLocn.FileName;
           //         DataTable dt = new DataTable();
           //         dt = ExcelToDataTable("",strpath);
           //         if (dt.Rows.Count > 0)
           //         {
           //             for (int i = 0; i < dt.Rows.Count; i++)
           //             {
           //                 DataRow dr = default(DataRow);
           //                 dr = dt.Rows[i];
           //               //  ObjMacManage.UpdateMachineManagement(int.Parse(dr["EmbQty"].ToString()), dr["Machine"].ToString(), "Insert");
           //             }
           //         }

           //     }
           // }
           // catch (Exception ex)
           // {
           //     Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
           // }
        }

        private DataTable ExcelToDataTable(string qry,string strfilelocation)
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

        /*Bind Combo box*/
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

        /*Calendar DisplayMode*/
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

        /*Calendar DisplayDateChanged*/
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

        /*Calendar PreviewMouseup*/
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

        /*Companycode bind*/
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

        /*CompanyName Bind*/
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

        /*Company Code Bind lost focus*/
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

        /*Company Name Bind lost focus*/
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

        private int Scorecardcalc()
        {
            int scval = 0;
            try
            {
                if((cmbbprest.Text.Substring(7).Trim())=="NORMAL")
                {
                    SCBP = 0;
                }
                else if((cmbbprest.Text.Substring(7).Trim())=="MODERATE")
                {
                    if (cmbbprest.Text == "120/90 MODERATE" || cmbbprest.Text == "130/90 MODERATE")
                    {
                        SCBP = 4;
                    }
                    else
                    {
                        SCBP = 6;
                    }
                }
                else if ((cmbbprest.Text.Substring(7).Trim()) == "SEVERE")
                {
                    SCBP = 8;
                }

                if (int.Parse(txtbloodsugarrandom.Text) < 120)
                {
                    SCBGL = 0;
                }
                else if (int.Parse(txtbloodsugarrandom.Text) >= 140 && int.Parse(txtbloodsugarrandom.Text) <= 200)
                {
                    SCBGL = 4;
                }
                else if (int.Parse(txtbloodsugarrandom.Text) >= 200)
                {
                    SCBGL = 8;
                }


                if (int.Parse(txttotcholestrol.Text) < 200)
                {
                    SCLP = 0;
                }
                else if (int.Parse(txttotcholestrol.Text) >= 200 && int.Parse(txttotcholestrol.Text) <= 239)
                {
                    SCLP = 6;
                }
                else if (int.Parse(txttotcholestrol.Text) >= 240)
                {
                    SCLP = 12;
                }


                if (double.Parse(txtserumcreatinine.Text) >= 0.6 && double.Parse(txtserumcreatinine.Text) <= 1.2)
                {
                    SCRFT = 0;
                }
                else if (double.Parse(txtserumcreatinine.Text) >= 1.2)
                {
                    SCRFT = 6;
                }


                if (int.Parse(txtage.Text) < 30)
                {
                    SCAGE = 0;
                }
                else if (int.Parse(txtage.Text) >= 31 && int.Parse(txtage.Text) <= 40)
                {
                    SCAGE = 1;
                }
                else if (int.Parse(txtage.Text) >= 41 && int.Parse(txtage.Text) <= 50)
                {
                    SCAGE = 2;
                }
                else if (int.Parse(txtage.Text) >= 50)
                {
                    SCAGE = 4;
                }


                if (cmbcigarettes.Text=="YES")
                {
                    SCSMOK = 0;
                }
                else if (cmbcigarettes.Text == "NO")
                {
                    SCSMOK = 6;
                }

                if (cmbalcohol.Text == "YES")
                {
                    SCALC = 0;
                }
                else if (cmbalcohol.Text == "NO")
                {
                    SCALC = 4;
                }

                if (double.Parse(txtsbilirubin.Text) >= 0.1 && double.Parse(txtsbilirubin.Text) <= 1.2)
                {
                    SCBLI = 0;
                }
                else if (double.Parse(txtsbilirubin.Text) >= 1.2)
                {
                    SCBLI = 2;
                }

                if (txtsex.Text == "Male")
                {

                    if (double.Parse(txtheamogram.Text) >= 13)
                    {
                        SCHAG = 0;
                    }
                    else if (double.Parse(txtheamogram.Text) < 8)
                    {
                        SCHAG = 4;
                    }
                }
                else if (txtsex.Text == "FeMale")
                {
                    if (double.Parse(txtheamogram.Text) >= 12)
                    {
                        SCHAG = 0;
                    }
                    else if (double.Parse(txtheamogram.Text) < 8)
                    {
                        SCHAG = 4;
                    }
                }

                SCPFT = int.Parse(txtPFT.Text);
                SCECG = int.Parse(txtecgsc.Text);
                SCSYD = int.Parse(txtchroic.Text);
                SCEX = int.Parse(txtexc.Text);
                SCAUDI = int.Parse(txtaudiome.Text);
                SCFH = int.Parse(txtfamhis.Text);
                scval = SCBP + SCBGL + SCLP + int.Parse(txtscore.Text) + SCRFT + SCAGE + SCSMOK + SCALC + SCFH + SCPFT + SCEX + SCHAG + SCSYD + SCBLI + SCAUDI + SCECG;
                scval = 100 - scval;
                return scval;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return 0;
            }
        }

        private void txttotcholestrol_KeyDown(object sender, KeyEventArgs e)
        {
            
            
        }

        private void txttriglyceriders_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    if (txttriglyceriders.Text != "" && txttotcholestrol.Text != "")
                    {
                        txthdlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) / 5).ToString();

                        txtvldl.Text = (Convert.ToDecimal(txttriglyceriders.Text) / 5).ToString();

                        txtldlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))).ToString();

                        txtcholestrolratio.Text = (Math.Round(Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text), 2)).ToString();
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void txttriglyceriders_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txttriglyceriders.Text != "" && txttotcholestrol.Text != "")
                {

                    txthdlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) / 5).ToString();

                    txtvldl.Text = (Convert.ToDecimal(txttriglyceriders.Text) / 5).ToString();

                    txtldlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))).ToString();

                    txtcholestrolratio.Text = (Math.Round(Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text), 2)).ToString();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void cmbCompanycode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void txthdlcholestrol_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txt_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            TextBox textBox = e.OriginalSource as TextBox;
            if (textBox != null)
            {
                textBox.SelectAll();
            }
        }


        /*Clear Button Coding*/
        private void btnClear_Click(object sender, RoutedEventArgs e)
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

        private string GetLoadedVal(string colName)
        {
            if (loadedPersonalRow != null && loadedPersonalRow.Table.Columns.Contains(colName) && loadedPersonalRow[colName] != DBNull.Value)
            {
                return loadedPersonalRow[colName].ToString();
            }
            return "";
        }

        /*Save Coding*/
        private void btnsave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime dtyear = new DateTime(Convert.ToInt32(_Calendar.DisplayDate.Year), Convert.ToInt32(_Calendar.DisplayDate.Month), 01);
                bool refertoeye = false;
                bool decstress = false;
                bool avoidspicyoily = false;
                bool drinkplenty = false;
                bool stopsmoking = false;
                bool maintainhealthy = false;
                bool eatnutritious = false;
                bool DIETARYADVICE = false;
                bool Advicesplop = false;

                bool Heamogramnormal = false;
                bool Heamogramempty = false;
                bool LipidEmpty = false;
                bool LipidNormal = false;
                bool LFTEmpty = false;
                bool LipidOverallEmpty = false;
                bool UrineNormal = false;
                bool UrineEmpty = false;
                bool Familhistory = false;

                
                if (chkrefertoeye.IsChecked == true) { refertoeye = true; } else { refertoeye = false; }
                if (chkdecstress.IsChecked == true) { decstress = true; } else { decstress = false; }
                if (chkavoidspicyoily.IsChecked == true) { avoidspicyoily = true; } else { avoidspicyoily = false; }
                if (chkdrinkplenty.IsChecked == true) { drinkplenty = true; } else { drinkplenty = false; }
                if (chkstopsmoking.IsChecked == true) { stopsmoking = true; } else { stopsmoking = false; }
                if (chkmaintainhealthy.IsChecked == true) { maintainhealthy = true; } else { maintainhealthy = false; }
                if (chkeatnutritious.IsChecked == true) { eatnutritious = true; } else { eatnutritious = false; }
                if (chkdiet.IsChecked == true) { DIETARYADVICE = true; } else { DIETARYADVICE = false; }
                if (ckbopinion.IsChecked == true) { Advicesplop = true; } else { Advicesplop = false; }

                if (chknormalval.IsChecked == true) { Heamogramnormal = true; } else { Heamogramnormal = false; }
                if (emptyval.IsChecked == true) { Heamogramempty = true; } else { Heamogramempty = false; }
                if (chklipidempty.IsChecked == true) { LipidEmpty = true; } else { LipidEmpty = false; }
                if (chklftempty.IsChecked == true) { LFTEmpty = true; } else { LFTEmpty = false; }
                if (chknorval.IsChecked == true) { LipidNormal = true; } else { LipidNormal = false; }
                if (chkemptval.IsChecked == true) { LipidOverallEmpty = true; } else { LipidOverallEmpty = false; }
                if (chknormval.IsChecked == true) { UrineNormal = true; } else { UrineNormal = false; }
                if (chkemptyval.IsChecked == true) { UrineEmpty = true; } else { UrineEmpty = false; }
                if (chkfamilyhistory.IsChecked == true) { Familhistory = true; } else { Familhistory = false; }

                int scorecardval = Scorecardcalc();

                bool result = false;

                string HTUnit = "";
                if (RdbCms.IsChecked == true)
                {
                    HTUnit = "Cms";
                }
                else
                {
                    HTUnit = "Feet";
                }
                if (txtnoofchildrens.Text.Length > 1)
                {
                    Utilities.Message("Please Check No.of Childrens");
                    txtnoofchildrens.Focus();
                    return;
                }
                if (txtrefno.Text.Trim() == "" && txtempno.Text.Trim()=="" )
                {
                    TabMedicalmaster.SelectedIndex = 0;
                    Utilities.Message("Either Refno or EmpID should be filled");
                    txtrefno.Focus();
                    return;
                }

                objMedMasBO.updateempdet(txtrefno.Text, txtdept.Text, txtempame.Text, txtsex.Text, txtagentplant.Text, txtempno.Text, txtgrade.Text, txtage.Text, txtagentplant.Text, txtexperience.Text, cmbbloodgroup.Text, cmbCompanycode.Text);

                if (lblid.Content.ToString() == "0")
                {
                    result = objMedMasBO.MedPersonalDetailsInsertionBO(txtrefno.Text, txtempno.Text, cmbmaritalstatus.Text, cmbcigarettes.Text, cmbbprest.Text, txtweight.Text, cmbtypoid.Text
                        , txtpresenting.Text, txtallergic.Text, txtdefects.Text, txtnoofchildrens.Text, cmbtobacco.Text, txtpulserate.Text, cmbbloodgroup.Text, cmbttinjection.Text,
                        txtpresentmed.Text, txtoralcavity.Text, txtlymph.Text, cmbdiet.Text, cmbalcohol.Text, txtheight.Text, txtbmi.Text, cmbdeworming.Text, txtobstric.Text, txttuningfork.Text,
                        txtpallor.Text, cmbfatasthma.Text, cmbfathypertension.Text, cmbfatDiabetes.Text, cmbfatheartdisease.Text, cmbfatepilepsy.Text, cmbfatcancer.Text, cmbfatstroke.Text,
                       cmbMotasthma.Text, cmbMothypertension.Text, cmbMotDiabetes.Text, cmbmotheartdisease.Text, cmbMotepilepsy.Text, cmbMotcancer.Text, cmbMotstroke.Text, cmbBroasthma.Text,
                       cmbBrohypertension.Text, cmbbroDiabetes.Text, cmbBroheartdisease.Text, cmbbroepilepsy.Text, cmbbrocancer.Text, cmbBrostroke.Text, cmbsisasthma.Text, cmbSishypertension.Text,
                       cmbsisDiabetes.Text, cmbsisheartdisease.Text, cmbsisepilepsy.Text, cmbsiscancer.Text, cmbsisstroke.Text, txtheamogram.Text, txtTotwbc.Text, txtvdrl.Text, txtsalo.Text,
                       txtsalh.Text, txtsalah.Text, txtsalbh.Text, txtneutro.Text, txtlympocytes.Text, txteosinophils.Text, txtbasiphil.Text, txtmonocytes.Text, txtredbloodcells.Text, txtpcv.Text,
                       txtmcv.Text, txtmch.Text, txtmchc.Text, txtesr1hour.Text, txtbloodsugarrandom.Text, txtbloodsugarfasting.Text, txtserumcreatinine.Text, txturea.Text, txttotcholestrol.Text,
                       txthdlcholestrol.Text, txtvldl.Text, txtldh.Text, txttriglyceriders.Text, txtldlcholestrol.Text, txtcholestrolratio.Text, txtsbilirubin.Text, txtsgpt.Text, txttotprotein.Text,
                       txtglobulin.Text, txtsgot.Text, txtsap.Text, txtalbumin.Text, txtagratio.Text, cmbcolor.Text, cmbapperance.Text, txtreaction.Text, cmbalbumin.Text, txtsugar.Text,
                       txtpuscell.Text, txtepitheialcells.Text, txtrbcscast.Text, txtcrystals.Text, txtothers.Text, txtpus.Text, txtrbcs.Text, txtmucus.Text, txttrophozoites.Text, txtova.Text,
                       txtcyst.Text, txtmicroorg.Text, txtother.Text, txtstool.Text, txtrespiratorysys.Text, txtcardiosys.Text, txtcentralsys.Text, txtabdomen.Text, txtskin.Text, txtecg.Text,
                       txtpft.Text, txtaudio.Text, txtxray.Text, refertoeye, decstress, avoidspicyoily, drinkplenty, stopsmoking, maintainhealthy,
                       eatnutritious, Advicesplop, DIETARYADVICE, txtdvright.Text, txtnvright.Text, txtcolorvisionright.Text, txtcorrectionright.Text, txtdvleft.Text, txtnvleft.Text, txtcolorvisionleft.Text,
                       txtcorrectionleft.Text, cmbimpression.Text, cmbcolorvision.Text, txttype1.Text, txttype2.Text, txtactivity1.Text, txtactivity2.Text, txttotcal1.Text, txttotcal2.Text, Heamogramnormal, Heamogramempty,
                       LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty, UrineNormal, UrineEmpty, Familhistory, scorecardval.ToString(), txtPFT.Text, txtchroic.Text, txtexc.Text, txtecgsc.Text, txtfamhis.Text, txtaudiome.Text, cmbcompname.Text, cmbCompanycode.Text, dtyear, HTUnit, dpdiadate.SelectedDate.Value, txtplatecount.Text, txturicacid.Text, txtGammaGT.Text, txttsh.Text, txtpsa.Text, txtVertigo.Text, txtPotentialHydrogen.Text,txtHemoglobin_A1c_HbA1c.Text,cboHBsAg.Text,cboHIV.Text,txtt3.Text,txtt4.Text,
                       txtUrineLead.Text, txtpBloodLead.Text,
                       cmbHepatitisA.Text, cmbHepatitisB.Text,
                       GetLoadedVal("BacFaeces_Consistency"), GetLoadedVal("BacFaeces_Mucus"), GetLoadedVal("BacFaeces_Leucocytes"), GetLoadedVal("BacFaeces_Erythrocytes"),
                       GetLoadedVal("BacFaeces_Parasites"), GetLoadedVal("BacFaeces_Shigella"), GetLoadedVal("BacFaeces_Campylobacter"), GetLoadedVal("BacFaeces_Aeromonas"),
                       GetLoadedVal("BacUrine_Appearance"), GetLoadedVal("BacUrine_PusCells"), GetLoadedVal("BacUrine_Erythrocytes"), GetLoadedVal("BacUrine_Bacteria"),
                       GetLoadedVal("BacUrine_YeastCells"), GetLoadedVal("BacUrine_Culture"), GetLoadedVal("BacUrine_CultureSensitivity"),
                       cmbStoolColour.Text, cmbStoolFormConsistency.Text, cmbStoolVisibleBlood.Text, cmbStoolOccultBlood.Text, cmbStoolReaction.Text, cmbStoolReducingSubstances.Text,
                       GetLoadedVal("BacDysentery_Specimen"), GetLoadedVal("BacDysentery_Consistency"), GetLoadedVal("BacDysentery_Mucus"), GetLoadedVal("BacDysentery_Culture"), GetLoadedVal("BacDysentery_GramStain"), GetLoadedVal("BacDysentery_BiochemicalId"), GetLoadedVal("BacDysentery_AntibioticSusceptibility"), GetLoadedVal("BacDysentery_FinalReport"),
                       GetLoadedVal("BioTyphoid_Specimen"), GetLoadedVal("BioTyphoid_Culture"), GetLoadedVal("BioTyphoid_OrganismIsolated"), GetLoadedVal("BioTyphoid_Stain"), GetLoadedVal("BioTyphoid_BiochemicalId"), GetLoadedVal("BioTyphoid_Serotyping"), GetLoadedVal("BioTyphoid_AntibioticSusceptibility"), GetLoadedVal("BioTyphoid_FinalInterpretation"), txtserumsodium.Text, txtserumpotassium.Text, txtserumchloride.Text, txtserumcalcium.Text, txtbun.Text);


                    if (result == true)
                    {
                        clear();
                    }

                }
                else
                {
                    result = objMedMasBO.MedPersonalDetailsUpdationBO(int.Parse(lblid.Content.ToString()), txtrefno.Text, txtempno.Text, cmbmaritalstatus.Text, cmbcigarettes.Text, cmbbprest.Text, txtweight.Text, cmbtypoid.Text,
                         txtpresenting.Text, txtallergic.Text, txtdefects.Text, txtnoofchildrens.Text, cmbtobacco.Text, txtpulserate.Text, cmbbloodgroup.Text, cmbttinjection.Text,
                         txtpresentmed.Text, txtoralcavity.Text, txtlymph.Text, cmbdiet.Text, cmbalcohol.Text, txtheight.Text, txtbmi.Text, cmbdeworming.Text, txtobstric.Text, txttuningfork.Text,
                         txtpallor.Text, cmbfatasthma.Text, cmbfathypertension.Text, cmbfatDiabetes.Text, cmbfatheartdisease.Text, cmbfatepilepsy.Text, cmbfatcancer.Text, cmbfatstroke.Text,
                         cmbMotasthma.Text, cmbMothypertension.Text, cmbMotDiabetes.Text, cmbmotheartdisease.Text, cmbMotepilepsy.Text, cmbMotcancer.Text, cmbMotstroke.Text, cmbBroasthma.Text,
                         cmbBrohypertension.Text, cmbbroDiabetes.Text, cmbBroheartdisease.Text, cmbbroepilepsy.Text, cmbbrocancer.Text, cmbBrostroke.Text, cmbsisasthma.Text, cmbSishypertension.Text,
                         cmbsisDiabetes.Text, cmbsisheartdisease.Text, cmbsisepilepsy.Text, cmbsiscancer.Text, cmbsisstroke.Text, txtheamogram.Text, txtTotwbc.Text, txtvdrl.Text, txtsalo.Text,
                         txtsalh.Text, txtsalah.Text, txtsalbh.Text, txtneutro.Text, txtlympocytes.Text, txteosinophils.Text, txtbasiphil.Text, txtmonocytes.Text, txtredbloodcells.Text, txtpcv.Text,
                         txtmcv.Text, txtmch.Text, txtmchc.Text, txtesr1hour.Text, txtbloodsugarrandom.Text, txtbloodsugarfasting.Text, txtserumcreatinine.Text, txturea.Text, txttotcholestrol.Text,
                         txthdlcholestrol.Text, txtvldl.Text, txtldh.Text, txttriglyceriders.Text, txtldlcholestrol.Text, txtcholestrolratio.Text, txtsbilirubin.Text, txtsgpt.Text, txttotprotein.Text,
                         txtglobulin.Text, txtsgot.Text, txtsap.Text, txtalbumin.Text, txtagratio.Text, cmbcolor.Text, cmbapperance.Text, txtreaction.Text, cmbalbumin.Text, txtsugar.Text,
                         txtpuscell.Text, txtepitheialcells.Text, txtrbcscast.Text, txtcrystals.Text, txtothers.Text, txtpus.Text, txtrbcs.Text, txtmucus.Text, txttrophozoites.Text, txtova.Text,
                         txtcyst.Text, txtmicroorg.Text, txtother.Text, txtstool.Text, txtrespiratorysys.Text, txtcardiosys.Text, txtcentralsys.Text, txtabdomen.Text, txtskin.Text, txtecg.Text,
                         txtpft.Text, txtaudio.Text, txtxray.Text, refertoeye, decstress, avoidspicyoily, drinkplenty, stopsmoking, maintainhealthy,
                         eatnutritious, Advicesplop, DIETARYADVICE, txtdvright.Text, txtnvright.Text, txtcolorvisionright.Text, txtcorrectionright.Text, txtdvleft.Text, txtnvleft.Text, txtcolorvisionleft.Text,
                         txtcorrectionleft.Text, cmbimpression.Text, cmbcolorvision.Text, txttype1.Text, txttype2.Text, txtactivity1.Text, txtactivity2.Text, txttotcal1.Text, txttotcal2.Text, Heamogramnormal, Heamogramempty,
                         LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty, UrineNormal, UrineEmpty, Familhistory, scorecardval.ToString(), txtPFT.Text, txtchroic.Text, txtexc.Text, txtecgsc.Text, txtfamhis.Text, txtaudiome.Text, cmbcompname.Text, cmbCompanycode.Text, dtyear, HTUnit, dpdiadate.SelectedDate.Value, txtplatecount.Text, txturicacid.Text, txtGammaGT.Text, txttsh.Text, txtpsa.Text, txtVertigo.Text, txtPotentialHydrogen.Text, txtHemoglobin_A1c_HbA1c.Text, cboHBsAg.Text, cboHIV.Text, txtt3.Text, txtt4.Text,
                       txtUrineLead.Text, txtpBloodLead.Text,
                       cmbHepatitisA.Text, cmbHepatitisB.Text,
                       GetLoadedVal("BacFaeces_Consistency"), GetLoadedVal("BacFaeces_Mucus"), GetLoadedVal("BacFaeces_Leucocytes"), GetLoadedVal("BacFaeces_Erythrocytes"),
                       GetLoadedVal("BacFaeces_Parasites"), GetLoadedVal("BacFaeces_Shigella"), GetLoadedVal("BacFaeces_Campylobacter"), GetLoadedVal("BacFaeces_Aeromonas"),
                       GetLoadedVal("BacUrine_Appearance"), GetLoadedVal("BacUrine_PusCells"), GetLoadedVal("BacUrine_Erythrocytes"), GetLoadedVal("BacUrine_Bacteria"),
                       GetLoadedVal("BacUrine_YeastCells"), GetLoadedVal("BacUrine_Culture"), GetLoadedVal("BacUrine_CultureSensitivity"),
                       cmbStoolColour.Text, cmbStoolFormConsistency.Text, cmbStoolVisibleBlood.Text, cmbStoolOccultBlood.Text, cmbStoolReaction.Text, cmbStoolReducingSubstances.Text,
                       GetLoadedVal("BacDysentery_Specimen"), GetLoadedVal("BacDysentery_Consistency"), GetLoadedVal("BacDysentery_Mucus"), GetLoadedVal("BacDysentery_Culture"), GetLoadedVal("BacDysentery_GramStain"), GetLoadedVal("BacDysentery_BiochemicalId"), GetLoadedVal("BacDysentery_AntibioticSusceptibility"), GetLoadedVal("BacDysentery_FinalReport"),
                       GetLoadedVal("BioTyphoid_Specimen"), GetLoadedVal("BioTyphoid_Culture"), GetLoadedVal("BioTyphoid_OrganismIsolated"), GetLoadedVal("BioTyphoid_Stain"), GetLoadedVal("BioTyphoid_BiochemicalId"), GetLoadedVal("BioTyphoid_Serotyping"), GetLoadedVal("BioTyphoid_AntibioticSusceptibility"), GetLoadedVal("BioTyphoid_FinalInterpretation"), txtserumsodium.Text, txtserumpotassium.Text, txtserumchloride.Text, txtserumcalcium.Text, txtbun.Text);
                    if (result == true)
                    {
                        clear();
                    }
                }
                txtrefno.Focus();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void txtrefno_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        //private void _Calendar_LostFocus(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        Properties.Settings.Default.SelectMonth = _Calendar.DisplayDate;
        //        Properties.Settings.Default.Save();
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
        //    }
        //}
               
    }
}

