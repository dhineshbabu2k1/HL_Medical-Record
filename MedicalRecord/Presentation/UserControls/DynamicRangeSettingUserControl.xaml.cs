using System;
using System.Windows;
using System.Windows.Controls;
using MedicalRecord.Bussiness_Logic;
using System.Data;

namespace MedicalRecord.Presentation.UserControls
{
    /// <summary>
    /// Interaction logic for DynamicRangeSettingUserControl.xaml
    /// </summary>
    public partial class DynamicRangeSettingUserControl : UserControl
    {
        RangeSettingsBO ObjRangeSettingsBO = new RangeSettingsBO();
        Utilities Objuti = new Utilities();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();


        public DynamicRangeSettingUserControl()
        {
            InitializeComponent();
            Bind();
        }

        //private void validation()
        //{
        //    try
        //    {
                             
        //    }
        //    catch (Exception ex)
        //    {
        //        Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);

        //    }
        //}


        private void btnsave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (decimal.Parse(txthbmalebelow28start.Text) > decimal.Parse(txthbmalebelow28end.Text))
                {
                    Utilities.Message("Please check the Male Below 28 End value");
                    return;
                }
                if (decimal.Parse(txthbmaleabv28start.Text) > decimal.Parse(txthbmaleabv28end.Text))
                {
                    Utilities.Message("Please check the Male Above 28 End value");
                    return;
                }
                if (decimal.Parse(txthbfemalestart.Text) > decimal.Parse(txthbfemaleend.Text))
                {
                    Utilities.Message("Please check the Female End value");
                    return;
                }
                if (decimal.Parse(txtwbcstart.Text) > decimal.Parse(txtwbcend.Text))
                {
                    Utilities.Message("Please check the WBC End value");
                    return;
                }
                if (decimal.Parse(txtneutrostart.Text) > decimal.Parse(txtneutroend.Text))
                {
                    Utilities.Message("Please check the Neutro End value");
                    return;
                }
                if (decimal.Parse(txteosinostart.Text) > decimal.Parse(txtesoinoend.Text))
                {
                    Utilities.Message("Please check the Eosino End value");
                    return;
                }
                if (decimal.Parse(txtmonocytestart.Text) > decimal.Parse(txtmonocyteend.Text))
                {
                    Utilities.Message("Please check the Monocyte End value");
                    return;
                }
                if (decimal.Parse(txtmchcstart.Text) > decimal.Parse(txtmchcend.Text))
                {
                    Utilities.Message("Please check the MCHC End value");
                    return;
                }
                if (decimal.Parse(txtesrstart.Text) > decimal.Parse(txtesrend.Text))
                {
                    Utilities.Message("Please check the ESR End value");
                    return;
                }
                if (decimal.Parse(txtbloodsugarrandomstart.Text) > decimal.Parse(txtbloodsugarrandomend.Text))
                {
                    Utilities.Message("Please check the Blood Sugar Random End value");
                    return;
                }
                if (decimal.Parse(txtserumstart.Text) > decimal.Parse(txtserumend.Text))
                {
                    Utilities.Message("Please check the Serum End value");
                    return;
                }
                if (decimal.Parse(txtureastart.Text) > decimal.Parse(txtureaend.Text))
                {
                    Utilities.Message("Please check the Urea End value");
                    return;
                }
                if (decimal.Parse(txttotcholstart.Text) > decimal.Parse(txttotcholend.Text))
                {
                    Utilities.Message("Please check the Total chol End value");
                    return;
                }
                if (decimal.Parse(txttglstart.Text) > decimal.Parse(txttglend.Text))
                {
                    Utilities.Message("Please check the TGL End value");
                    return;
                }
                if (decimal.Parse(txthdlstart.Text) > decimal.Parse(txthdlend.Text))
                {
                    Utilities.Message("Please check the HDL End value");
                    return;
                }
                if (decimal.Parse(txtsbilirubinstart.Text) > decimal.Parse(txtsbilirubinend.Text))
                {
                    Utilities.Message("Please check the S-Bilirubin End value");
                    return;
                }
                if (decimal.Parse(txtsgotstart.Text) > decimal.Parse(txtsgotend.Text))
                {
                    Utilities.Message("Please check the SGOT End value");
                    return;
                }
                if (decimal.Parse(txtsgptstart.Text) > decimal.Parse(txtsgptend.Text))
                {
                    Utilities.Message("Please check the SGPT End value");
                    return;
                }
                if (decimal.Parse(txtsapstart.Text) > decimal.Parse(txtsapend.Text))
                {
                    Utilities.Message("Please check the SAP End value");
                    return;
                }
                if (decimal.Parse(txttotprostart.Text) > decimal.Parse(txttotproend.Text))
                {
                    Utilities.Message("Please check the Total Pro End value");
                    return;
                }
                if (decimal.Parse(txtalbuminstart.Text) > decimal.Parse(txtalbuminend.Text))
                {
                    Utilities.Message("Please check the Albumin End value");
                    return;
                }
                if (decimal.Parse(txtglobuminstart.Text) > decimal.Parse(txtglobuminend.Text))
                {
                    Utilities.Message("Please check the Globumin End value");
                    return;
                }
                if (decimal.Parse(txtagratiostart.Text) > decimal.Parse(txtagratioend.Text))
                {
                    Utilities.Message("Please check the A/G Ratio End value");
                    return;
                }
                if (decimal.Parse(txthdlstart.Text) > decimal.Parse(txtLDHEnd.Text))
                {
                    Utilities.Message("Please check the LDH End value");
                    return;
                }             

