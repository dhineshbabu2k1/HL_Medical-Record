using System.Windows.Controls;
using System.Windows.Input;
using System;
using System.Windows;
using System.Data;
using MedicalRecord.Bussiness_Logic;
using System.IO;
using System.Windows.Media.Imaging;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for CorrectionManagementUserControl.xaml
    /// </summary>
    public partial class CorrectionManagementUserControl : UserControl
    {

        #region declaration
        MedicalMasterBO objMedMasBO = new MedicalMasterBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();
        QCManageBO ObjQCBo = new QCManageBO();
        CorrectionManagementBO ObjCorrMag = new CorrectionManagementBO();

        Int32 NextCount = 0;
        Int32 CheckedCount = 0;
        DataTable CheckedQcTab;
        string compcode, compname;
        #endregion

        double weight = 0, height = 0;
        int SCBP = 0, SCBGL = 0, SCLP = 0, SCRFT = 0, SCAGE = 0, SCSMOK = 0, SCALC = 0, SCFH = 0, SCPFT = 0, SCEX = 0, SCHAG = 0, SCSYD = 0, SCBLI = 0, SCAUDI = 0, SCECG = 0;

        public CorrectionManagementUserControl()
        {
            InitializeComponent();
            bindQCDetails();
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

        void Enter_Keydown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Return)
                {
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

        #endregion

        private void txtrefno_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter & (sender as TextBox).AcceptsReturn == false)
                {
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

        /*Save Coding*/
        private void btnsave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime dtyear = new DateTime(2014, 11, 01);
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

                objMedMasBO.updateempdet(txtrefno.Text, txtdept.Text, txtempame.Text, txtsex.Text, txtagentplant.Text, txtempno.Text, txtgrade.Text, txtage.Text, txtagentplant.Text, txtexperience.Text, cmbbloodgroup.Text, compcode);

                if (lblid.Content.ToString() == "0")
                {
                    result = objMedMasBO.MedPersonalDetailsInsertionBO(txtrefno.Text, txtempno.Text, cmbmaritalstatus.Text, cmbcigarettes.Text, cmbbprest.Text, txtweight.Text, cmbtypoid.Text,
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
                       LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty, UrineNormal, UrineEmpty, Familhistory, scorecardval.ToString(), txtPFT.Text, txtchroic.Text, txtexc.Text, txtecgsc.Text, txtfamhis.Text, txtaudiome.Text, compname, compcode, dtyear, HTUnit, dpdiadate.SelectedDate.Value, "", "", "", "", "", "Negative", "0", "0", "-", "-", "0", "0", "0", "0",
                       "-", "-", 
                       "-", "-", "-", "-", 
                       "-", "-", "-", "-", "-",
                       "-", "-", "-", 
                       "-", "-", "-",
                       "-", "-", "-", "-", "-", "-");
                    if (result == true)
                    {
                        if (ckbcompleted.IsChecked==true)
                        {
                            ObjQCBo.UpdateQcStatus(int.Parse(lblqcid.Content.ToString()));                            
                        }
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
                         LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty, UrineNormal, UrineEmpty, Familhistory, scorecardval.ToString(), txtPFT.Text, txtchroic.Text, txtexc.Text, txtecgsc.Text, txtfamhis.Text, txtaudiome.Text, compname, compcode, dtyear, HTUnit, dpdiadate.SelectedDate.Value, "", "", "", "", "", "Negative", "0", "0", "-", "-", "0", "0", "0", "0",
                         "-", "-", 
                         "-", "-", "-", "-", 
                         "-", "-", "-", "-", "-",
                         "-", "-", "-", 
                         "-", "-", "-",
                         "-", "-", "-", "-", "-", "-");
                    if (result == true)
                    {
                        if (ckbcompleted.IsChecked == true)
                        {
                            ObjQCBo.UpdateQcStatus(int.Parse(lblqcid.Content.ToString()));                            
                        }
                        clear();
                    }
                }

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
                txtbmi.Text = Math.Round((weight / ((height / 100) * (height / 100))), 2).ToString();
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

        /*Bmi score calaculation*/
        private void txtbmi_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (txtbmi.Text != "")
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
                if (cmbmaritalstatus.SelectedItem == "SINGLE")
                {
                    txtnoofchildrens.Text = "-";
                }
                else
                {
                    txtnoofchildrens.Text = "";
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        /*Clear*/
        private void clear()
        {
            try
            {
                
                /*Medical Survi*/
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
                cmbtypoid.Text = "VACCINATED";
                txtpresenting.Text = "";
                txtallergic.Text = "NIL";
                txtdefects.Text = "No Abnormality detected";
                txtnoofchildrens.Text = "";
                cmbtobacco.Text = "NO";
                txtpulserate.Text = "";
                cmbbloodgroup.Text = "";
                cmbttinjection.Text = "ADMINISTERED";
                txtpresentmed.Text = "NIL";
                txtoralcavity.Text = "Good Hygiene";
                txtlymph.Text = "Not Palpable";
                cmbdiet.Text = "NON VEG";
                cmbalcohol.Text = "NO";
                txtheight.Text = "";
                txtbmi.Text = "";
                txtscore.Text = "";
                cmbdeworming.Text = "ADMINISTERED";
                txtobstric.Text = "NIL";
                txttuningfork.Text = "Normal";
                txtpallor.Text = "No";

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

                /*Lipid*/
                txtbloodsugarrandom.Text = "";
                txtserumcreatinine.Text = "";
                txturea.Text = "";
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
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
                txtpus.Text = "";
                txtrbcs.Text = "";
                txtmucus.Text = "";
                txttrophozoites.Text = "";
                txtova.Text = "";
                txtcyst.Text = "";
                txtmicroorg.Text = "";
                txtother.Text = "";
                txtstool.Text = "";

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

                ChkGeneraldet.IsChecked=false;
                ChkFamily.IsChecked=false;
                ChkSystemic.IsChecked=false;
                ChkHeamogram.IsChecked=false;
                ChkLipidPro.IsChecked=false;
                ckbUrineAnalysis.IsChecked = false;
                txtcomment.Text="";
                bindQCDetails();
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
                Random rand = new Random();

                if (txtsex.Text.Length == 4)
                {
                    if (int.Parse(txtage.Text) < 28)
                    {
                        txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_malebelow28end - Utilities.Ghb_malebelow28start) + Utilities.Ghb_malebelow28start), 2).ToString();
                    }
                    if (int.Parse(txtage.Text) > 28)
                    {
                        txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_maleabove28end - Utilities.Ghb_maleabove28start) + Utilities.Ghb_maleabove28start), 2).ToString();
                    }
                }
                else
                {
                    txtheamogram.Text = Math.Round((rand.NextDouble() * (Utilities.Ghb_femaleend - Utilities.Ghb_femalestart) + Utilities.Ghb_femalestart), 2).ToString();
                }

                rand = new Random();
                txtTotwbc.Text = rand.Next(Utilities.Gwbcstart, Utilities.Gwbcend).ToString();

                rand = new Random();
                txtneutro.Text = rand.Next(Utilities.Gneutrostart, Utilities.Gneutroend).ToString();

                rand = new Random();
                txteosinophils.Text = rand.Next(Utilities.Geosinostart, Utilities.Geosinoend).ToString();

                txtlympocytes.Text = Math.Round(Convert.ToDecimal(100 - (Convert.ToInt32(txteosinophils.Text) + Convert.ToInt32(txtneutro.Text))), 2).ToString();

                txtbasiphil.Text = "0";

                txtmonocytes.Text = "0";

                txtredbloodcells.Text = Math.Round((Convert.ToDecimal(txtheamogram.Text) / 3), 2).ToString();

                txtpcv.Text = Math.Round((Convert.ToDecimal(txtheamogram.Text) * 3), 2).ToString();

                txtmcv.Text = Math.Round(((decimal.Parse(txtpcv.Text) / decimal.Parse(txtredbloodcells.Text)) * 10), 2).ToString();

                txtmch.Text = Math.Round(((Convert.ToDecimal(txtheamogram.Text) / Convert.ToDecimal(txtredbloodcells.Text)) * 10), 2).ToString();

                rand = new Random();
                txtmchc.Text = rand.Next(Utilities.Gmchcstart, Utilities.Gmchcend).ToString();

                rand = new Random();
                txtesr1hour.Text = rand.Next(Utilities.Gesrstart, Utilities.Gesrend).ToString();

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
                txtcholestrolratio.Text = "0";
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
                txtcholestrolratio.Text = "";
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
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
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

                txtbloodsugarrandom.Text = rand.Next(Utilities.Gbloodsugarrandomstart, Utilities.Gbloodsugarrandomend).ToString();

                txtbloodsugarfasting.Text = "-";

                rand = new Random();
                txtserumcreatinine.Text = Math.Round((Utilities.Gserumstart + rand.NextDouble() * (Utilities.Gserumend - Utilities.Gserumstart)), 1).ToString();

                rand = new Random();
                txturea.Text = rand.Next(Utilities.GUREAstart, Utilities.GUREAend).ToString();

                rand = new Random();
                txttotcholestrol.Text = rand.Next(Utilities.Gtotalcholestrolstart, Utilities.Gtotalcholestrolend).ToString();

                rand = new Random();
                txttriglyceriders.Text = rand.Next(Utilities.Gtglstart, Utilities.Gtglend).ToString();

                rand = new Random();
                txthdlcholestrol.Text = rand.Next(Utilities.Ghdlstart, Utilities.Ghdlend).ToString();

                rand = new Random();
                txtsbilirubin.Text = Math.Round(Utilities.Gsbilirubinstart + rand.NextDouble() * (Utilities.Gsbilirubinend - Utilities.Gsbilirubinstart), 1).ToString();

                rand = new Random();
                txtsgot.Text = rand.Next(Utilities.Gsgotstart, Utilities.Gsgotend).ToString();

                rand = new Random();
                txtsgpt.Text = rand.Next(Utilities.Gsgptstart, Utilities.Gsgptend).ToString();

                rand = new Random();
                txtsap.Text = rand.Next(Utilities.Gsapstart, Utilities.Gsapend).ToString();

                rand = new Random();
                txttotprotein.Text = Math.Round(Utilities.Gtotalproteinstart + rand.NextDouble() * (Utilities.Gtotalproteinend - Utilities.Gtotalproteinstart), 1).ToString();

                rand = new Random();
                txtalbumin.Text = Math.Round(Utilities.Galbuminstart + rand.NextDouble() * (Utilities.Galbuminend - Utilities.Galbuminstart), 1).ToString();

                rand = new Random();
                txtglobulin.Text = Math.Round(Utilities.Gglobuminstart + rand.NextDouble() * (Utilities.Gglobuminend - Utilities.Gglobuminstart), 1).ToString();

                rand = new Random();
                txtagratio.Text = Math.Round(Utilities.Gagratiostart + rand.NextDouble() * (Utilities.Gagratioend - Utilities.Gagratiostart), 1).ToString();

                txtvldl.Text = Math.Round((Convert.ToDecimal(txttriglyceriders.Text) / 5), 2).ToString();

                txtldlcholestrol.Text = Math.Round((Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))), 2).ToString();

                txtcholestrolratio.Text = Math.Round((Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text)), 2).ToString();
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
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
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
                chklipidempty.IsChecked = false;
                chklftempty.IsChecked = false;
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
                txtcholestrolratio.Text = "0";
                txtsbilirubin.Text = "0";
                txtsgot.Text = "0";
                txtsgpt.Text = "0";
                txtsap.Text = "0";
                txttotprotein.Text = "0";
                txtalbumin.Text = "0";
                txtglobulin.Text = "0";
                txtagratio.Text = "0";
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
                txtbloodsugarfasting.Text = "";
                txttotcholestrol.Text = "";
                txthdlcholestrol.Text = "";
                txtvldl.Text = "";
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
                txtpuscell.Text = "2-3";
                txtepitheialcells.Text = "1-2";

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
                txtstool.Text = "NIL";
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

                txtrbcs.Text = "-";
                txtmucus.Text = "-";
                txttrophozoites.Text = "-";
                txtova.Text = "-";
                txtcyst.Text = "-";
                txtmicroorg.Text = "-";
                txtother.Text = "-";
                txtstool.Text = "-";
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
                txtpus.Text = "";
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
                    txtvldl.Text = (Convert.ToDecimal(txttriglyceriders.Text) / 5).ToString();

                    txtldlcholestrol.Text = (Convert.ToDecimal(txttotcholestrol.Text) - (Convert.ToDecimal(txtvldl.Text) + Convert.ToDecimal(txthdlcholestrol.Text))).ToString();

                    txtcholestrolratio.Text = (Convert.ToDecimal(txttotcholestrol.Text) / Convert.ToDecimal(txthdlcholestrol.Text)).ToString();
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
            try
            {
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void bindQCDetails()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObjQCBo.GetQCDetailscorrectionBO();
                if (dt.Rows.Count > 0)
                {
                    Lstqcdetails.ItemsSource = "";
                    Lstqcdetails.ItemsSource = dt.DefaultView;
                }
                else
                {
                    Lstqcdetails.ItemsSource = "";
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void TabItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void TabItem_PreviewMouseDown_1(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (NextCount >= 1 && NextCount < CheckedCount)
                {
                    NextCount -= 1;
                    TabMedicalmaster.SelectedIndex = (Int32)CheckedQcTab.Rows[NextCount]["TabNo"];
                }
                else if (NextCount == CheckedCount - 1)
                {
                    //btnPrevious.IsEnabled = false;
                    //btnNext.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (NextCount >= 0 && NextCount < CheckedCount - 1)
                {
                    NextCount += 1;
                    TabMedicalmaster.SelectedIndex = (Int32)CheckedQcTab.Rows[NextCount]["TabNo"];
                }
                else if (NextCount == CheckedCount - 1)
                {
                    //btnPrevious.IsEnabled = true;
                    //btnNext.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnkotno_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                lblqcid.Content = btn.Uid;
                DataTable dt = new DataTable();
                dt = ObjCorrMag.GetQcDetails(btn.Uid);
                // CheckedFunction
                FillQCCheckDetails(dt);
                TabChangeWithCheckedValue(dt);
                GetEmployeeDetails(dt.Rows[0]["Refno"].ToString(), DateTime.Parse(dt.Rows[0]["Year"].ToString()), dt.Rows[0]["Compcode"].ToString());              
                TabMedicalmaster.SelectedIndex = (Int32)CheckedQcTab.Rows[0]["TabNo"];
                btnNext.IsEnabled = true;
                btnPrevious.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Lstqcdetails_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #region Shahul
        /* Get Chcked Function */
        void TabChangeWithCheckedValue(DataTable dt)
        {
            try
            {

                DataTable dtt = new DataTable();

                dtt.Columns.Add(new DataColumn("Tab", typeof(string)));
                dtt.Columns.Add(new DataColumn("TabNo", typeof(Int32)));
                dtt.Columns.Add(new DataColumn("Value", typeof(bool)));

                dtt.Rows.Add("Generaldet", 0, dt.Rows[0]["Generaldet"]);
                dtt.Rows.Add("Family", 1, dt.Rows[0]["Family"]);
                dtt.Rows.Add("Laprpt2", 2, dt.Rows[0]["Laprpt2"]);
                dtt.Rows.Add("Labrpt1",3, dt.Rows[0]["Labrpt1"]);
                dtt.Rows.Add("Labrpt3", 4, dt.Rows[0]["Labrpt3"]);
                dtt.Rows.Add("Systemic", 5, dt.Rows[0]["Systemic"]);


                foreach (DataRow dr in dtt.Rows)
                {
                    if ((bool)dr["Value"] == true)
                    {
                        CheckedCount += 1;
                    }
                }
                //DataTable dt1 = dtt.Sele
                DataRow[] result = dtt.Select("Value=false");
                foreach (DataRow dr in result)
                {
                    dr.Delete();
                }
                CheckedQcTab = dtt;
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        /*Get details based on Ref_No(K.Sheet no)*/
        void GetEmployeeDetails(string ref_no, DateTime year, string CompanyCode)
        {
            try
            {
                // DateTime dtyear = new DateTime(Convert.ToInt32(_Calendar.DisplayDate.Year), Convert.ToInt32(_Calendar.DisplayDate.Month), 01);
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                dt = objMedMasBO.GetPersonalDetails("", ref_no, "GetDetailsByRefNo", year, CompanyCode);
                if (dt.Rows.Count > 0)
                {
                    compcode = dt.Rows[0]["CompanyCode"].ToString();
                    compname = dt.Rows[0]["CompanyName"].ToString();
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
                    txtbloodsugarfasting.Text = dt.Rows[0]["BLOOD_SUGAR_FASTING"].ToString();
                    txttotcholestrol.Text = dt.Rows[0]["TOTAL_CHOLESTROL"].ToString();
                    txthdlcholestrol.Text = dt.Rows[0]["HDL_CHOLESTROL"].ToString();
                    txtvldl.Text = dt.Rows[0]["VLDL"].ToString();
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
                }
                else
                {
                    clear();
                }
                // ds = objMedMasBO.GetEmployeeDetailsBO(ref_no, Convert.ToInt32(_Calendar.DisplayDate.Month), Convert.ToInt32(_Calendar.DisplayDate.Year), CompanyCode);
                ds = objMedMasBO.GetEmployeeDetailsBO(ref_no, Convert.ToInt32(DateTime.Parse(dt.Rows[0]["Year"].ToString()).Month),
                    Convert.ToInt32(DateTime.Parse(dt.Rows[0]["Year"].ToString()).Year), CompanyCode);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtrefno.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
                        txtempno.Text = ds.Tables[0].Rows[0]["Emp_ID"].ToString();
                        txtage.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                        txtsex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();
                        txtexperience.Text = ds.Tables[0].Rows[0]["experience"].ToString();
                        dpdiadate.SelectedDate = (DateTime)ds.Tables[0].Rows[0]["Year"];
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

        void FillQCCheckDetails(DataTable dt)
        {
            try
            {
                // General
                if ((bool)dt.Rows[0]["Generaldet"] == true)
                {
                    ChkGeneraldet.IsChecked = true;
                }
                else
                {
                    ChkGeneraldet.IsChecked = false;
                }
                // Family
                if ((bool)dt.Rows[0]["Family"] == true)
                {
                    ChkFamily.IsChecked = true;
                }
                else
                {
                    ChkFamily.IsChecked = false;
                }
                // Systemic
                if ((bool)dt.Rows[0]["Systemic"] == true)
                {
                    ChkSystemic.IsChecked = true;
                }
                else
                {
                    ChkSystemic.IsChecked = false;
                }
                // Labrpt1
                if ((bool)dt.Rows[0]["Labrpt1"] == true)
                {
                    ChkHeamogram.IsChecked = true;
                }
                else
                {
                    ChkHeamogram.IsChecked = false;
                }
                // Laprpt2
                if ((bool)dt.Rows[0]["Laprpt2"] == true)
                {
                    ChkLipidPro.IsChecked = true;
                }
                else
                {
                    ChkLipidPro.IsChecked = false;
                }
                if ((bool)dt.Rows[0]["Labrpt3"] == true)
                {
                    ckbUrineAnalysis.IsChecked = true;
                }
                else
                {
                    ckbUrineAnalysis.IsChecked = false;
                }
                txtcomment.Text = dt.Rows[0]["Comment"].ToString();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        #endregion

        private int Scorecardcalc()
        {
            int scval = 0;
            try
            {
                if ((cmbbprest.Text.Substring(7).Trim()) == "NORMAL")
                {
                    SCBP = 0;
                }
                else if ((cmbbprest.Text.Substring(7).Trim()) == "MODERATE")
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


                if (cmbcigarettes.Text == "YES")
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
    }
}