                if (decimal.Parse(txturicacidStart.Text) > decimal.Parse(txturicacidEnd.Text))
                {
                    Utilities.Message("Please check the Uric acid End value");
                    return;
                }


                if (decimal.Parse(txtPlateStart.Text) > decimal.Parse(txtPlateEnd.Text))
                {
                    Utilities.Message("Please check the Plate Count End value");
                    return;
                }

                if (decimal.Parse(txtGammaGtStart.Text) > decimal.Parse(txtGammaGtEnd.Text))
                {
                    Utilities.Message("Please check the Gamma GT End value");
                    return;
                }

                if (decimal.Parse(txtpsaStart.Text) > decimal.Parse(txtpsaEnd.Text))
                {
                    Utilities.Message("Please check the PSA End value");
                    return;
                }

                if (decimal.Parse(txtthyroidprofileStart.Text) > decimal.Parse(txtthyroidprofileEnd.Text))
                {
                    Utilities.Message("Please check the TSH End value");
                    return;
                }



                if (decimal.Parse(txtSerumSodiumStart.Text) > decimal.Parse(txtSerumSodiumEnd.Text))
                {
                    Utilities.Message("Please check the Serum Sodium End value");
                    return;
                }
                if (decimal.Parse(txtSerumPotassiumStart.Text) > decimal.Parse(txtSerumPotassiumEnd.Text))
                {
                    Utilities.Message("Please check the Serum Potassium End value");
                    return;
                }
                if (decimal.Parse(txtSerumChlorideStart.Text) > decimal.Parse(txtSerumChlorideEnd.Text))
                {
                    Utilities.Message("Please check the Serum Chloride End value");
                    return;
                }
                if (decimal.Parse(txtSerumCalciumStart.Text) > decimal.Parse(txtSerumCalciumEnd.Text))
                {
                    Utilities.Message("Please check the Serum Calcium End value");
                    return;
                }
                if (decimal.Parse(txtBUNStart.Text) > decimal.Parse(txtBUNEnd.Text))
                {
                    Utilities.Message("Please check the BUN End value");
                    return;
                }
                if (decimal.Parse(txtVitaminDStart.Text) > decimal.Parse(txtVitaminDEnd.Text))
                {
                    Utilities.Message("Please check the 25-OH Vitamin D End value");
                    return;
                }
                if (decimal.Parse(txtVitaminB12Start.Text) > decimal.Parse(txtVitaminB12End.Text))
                {
                    Utilities.Message("Please check the Vitamin B-12 End value");
                    return;
                }

                ObjRangeSettingsBO.UpdateBA(lblrangeid.Content.ToString(), txthbmalebelow28start.Text, txthbmalebelow28end.Text, txthbmaleabv28start.Text, txthbmaleabv28end.Text, txthbfemalestart.Text, txthbfemaleend.Text, txtwbcstart.Text, txtwbcend.Text, txtneutrostart.Text, txtneutroend.Text, txteosinostart.Text, txtesoinoend.Text, txtmonocytestart.Text, txtmonocyteend.Text, txtmchcstart.Text, txtmchcend.Text, txtesrstart.Text, txtesrend.Text, txtbloodsugarrandomstart.Text, txtbloodsugarrandomend.Text, txtserumstart.Text, txtserumend.Text, txtureastart.Text, txtureaend.Text, txttotcholstart.Text, txttotcholend.Text, txttglstart.Text, txttglend.Text, txthdlstart.Text, txthdlend.Text, txtsbilirubinstart.Text, txtsbilirubinend.Text, txtsgotstart.Text, txtsgotend.Text, txtsgptstart.Text, txtsgptend.Text, txtsapstart.Text, txtsapend.Text, txttotprostart.Text, txttotproend.Text, txtalbuminstart.Text, txtalbuminend.Text, txtglobuminstart.Text, txtglobuminend.Text, txtagratiostart.Text, txtagratioend.Text,txtLDHStart.Text,txtLDHEnd.Text,txtGammaGtStart.Text,txtGammaGtEnd.Text,txtPlateStart.Text,txtPlateEnd.Text,txtthyroidprofileStart.Text,txtthyroidprofileEnd.Text,txturicacidStart.Text,txturicacidEnd.Text,txtpsaStart.Text,txtpsaEnd.Text, txtSerumSodiumStart.Text, txtSerumSodiumEnd.Text, txtSerumPotassiumStart.Text, txtSerumPotassiumEnd.Text, txtSerumChlorideStart.Text, txtSerumChlorideEnd.Text, txtSerumCalciumStart.Text, txtSerumCalciumEnd.Text, txtBUNStart.Text, txtBUNEnd.Text, txtVitaminDStart.Text, txtVitaminDEnd.Text, txtVitaminB12Start.Text, txtVitaminB12End.Text);
               // Bind();
                Objuti.Bind();
                Utilities.Message("Saved Successfully");

            }
            catch (Exception ex)
            {
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clear();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Bind()
        {
            try
            {
                ds = new DataSet();
                ds = ObjRangeSettingsBO.GetRangeDetailsBO(int.Parse(lblrangeid.Content.ToString()), "GetDetails");
                dt = new DataTable();
                dt=ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    lblrangeid.Content = dt.Rows[0]["id"].ToString();
                    txthbmalebelow28start.Text = dt.Rows[0]["hb_malebelow28start"].ToString();
                    txthbmalebelow28end.Text = dt.Rows[0]["hb_malebelow28end"].ToString();
                    txthbmaleabv28start.Text = dt.Rows[0]["hb_maleabove28start"].ToString();
                    txthbmaleabv28end.Text = dt.Rows[0]["hb_maleabove28end"].ToString();
                    txthbfemalestart.Text = dt.Rows[0]["hb_femalestart"].ToString();
                    txthbfemaleend.Text = dt.Rows[0]["hb_femaleend"].ToString();
                    txtwbcstart.Text = dt.Rows[0]["wbcstart"].ToString();
                    txtwbcend.Text = dt.Rows[0]["wbcend"].ToString();
                    txtneutrostart.Text = dt.Rows[0]["neutrostart"].ToString();
                    txtneutroend.Text = dt.Rows[0]["neutroend"].ToString();
                    txteosinostart.Text = dt.Rows[0]["eosinostart"].ToString();
                    txtesoinoend.Text = dt.Rows[0]["eosinoend"].ToString();
                    txtmonocytestart.Text = dt.Rows[0]["monocytestart"].ToString();
                    txtmonocyteend.Text = dt.Rows[0]["monocyteend"].ToString();
                    txtmchcstart.Text = dt.Rows[0]["mchcstart"].ToString();
                    txtmchcend.Text = dt.Rows[0]["mchcend"].ToString();
                    txtesrstart.Text = dt.Rows[0]["esrstart"].ToString();
                    txtesrend.Text = dt.Rows[0]["esrend"].ToString();
                    txtbloodsugarrandomstart.Text = dt.Rows[0]["bloodsugarrandomstart"].ToString();
                    txtbloodsugarrandomend.Text = dt.Rows[0]["bloodsugarrandomend"].ToString();
                    txtserumstart.Text = dt.Rows[0]["serumstart"].ToString();
                    txtserumend.Text = dt.Rows[0]["serumend"].ToString();
                    txtureastart.Text = dt.Rows[0]["UREAstart"].ToString();
                    txtureaend.Text = dt.Rows[0]["UREAend"].ToString();
                    txttotcholstart.Text = dt.Rows[0]["totalcholestrolstart"].ToString();
                    txttotcholend.Text = dt.Rows[0]["totalcholestrolend"].ToString();
                    txttglstart.Text = dt.Rows[0]["tglstart"].ToString();
                    txttglend.Text = dt.Rows[0]["tglend"].ToString();
                    txthdlstart.Text = dt.Rows[0]["hdlstart"].ToString();
                    txthdlend.Text = dt.Rows[0]["hdlend"].ToString();
                    txtsbilirubinstart.Text = dt.Rows[0]["sbilirubinstart"].ToString();
                    txtsbilirubinend.Text = dt.Rows[0]["sbilirubinend"].ToString();
                    txtsgotstart.Text = dt.Rows[0]["sgotstart"].ToString();
                    txtsgotend.Text = dt.Rows[0]["sgotend"].ToString();
                    txtsgptstart.Text = dt.Rows[0]["sgptstart"].ToString();
                    txtsgptend.Text = dt.Rows[0]["sgptend"].ToString();
                    txtsapstart.Text = dt.Rows[0]["sapstart"].ToString();
                    txtsapend.Text = dt.Rows[0]["sapend"].ToString();
                    txttotprostart.Text = dt.Rows[0]["totalproteinstart"].ToString();
                    txttotproend.Text = dt.Rows[0]["totalproteinend"].ToString();
                    txtalbuminstart.Text = dt.Rows[0]["albuminstart"].ToString();
                    txtalbuminend.Text = dt.Rows[0]["albuminend"].ToString();
                    txtglobuminstart.Text = dt.Rows[0]["globuminstart"].ToString();
                    txtglobuminend.Text = dt.Rows[0]["globuminend"].ToString();
                    txtagratiostart.Text = dt.Rows[0]["agratiostart"].ToString();
                    txtagratioend.Text = dt.Rows[0]["agratioend"].ToString();
                    txtLDHStart.Text = dt.Rows[0]["ldhstart"].ToString();
                    txtLDHEnd.Text = dt.Rows[0]["ldhend"].ToString();

                    txtGammaGtStart.Text = dt.Rows[0]["gammagtstart"].ToString();
                    txtGammaGtEnd.Text = dt.Rows[0]["gamagtend"].ToString();
                    txtPlateStart.Text = dt.Rows[0]["PlateletCountStart"].ToString();
                    txtPlateEnd.Text= dt.Rows[0]["PlateletCountEnd"].ToString();
                    txtthyroidprofileStart.Text = dt.Rows[0]["thyroidprofilestart"].ToString();
                    txtthyroidprofileEnd.Text = dt.Rows[0]["thyroidprofileend"].ToString();
                    txturicacidStart.Text = dt.Rows[0]["uricacidstart"].ToString();
                    txturicacidEnd.Text = dt.Rows[0]["uricacidend"].ToString();
                    txtpsaStart.Text = dt.Rows[0]["PSAStart"].ToString();
                    txtpsaEnd.Text = dt.Rows[0]["PSAEnd"].ToString();
                    if (dt.Columns.Contains("SerumSodiumStart") && dt.Rows[0]["SerumSodiumStart"] != DBNull.Value)
                    {
                        txtSerumSodiumStart.Text = dt.Rows[0]["SerumSodiumStart"].ToString();
                        txtSerumSodiumEnd.Text = dt.Rows[0]["SerumSodiumEnd"].ToString();
                        txtSerumPotassiumStart.Text = dt.Rows[0]["SerumPotassiumStart"].ToString();
                        txtSerumPotassiumEnd.Text = dt.Rows[0]["SerumPotassiumEnd"].ToString();
                        txtSerumChlorideStart.Text = dt.Rows[0]["SerumChlorideStart"].ToString();
                        txtSerumChlorideEnd.Text = dt.Rows[0]["SerumChlorideEnd"].ToString();
                        txtSerumCalciumStart.Text = dt.Rows[0]["SerumCalciumStart"].ToString();
                        txtSerumCalciumEnd.Text = dt.Rows[0]["SerumCalciumEnd"].ToString();
                    }

                    if (dt.Columns.Contains("BUNStart") && dt.Rows[0]["BUNStart"] != DBNull.Value)
                    {
                        txtBUNStart.Text = dt.Rows[0]["BUNStart"].ToString();
                        txtBUNEnd.Text = dt.Rows[0]["BUNEnd"].ToString();
                    }

                    if (dt.Columns.Contains("VitaminDStart") && dt.Rows[0]["VitaminDStart"] != DBNull.Value)
                    {
                        txtVitaminDStart.Text = dt.Rows[0]["VitaminDStart"].ToString();
                        txtVitaminDEnd.Text = dt.Rows[0]["VitaminDEnd"].ToString();
                        txtVitaminB12Start.Text = dt.Rows[0]["VitaminB12Start"].ToString();
                        txtVitaminB12End.Text = dt.Rows[0]["VitaminB12End"].ToString();
                    }
                }               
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
                lblrangeid.Content = "0";
                txthbmalebelow28start.Text = "0";
                txthbmalebelow28end.Text = "0";
                txthbmaleabv28start.Text = "0";
                txthbmaleabv28end.Text = "0";
                txthbfemalestart.Text = "0";
                txthbfemaleend.Text = "0";
                txtwbcstart.Text = "0";
                txtwbcend.Text = "0";
                txtneutrostart.Text = "0";
                txtneutroend.Text = "0";
                txteosinostart.Text = "0";
                txtesoinoend.Text = "0";
                txtmonocytestart.Text = "0";
                txtmonocyteend.Text = "0";
                txtmchcstart.Text = "0";
                txtmchcend.Text = "0";
                txtesrstart.Text = "0";
                txtesrend.Text = "0";
                txtbloodsugarrandomstart.Text = "0";
                txtbloodsugarrandomend.Text = "0";
                txtserumstart.Text = "0";
                txtserumend.Text = "0";
                txtureastart.Text = "0";
                txtureaend.Text = "0";
                txttotcholstart.Text = "0";
                txttotcholend.Text = "0";
                txttglstart.Text = "0";
                txttglend.Text = "0";
                txthdlstart.Text = "0";
                txthdlend.Text = "";
                txtsbilirubinstart.Text = "0";
                txtsbilirubinend.Text = "0";
                txtsgotstart.Text = "0";
                txtsgotend.Text = "0";
                txtsgptstart.Text = "0";
                txtsgptend.Text = "0";
                txtsapstart.Text = "0";
                txtsapend.Text = "0";
                txttotprostart.Text = "0";
                txttotproend.Text = "0";
                txtalbuminstart.Text = "0";
                txtalbuminend.Text = "0";
                txtglobuminstart.Text = "0";
                txtglobuminend.Text = "0";
                txtagratiostart.Text = "0";
                txtagratioend.Text = "0";
                txtLDHStart.Text = "0";
                txtLDHEnd.Text = "0";

                txtGammaGtStart.Text = "0";
                txtGammaGtEnd.Text = "0";
                txtPlateStart.Text = "0";
                txtPlateEnd.Text = "0";
                txtthyroidprofileStart.Text = "0";
                txtthyroidprofileEnd.Text = "0";
                txturicacidStart.Text = "0";
                txturicacidEnd.Text = "0";
                txtpsaStart.Text = "0";
                txtpsaEnd.Text = "0";
                txtSerumSodiumStart.Text = "0";
                txtSerumSodiumEnd.Text = "0";
                txtSerumPotassiumStart.Text = "0";
                txtSerumPotassiumEnd.Text = "0";
                txtSerumChlorideStart.Text = "0";
                txtSerumChlorideEnd.Text = "0";
                txtSerumCalciumStart.Text = "0";
                txtSerumCalciumEnd.Text = "0";
                txtBUNStart.Text = "0";
                txtBUNEnd.Text = "0";
                txtVitaminDStart.Text = "0";
                txtVitaminDEnd.Text = "0";
                txtVitaminB12Start.Text = "0";
                txtVitaminB12End.Text = "0";
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

    }
}
