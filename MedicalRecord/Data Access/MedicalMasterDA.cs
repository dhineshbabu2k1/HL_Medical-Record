using System;
using System.Data;
using System.Data.SqlClient;
namespace MedicalRecord.Data_Access
{
    class MedicalMasterDA
    {
        Utilities obj = new Utilities();

        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public SqlConnection Conn = Utilities.GetConnection();
        public SqlCommand cmd = new SqlCommand();
        SqlDataAdapter sda = new SqlDataAdapter();

        public DataSet GetEmployeeDetailsDA(string ref_no, int mon, int yr, string compcode)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = obj.GetDataSet("Select * from tbl_EmployeeMaster where ref_no='" + ref_no + "' and datepart(m,[Year])=" + mon + " and datepart(yyyy,[Year])=" + yr + " and CompanyCode='" + compcode + "'");
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }
        public DataSet GetEmployeeDetailsByIdDA(string Emp_Id, int mon, int yr, string compcode)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = obj.GetDataSet("Select * from tbl_EmployeeMaster where Emp_Id='" + Emp_Id + "' and datepart(m,[Year])=" + mon + " and datepart(yyyy,[Year])=" + yr + " and CompanyCode='" + compcode + "'");
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public void UpadteEmployeeDetails(string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age,
           string Agent, string experience, string bloodgroup,string companycode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateEmployeeDetails_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@RefNo", RefNo));
                cmd.Parameters.Add(new SqlParameter("@Dept", Dept));
                cmd.Parameters.Add(new SqlParameter("@Name", Name));
                cmd.Parameters.Add(new SqlParameter("@Gender", Gender));
                cmd.Parameters.Add(new SqlParameter("@Plant", Plant));
                cmd.Parameters.Add(new SqlParameter("@Empid", Empid));
                cmd.Parameters.Add(new SqlParameter("@Grade", Grade));
                cmd.Parameters.Add(new SqlParameter("@Age", Age));
                cmd.Parameters.Add(new SqlParameter("@Agent", Agent));
                cmd.Parameters.Add(new SqlParameter("@experience", experience));
                cmd.Parameters.Add(new SqlParameter("@bloodgroup", bloodgroup));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", companycode));
                cmd.Parameters.Add(new SqlParameter("@Task", "UpdateEmpdet"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                } cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }

        }


        public bool MedPersonalDetailsInsertionDA(
            string Ref_No, string Emp_id,
          string Marital_Status, string Cigarettes, string Bp_at_rest, string Weight, string Typhoid_Vaccination,
          string Presenting_Complaints, string AllergicTo, string Defects_Disability, string No_of_Childrens, string Tobacco_snuff,
          string Pulse_rate_at_rest, string Blood_Group, string TT_Injection, string Present_Medications, string Oral_Cavity,
          string Lymph_Nodes, string Diet, string Alcohol, string Height, string BMI,
          string De_Worming, string Obstric_Menstrual_History, string Tuning_Fork_Test, string Pallor, string FATHER_ASTHMA,
          string FATHER_HYPERTENSION, string FATHER_DIABETES, string FATHER_HEART_DISEASE, string FATHER_EPILEPSY, string FATHER_CANCER,
          string FATHER_STROKE, string MOTHER_ASTHMA, string MOTHER_HYPERTENSION, string MOTHER_DIABETES, string MOTHER_HEART_DISEASE,
          string MOTHER_EPILEPSY, string MOTHER_CANCER, string MOTHER_STROKE, string BROTHER_ASTHMA, string BROTHER_HYPERTENSION,
          string BROTHER_DIABETES, string BROTHER_HEART_DISEASE, string BROTHER_EPILEPSY, string BROTHER_CANCER, string BROTHER_STROKE,
          string SISTER_ASTHMA, string SISTER_HYPERTENSION, string SISTER_DIABETES, string SISTER_HEART_DISEASE, string SISTER_EPILEPSY,
          string SISTER_CANCER, string SISTER_STROKE, string Heamogram, string Total_WBC, string VDRL,
          string Salmonella_typhi_O, string Salmonella_typhi_H, string Salmonella_typhi_AH, string Salmonella_typhi_BH, string Neutrophils,
          string Lymphocytes, string Eosinophils, string Basiphil, string Monocytes, string Red_Blood_Cells,
          string P_C_V, string M_C_V, string M_C_H, string M_C_H_C, string E_S_R_1hour,
          string BLOOD_SUGAR_RANDOM, string BLOOD_SUGAR_FASTING, string SerumCreatinine, string Urea, string TOTAL_CHOLESTROL,
          string HDL_CHOLESTROL, string VLDL, string LDH, string TRIGLYCERIDERS, string LDL_CHOLESTROL, string CHOLESTROL_RATIO,
          string S_BILIRUBIN, string SGPT, string TOTAL_PROTEIN, string GLOBULIN, string SGOT,
          string SAP, string LFT_ALBUMIN, string AG_RATIO, string Colour, string Appearance,
          string Reaction, string ALBUMIN, string SUGAR, string Micro_PUS_Cell, string Micro_EPITHELIAL_CELLS,
          string Micro_RBC_CAST, string Micro_CRYSTALS, string Micro_OTHERS, string Stool_PUS_CELL, string Stool_RBCS,
          string Stool_MUCUS, string Stool_TROPHOZOITES, string Stool_OVA, string Stool_CYST, string Stool_MICRO_ORGANISM,
          string Stool_Others, string Stool_CULTURE_and_SENSITIVITY, string RESPIRATORY_SYSTEM, string CARDIO_VASCULAR_SYSTEM, string CENTRAL_NERVOUS_SYSTEM,
          string ABDOMEN, string SKIN, string ECG, string PFT, string AUDIO,
          string X_RAY, bool Refer_To_Eye_pecialist_of_DV_Correction, bool Decrease_Stress_With_Relaxation_Excercise, bool Avoid_Spicy_Oliy_Foods, bool Drink_Plenty_Of_Fluids,
          bool Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol, bool Maintain_Healthy_Weight, bool Eat_Nutritious_And_Balanced_Diet, bool Advice_Specialist_Opinion, bool DIETARYADVICE, string RIGHT_dv, string RIGHT_NV,
          string RIGHT_COLOUR_VISION, string RIGHT_CORRECTION, string LEFT_dv, string LEFT_NV, string LEFT_COLOUR_VISION,
          string LEFT_CORRECTION, string IMPRESSION_RECOMMENDATION, string COLOUR_VISION, string TYPE1, string TYPE2,
          string ACTIVITY1, string ACTIVITY2, string TOTAL_KCALS1, string TOTAL_KCALS2, bool Heamogramnormal,
          bool Heamogramempty, bool LipidEmpty, bool LipidNormal, bool LFTEmpty, bool LipidOverallEmpty,
          bool UrineNormal, bool UrineEmpty, bool FamilyHistory, string ScoreCard, string ScorePFT,
          string ScoreChronic, string ScoreExc, string ScoreEcg, string ScoreFamHis, string ScoreAduio,
          string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate, string plateletcount, string uricacid, string gammagt, string tsh, string psa, string Vertigo, string PotentialHydrogen, string Hemoglobin_A1c_HbA1c, string HBsAg, string HIV, string T3, string T4,
          string UrineLead, string pBloodLead,
          string Hepatitis_A, string Hepatitis_B,
          string BacFaeces_Consistency, string BacFaeces_Mucus, string BacFaeces_Leucocytes, string BacFaeces_Erythrocytes,
          string BacFaeces_Parasites, string BacFaeces_Shigella, string BacFaeces_Campylobacter, string BacFaeces_Aeromonas,
          string BacUrine_Appearance, string BacUrine_PusCells, string BacUrine_Erythrocytes, string BacUrine_Bacteria,
          string BacUrine_YeastCells, string BacUrine_Culture, string BacUrine_CultureSensitivity,
          string Stool_Colour, string Stool_FormConsistency, string Stool_VisibleBlood, string Stool_OccultBlood, string Stool_Reaction, string Stool_ReducingSubstances,
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "",
          string SerumSodium = "", string SerumPotassium = "", string SerumChloride = "", string SerumCalcium = "", string BUN = "", string VitaminD = "", string VitaminB12 = "")
        {
            try
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Ref_No", Ref_No));
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@Marital_Status", Marital_Status));
                cmd.Parameters.Add(new SqlParameter("@Cigarettes", Cigarettes));
                cmd.Parameters.Add(new SqlParameter("@Bp_at_rest", Bp_at_rest));
                cmd.Parameters.Add(new SqlParameter("@Weight", Weight));
                cmd.Parameters.Add(new SqlParameter("@Typhoid_Vaccination", Typhoid_Vaccination));
                cmd.Parameters.Add(new SqlParameter("@Presenting_Complaints", Presenting_Complaints));
                cmd.Parameters.Add(new SqlParameter("@AllergicTo", AllergicTo));
                cmd.Parameters.Add(new SqlParameter("@Defects_Disability", Defects_Disability));
                cmd.Parameters.Add(new SqlParameter("@No_of_Childrens", No_of_Childrens));
                cmd.Parameters.Add(new SqlParameter("@Tobacco_snuff", Tobacco_snuff));
                cmd.Parameters.Add(new SqlParameter("@Pulse_rate_at_rest", Pulse_rate_at_rest));
                cmd.Parameters.Add(new SqlParameter("@Blood_Group", Blood_Group));
                cmd.Parameters.Add(new SqlParameter("@TT_Injection", TT_Injection));
                cmd.Parameters.Add(new SqlParameter("@Present_Medications", Present_Medications));
                cmd.Parameters.Add(new SqlParameter("@Oral_Cavity", Oral_Cavity));
                cmd.Parameters.Add(new SqlParameter("@Lymph_Nodes", Lymph_Nodes));
                cmd.Parameters.Add(new SqlParameter("@Diet", Diet));
                cmd.Parameters.Add(new SqlParameter("@Alcohol", Alcohol));
                cmd.Parameters.Add(new SqlParameter("@Height", Height));
                cmd.Parameters.Add(new SqlParameter("@BMI", BMI));
                cmd.Parameters.Add(new SqlParameter("@De_Worming", De_Worming));
                cmd.Parameters.Add(new SqlParameter("@Obstric_Menstrual_History", Obstric_Menstrual_History));
                cmd.Parameters.Add(new SqlParameter("@Tuning_Fork_Test", Tuning_Fork_Test));
                cmd.Parameters.Add(new SqlParameter("@Pallor", Pallor));
                cmd.Parameters.Add(new SqlParameter("@FATHER_ASTHMA", FATHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@FATHER_HYPERTENSION", FATHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@FATHER_DIABETES", FATHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@FATHER_HEART_DISEASE", FATHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@FATHER_EPILEPSY", FATHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@FATHER_CANCER", FATHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@FATHER_STROKE", FATHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_ASTHMA", MOTHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_HYPERTENSION", MOTHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_DIABETES", MOTHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_HEART_DISEASE", MOTHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_EPILEPSY", MOTHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_CANCER", MOTHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_STROKE", MOTHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_ASTHMA", BROTHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_HYPERTENSION", BROTHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_DIABETES", BROTHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_HEART_DISEASE", BROTHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_EPILEPSY", BROTHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_CANCER", BROTHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_STROKE", BROTHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@SISTER_ASTHMA", SISTER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@SISTER_HYPERTENSION", SISTER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@SISTER_DIABETES", SISTER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@SISTER_HEART_DISEASE", SISTER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@SISTER_EPILEPSY", SISTER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@SISTER_CANCER", SISTER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@SISTER_STROKE", SISTER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@Heamogram", Heamogram));
                cmd.Parameters.Add(new SqlParameter("@Total_WBC", Total_WBC));
                cmd.Parameters.Add(new SqlParameter("@VDRL", VDRL));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_O", Salmonella_typhi_O));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_H", Salmonella_typhi_H));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_AH", Salmonella_typhi_AH));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_BH", Salmonella_typhi_BH));
                cmd.Parameters.Add(new SqlParameter("@Neutrophils", Neutrophils));
                cmd.Parameters.Add(new SqlParameter("@Lymphocytes", Lymphocytes));
                cmd.Parameters.Add(new SqlParameter("@Eosinophils", Eosinophils));
                cmd.Parameters.Add(new SqlParameter("@Basiphil", Basiphil));
                cmd.Parameters.Add(new SqlParameter("@Monocytes", Monocytes));
                cmd.Parameters.Add(new SqlParameter("@Red_Blood_Cells", Red_Blood_Cells));
                cmd.Parameters.Add(new SqlParameter("@P_C_V", P_C_V));
                cmd.Parameters.Add(new SqlParameter("@M_C_V", M_C_V));
                cmd.Parameters.Add(new SqlParameter("@M_C_H", M_C_H));
                cmd.Parameters.Add(new SqlParameter("@M_C_H_C", M_C_H_C));
                cmd.Parameters.Add(new SqlParameter("@E_S_R_1hour", E_S_R_1hour));
                cmd.Parameters.Add(new SqlParameter("@BLOOD_SUGAR_RANDOM", BLOOD_SUGAR_RANDOM));
                cmd.Parameters.Add(new SqlParameter("@SerumCreatinine", SerumCreatinine));
                cmd.Parameters.Add(new SqlParameter("@Urea", Urea));
                cmd.Parameters.Add(new SqlParameter("@BLOOD_SUGAR_FASTING", BLOOD_SUGAR_FASTING));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_CHOLESTROL", TOTAL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@HDL_CHOLESTROL", HDL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@LDH", LDH));
                cmd.Parameters.Add(new SqlParameter("@VLDL", VLDL));
                cmd.Parameters.Add(new SqlParameter("@TRIGLYCERIDERS", TRIGLYCERIDERS));
                cmd.Parameters.Add(new SqlParameter("@LDL_CHOLESTROL", LDL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@CHOLESTROL_RATIO", CHOLESTROL_RATIO));
                cmd.Parameters.Add(new SqlParameter("@S_BILIRUBIN", S_BILIRUBIN));
                cmd.Parameters.Add(new SqlParameter("@SGPT", SGPT));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_PROTEIN", TOTAL_PROTEIN));
                cmd.Parameters.Add(new SqlParameter("@GLOBULIN", GLOBULIN));
                cmd.Parameters.Add(new SqlParameter("@SGOT", SGOT));
                cmd.Parameters.Add(new SqlParameter("@SAP", SAP));
                cmd.Parameters.Add(new SqlParameter("@LFT_ALBUMIN", LFT_ALBUMIN));
                cmd.Parameters.Add(new SqlParameter("@AG_RATIO", AG_RATIO));
                cmd.Parameters.Add(new SqlParameter("@Colour", Colour));
                cmd.Parameters.Add(new SqlParameter("@Appearance", Appearance));
                cmd.Parameters.Add(new SqlParameter("@Reaction", Reaction));
                cmd.Parameters.Add(new SqlParameter("@ALBUMIN", ALBUMIN));
                cmd.Parameters.Add(new SqlParameter("@SUGAR", SUGAR));
                cmd.Parameters.Add(new SqlParameter("@Micro_PUS_Cell", Micro_PUS_Cell));
                cmd.Parameters.Add(new SqlParameter("@Micro_EPITHELIAL_CELLS", Micro_EPITHELIAL_CELLS));
                cmd.Parameters.Add(new SqlParameter("@Micro_RBC_CAST", Micro_RBC_CAST));
                cmd.Parameters.Add(new SqlParameter("@Micro_CRYSTALS", Micro_CRYSTALS));
                cmd.Parameters.Add(new SqlParameter("@Micro_OTHERS", Micro_OTHERS));
                cmd.Parameters.Add(new SqlParameter("@Stool_PUS_CELL", Stool_PUS_CELL));
                cmd.Parameters.Add(new SqlParameter("@Stool_RBCS", Stool_RBCS));
                cmd.Parameters.Add(new SqlParameter("@Stool_MUCUS", Stool_MUCUS));
                cmd.Parameters.Add(new SqlParameter("@Stool_TROPHOZOITES", Stool_TROPHOZOITES));
                cmd.Parameters.Add(new SqlParameter("@Stool_OVA", Stool_OVA));
                cmd.Parameters.Add(new SqlParameter("@Stool_CYST", Stool_CYST));
                cmd.Parameters.Add(new SqlParameter("@Stool_MICRO_ORGANISM", Stool_MICRO_ORGANISM));
                cmd.Parameters.Add(new SqlParameter("@Stool_Others", Stool_Others));
                cmd.Parameters.Add(new SqlParameter("@Stool_CULTURE_and_SENSITIVITY", Stool_CULTURE_and_SENSITIVITY));
                cmd.Parameters.Add(new SqlParameter("@RESPIRATORY_SYSTEM", RESPIRATORY_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@CARDIO_VASCULAR_SYSTEM", CARDIO_VASCULAR_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@CENTRAL_NERVOUS_SYSTEM", CENTRAL_NERVOUS_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@ABDOMEN", ABDOMEN));
                cmd.Parameters.Add(new SqlParameter("@SKIN", SKIN));
                cmd.Parameters.Add(new SqlParameter("@ECG", ECG));
                cmd.Parameters.Add(new SqlParameter("@PFT", PFT));
                cmd.Parameters.Add(new SqlParameter("@AUDIO", AUDIO));
                cmd.Parameters.Add(new SqlParameter("@XRAY", X_RAY));
                cmd.Parameters.Add(new SqlParameter("@Refer_To_Eye_pecialist_of_DV_Correction", Refer_To_Eye_pecialist_of_DV_Correction));
                cmd.Parameters.Add(new SqlParameter("@Decrease_Stress_With_Relaxation_Excercise", Decrease_Stress_With_Relaxation_Excercise));
                cmd.Parameters.Add(new SqlParameter("@Avoid_Spicy_Oliy_Foods", Avoid_Spicy_Oliy_Foods));
                cmd.Parameters.Add(new SqlParameter("@Drink_Plenty_Of_Fluids", Drink_Plenty_Of_Fluids));
                cmd.Parameters.Add(new SqlParameter("@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol", Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol));
                cmd.Parameters.Add(new SqlParameter("@Maintain_Healthy_Weight", Maintain_Healthy_Weight));
                cmd.Parameters.Add(new SqlParameter("@Eat_Nutritious_And_Balanced_Diet", Eat_Nutritious_And_Balanced_Diet));
                cmd.Parameters.Add(new SqlParameter("@Advice_Specialist_Opinion", Advice_Specialist_Opinion));
                cmd.Parameters.Add(new SqlParameter("@DIETARYADVICE", DIETARYADVICE));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_dv", RIGHT_dv));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_NV", RIGHT_NV));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_COLOUR_VISION", RIGHT_COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_CORRECTION", RIGHT_CORRECTION));
                cmd.Parameters.Add(new SqlParameter("@LEFT_dv", LEFT_dv));
                cmd.Parameters.Add(new SqlParameter("@LEFT_NV", LEFT_NV));
                cmd.Parameters.Add(new SqlParameter("@LEFT_COLOUR_VISION", LEFT_COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@LEFT_CORRECTION", LEFT_CORRECTION));
                cmd.Parameters.Add(new SqlParameter("@IMPRESSIONRECOMMENDATION", IMPRESSION_RECOMMENDATION));
                cmd.Parameters.Add(new SqlParameter("@COLOUR_VISION", COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@TYPE1", TYPE1));
                cmd.Parameters.Add(new SqlParameter("@TYPE2", TYPE2));
                cmd.Parameters.Add(new SqlParameter("@ACTIVITY1", ACTIVITY1));
                cmd.Parameters.Add(new SqlParameter("@ACTIVITY2", ACTIVITY2));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_KCALS1", TOTAL_KCALS1));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_KCALS2", TOTAL_KCALS2));
                cmd.Parameters.Add(new SqlParameter("@Heamogramnormal", Heamogramnormal));
                cmd.Parameters.Add(new SqlParameter("@Heamogramempty", Heamogramempty));
                cmd.Parameters.Add(new SqlParameter("@LipidEmpty", LipidEmpty));
                cmd.Parameters.Add(new SqlParameter("@LipidNormal", LipidNormal));
                cmd.Parameters.Add(new SqlParameter("@LFTEmpty", LFTEmpty));
                cmd.Parameters.Add(new SqlParameter("@LipidOverallEmpty", LipidOverallEmpty));
                cmd.Parameters.Add(new SqlParameter("@UrineNormal", UrineNormal));
                cmd.Parameters.Add(new SqlParameter("@UrineEmpty", UrineEmpty));
                cmd.Parameters.Add(new SqlParameter("@FamilyHistory", FamilyHistory));

                cmd.Parameters.Add(new SqlParameter("@ScoreCard", ScoreCard));
                cmd.Parameters.Add(new SqlParameter("@ScorePFT", ScorePFT));
                cmd.Parameters.Add(new SqlParameter("@ScoreChronic", ScoreChronic));
                cmd.Parameters.Add(new SqlParameter("@ScoreExc", ScoreExc));
                cmd.Parameters.Add(new SqlParameter("@ScoreEcg", ScoreEcg));
                cmd.Parameters.Add(new SqlParameter("@ScoreFamHis", ScoreFamHis));
                cmd.Parameters.Add(new SqlParameter("@ScoreAduio", ScoreAduio));

                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@StaffId", Properties.Settings.Default.SId));
                cmd.Parameters.Add(new SqlParameter("@Year", dtyear));
                cmd.Parameters.Add(new SqlParameter("@HtUnit", HtUnit));               
                cmd.Parameters.Add(new SqlParameter("@DiagonizeDate", DiagonizeDate));

                cmd.Parameters.Add(new SqlParameter("@plateletcount", plateletcount));
                cmd.Parameters.Add(new SqlParameter("@uricacid", uricacid));
                cmd.Parameters.Add(new SqlParameter("@gammagt", gammagt));
                cmd.Parameters.Add(new SqlParameter("@tsh", tsh));
                cmd.Parameters.Add(new SqlParameter("@psa", psa));
                cmd.Parameters.Add(new SqlParameter("@Vertigo", Vertigo));
                cmd.Parameters.Add(new SqlParameter("@PotentialHydrogen", PotentialHydrogen));
                cmd.Parameters.Add(new SqlParameter("@Hemoglobin_A1c_HbA1c", Hemoglobin_A1c_HbA1c));
                cmd.Parameters.Add(new SqlParameter("@HBSAg", HBsAg));
                cmd.Parameters.Add(new SqlParameter("@HIV", HIV));
                cmd.Parameters.Add(new SqlParameter("@T3", T3));
                cmd.Parameters.Add(new SqlParameter("@T4", T4));
                cmd.Parameters.Add(new SqlParameter("@UrineLead", UrineLead));   // NEW
                cmd.Parameters.Add(new SqlParameter("@pBloodLead", pBloodLead)); // NEW
                // New fields
                cmd.Parameters.Add(new SqlParameter("@Hepatitis_A", Hepatitis_A));
                cmd.Parameters.Add(new SqlParameter("@Hepatitis_B", Hepatitis_B));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Consistency", BacFaeces_Consistency));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Mucus", BacFaeces_Mucus));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Leucocytes", BacFaeces_Leucocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Erythrocytes", BacFaeces_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Parasites", BacFaeces_Parasites));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Shigella", BacFaeces_Shigella));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Campylobacter", BacFaeces_Campylobacter));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Aeromonas", BacFaeces_Aeromonas));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Appearance", BacUrine_Appearance));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_PusCells", BacUrine_PusCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Erythrocytes", BacUrine_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Bacteria", BacUrine_Bacteria));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_YeastCells", BacUrine_YeastCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Culture", BacUrine_Culture));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_CultureSensitivity", BacUrine_CultureSensitivity));
                cmd.Parameters.Add(new SqlParameter("@Stool_Colour", Stool_Colour));
                cmd.Parameters.Add(new SqlParameter("@Stool_FormConsistency", Stool_FormConsistency));
                cmd.Parameters.Add(new SqlParameter("@Stool_VisibleBlood", Stool_VisibleBlood));
                cmd.Parameters.Add(new SqlParameter("@Stool_OccultBlood", Stool_OccultBlood));
                cmd.Parameters.Add(new SqlParameter("@Stool_Reaction", Stool_Reaction));
                cmd.Parameters.Add(new SqlParameter("@Stool_ReducingSubstances", Stool_ReducingSubstances));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Specimen", BacDysentery_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Consistency", BacDysentery_Consistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Mucus", BacDysentery_Mucus ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Culture", BacDysentery_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_GramStain", BacDysentery_GramStain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_BiochemicalId", BacDysentery_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_AntibioticSusceptibility", BacDysentery_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_FinalReport", BacDysentery_FinalReport ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Specimen", BioTyphoid_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Culture", BioTyphoid_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_OrganismIsolated", BioTyphoid_OrganismIsolated ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Stain", BioTyphoid_Stain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_BiochemicalId", BioTyphoid_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Serotyping", BioTyphoid_Serotyping ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_AntibioticSusceptibility", BioTyphoid_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_FinalInterpretation", BioTyphoid_FinalInterpretation ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@SerumSodium", SerumSodium));
                cmd.Parameters.Add(new SqlParameter("@SerumPotassium", SerumPotassium));
                cmd.Parameters.Add(new SqlParameter("@SerumChloride", SerumChloride));
                cmd.Parameters.Add(new SqlParameter("@SerumCalcium", SerumCalcium));
                cmd.Parameters.Add(new SqlParameter("@BUN", BUN));
                cmd.Parameters.Add(new SqlParameter("@VitaminD", VitaminD));
                cmd.Parameters.Add(new SqlParameter("@VitaminB12", VitaminB12));

                cmd.Parameters.Add(new SqlParameter("@Task", "InsertPart1"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool MedPersonalDetailsUpdationDA(int id,
          string Ref_No, string Emp_id,
          string Marital_Status, string Cigarettes, string Bp_at_rest, string Weight, string Typhoid_Vaccination,
          string Presenting_Complaints, string AllergicTo, string Defects_Disability, string No_of_Childrens, string Tobacco_snuff,
          string Pulse_rate_at_rest, string Blood_Group, string TT_Injection, string Present_Medications, string Oral_Cavity,
          string Lymph_Nodes, string Diet, string Alcohol, string Height, string BMI,
          string De_Worming, string Obstric_Menstrual_History, string Tuning_Fork_Test, string Pallor, string FATHER_ASTHMA,
          string FATHER_HYPERTENSION, string FATHER_DIABETES, string FATHER_HEART_DISEASE, string FATHER_EPILEPSY, string FATHER_CANCER,
          string FATHER_STROKE, string MOTHER_ASTHMA, string MOTHER_HYPERTENSION, string MOTHER_DIABETES, string MOTHER_HEART_DISEASE,
          string MOTHER_EPILEPSY, string MOTHER_CANCER, string MOTHER_STROKE, string BROTHER_ASTHMA, string BROTHER_HYPERTENSION,
          string BROTHER_DIABETES, string BROTHER_HEART_DISEASE, string BROTHER_EPILEPSY, string BROTHER_CANCER, string BROTHER_STROKE,
          string SISTER_ASTHMA, string SISTER_HYPERTENSION, string SISTER_DIABETES, string SISTER_HEART_DISEASE, string SISTER_EPILEPSY,
          string SISTER_CANCER, string SISTER_STROKE, string Heamogram, string Total_WBC, string VDRL,
          string Salmonella_typhi_O, string Salmonella_typhi_H, string Salmonella_typhi_AH, string Salmonella_typhi_BH, string Neutrophils,
          string Lymphocytes, string Eosinophils, string Basiphil, string Monocytes, string Red_Blood_Cells,
          string P_C_V, string M_C_V, string M_C_H, string M_C_H_C, string E_S_R_1hour,
          string BLOOD_SUGAR_RANDOM, string BLOOD_SUGAR_FASTING, string SerumCreatinine, string Urea, string TOTAL_CHOLESTROL,
          string HDL_CHOLESTROL, string VLDL, string LDH, string TRIGLYCERIDERS, string LDL_CHOLESTROL, string CHOLESTROL_RATIO,
          string S_BILIRUBIN, string SGPT, string TOTAL_PROTEIN, string GLOBULIN, string SGOT,
          string SAP, string LFT_ALBUMIN, string AG_RATIO, string Colour, string Appearance,
          string Reaction, string ALBUMIN, string SUGAR, string Micro_PUS_Cell, string Micro_EPITHELIAL_CELLS,
          string Micro_RBC_CAST, string Micro_CRYSTALS, string Micro_OTHERS, string Stool_PUS_CELL, string Stool_RBCS,
          string Stool_MUCUS, string Stool_TROPHOZOITES, string Stool_OVA, string Stool_CYST, string Stool_MICRO_ORGANISM,
          string Stool_Others, string Stool_CULTURE_and_SENSITIVITY, string RESPIRATORY_SYSTEM, string CARDIO_VASCULAR_SYSTEM, string CENTRAL_NERVOUS_SYSTEM,
          string ABDOMEN, string SKIN, string ECG, string PFT, string AUDIO,
          string X_RAY, bool Refer_To_Eye_pecialist_of_DV_Correction, bool Decrease_Stress_With_Relaxation_Excercise, bool Avoid_Spicy_Oliy_Foods, bool Drink_Plenty_Of_Fluids,
          bool Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol, bool Maintain_Healthy_Weight, bool Eat_Nutritious_And_Balanced_Diet, bool Advice_Specialist_Opinion, bool DIETARYADVICE, string RIGHT_dv, string RIGHT_NV,
          string RIGHT_COLOUR_VISION, string RIGHT_CORRECTION, string LEFT_dv, string LEFT_NV, string LEFT_COLOUR_VISION,
          string LEFT_CORRECTION, string IMPRESSION_RECOMMENDATION, string COLOUR_VISION, string TYPE1, string TYPE2,
          string ACTIVITY1, string ACTIVITY2, string TOTAL_KCALS1, string TOTAL_KCALS2, bool Heamogramnormal,
          bool Heamogramempty, bool LipidEmpty, bool LipidNormal, bool LFTEmpty, bool LipidOverallEmpty,
          bool UrineNormal, bool UrineEmpty, bool FamilyHistory, string ScoreCard, string ScorePFT,
          string ScoreChronic, string ScoreExc, string ScoreEcg, string ScoreFamHis, string ScoreAduio,
          string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate, string plateletcount, string uricacid, string gammagt, string tsh, string psa, string Vertigo, string PotentialHydrogen, string Hemoglobin_A1c_HbA1c, string HBsAg, string HIV, string T3, string T4,
          string UrineLead, string pBloodLead,
          string Hepatitis_A, string Hepatitis_B,
          string BacFaeces_Consistency, string BacFaeces_Mucus, string BacFaeces_Leucocytes, string BacFaeces_Erythrocytes,
          string BacFaeces_Parasites, string BacFaeces_Shigella, string BacFaeces_Campylobacter, string BacFaeces_Aeromonas,
          string BacUrine_Appearance, string BacUrine_PusCells, string BacUrine_Erythrocytes, string BacUrine_Bacteria,
          string BacUrine_YeastCells, string BacUrine_Culture, string BacUrine_CultureSensitivity,
          string Stool_Colour, string Stool_FormConsistency, string Stool_VisibleBlood, string Stool_OccultBlood, string Stool_Reaction, string Stool_ReducingSubstances,
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "",
          string SerumSodium = "", string SerumPotassium = "", string SerumChloride = "", string SerumCalcium = "", string BUN = "", string VitaminD = "", string VitaminB12 = "")
        {
            try
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Ref_No", Ref_No));
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@Marital_Status", Marital_Status));
                cmd.Parameters.Add(new SqlParameter("@Cigarettes", Cigarettes));
                cmd.Parameters.Add(new SqlParameter("@Bp_at_rest", Bp_at_rest));
                cmd.Parameters.Add(new SqlParameter("@Weight", Weight));
                cmd.Parameters.Add(new SqlParameter("@Typhoid_Vaccination", Typhoid_Vaccination));
                cmd.Parameters.Add(new SqlParameter("@Presenting_Complaints", Presenting_Complaints));
                cmd.Parameters.Add(new SqlParameter("@AllergicTo", AllergicTo));
                cmd.Parameters.Add(new SqlParameter("@Defects_Disability", Defects_Disability));
                cmd.Parameters.Add(new SqlParameter("@No_of_Childrens", No_of_Childrens));
                cmd.Parameters.Add(new SqlParameter("@Tobacco_snuff", Tobacco_snuff));
                cmd.Parameters.Add(new SqlParameter("@Pulse_rate_at_rest", Pulse_rate_at_rest));
                cmd.Parameters.Add(new SqlParameter("@Blood_Group", Blood_Group));
                cmd.Parameters.Add(new SqlParameter("@TT_Injection", TT_Injection));
                cmd.Parameters.Add(new SqlParameter("@Present_Medications", Present_Medications));
                cmd.Parameters.Add(new SqlParameter("@Oral_Cavity", Oral_Cavity));
                cmd.Parameters.Add(new SqlParameter("@Lymph_Nodes", Lymph_Nodes));
                cmd.Parameters.Add(new SqlParameter("@Diet", Diet));
                cmd.Parameters.Add(new SqlParameter("@Alcohol", Alcohol));
                cmd.Parameters.Add(new SqlParameter("@Height", Height));
                cmd.Parameters.Add(new SqlParameter("@BMI", BMI));
                cmd.Parameters.Add(new SqlParameter("@De_Worming", De_Worming));
                cmd.Parameters.Add(new SqlParameter("@Obstric_Menstrual_History", Obstric_Menstrual_History));
                cmd.Parameters.Add(new SqlParameter("@Tuning_Fork_Test", Tuning_Fork_Test));
                cmd.Parameters.Add(new SqlParameter("@Pallor", Pallor));
                cmd.Parameters.Add(new SqlParameter("@FATHER_ASTHMA", FATHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@FATHER_HYPERTENSION", FATHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@FATHER_DIABETES", FATHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@FATHER_HEART_DISEASE", FATHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@FATHER_EPILEPSY", FATHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@FATHER_CANCER", FATHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@FATHER_STROKE", FATHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_ASTHMA", MOTHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_HYPERTENSION", MOTHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_DIABETES", MOTHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_HEART_DISEASE", MOTHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_EPILEPSY", MOTHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_CANCER", MOTHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@MOTHER_STROKE", MOTHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_ASTHMA", BROTHER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_HYPERTENSION", BROTHER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_DIABETES", BROTHER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_HEART_DISEASE", BROTHER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_EPILEPSY", BROTHER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_CANCER", BROTHER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@BROTHER_STROKE", BROTHER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@SISTER_ASTHMA", SISTER_ASTHMA));
                cmd.Parameters.Add(new SqlParameter("@SISTER_HYPERTENSION", SISTER_HYPERTENSION));
                cmd.Parameters.Add(new SqlParameter("@SISTER_DIABETES", SISTER_DIABETES));
                cmd.Parameters.Add(new SqlParameter("@SISTER_HEART_DISEASE", SISTER_HEART_DISEASE));
                cmd.Parameters.Add(new SqlParameter("@SISTER_EPILEPSY", SISTER_EPILEPSY));
                cmd.Parameters.Add(new SqlParameter("@SISTER_CANCER", SISTER_CANCER));
                cmd.Parameters.Add(new SqlParameter("@SISTER_STROKE", SISTER_STROKE));
                cmd.Parameters.Add(new SqlParameter("@Heamogram", Heamogram));
                cmd.Parameters.Add(new SqlParameter("@Total_WBC", Total_WBC));
                cmd.Parameters.Add(new SqlParameter("@VDRL", VDRL));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_O", Salmonella_typhi_O));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_H", Salmonella_typhi_H));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_AH", Salmonella_typhi_AH));
                cmd.Parameters.Add(new SqlParameter("@Salmonella_typhi_BH", Salmonella_typhi_BH));
                cmd.Parameters.Add(new SqlParameter("@Neutrophils", Neutrophils));
                cmd.Parameters.Add(new SqlParameter("@Lymphocytes", Lymphocytes));
                cmd.Parameters.Add(new SqlParameter("@Eosinophils", Eosinophils));
                cmd.Parameters.Add(new SqlParameter("@Basiphil", Basiphil));
                cmd.Parameters.Add(new SqlParameter("@Monocytes", Monocytes));
                cmd.Parameters.Add(new SqlParameter("@Red_Blood_Cells", Red_Blood_Cells));
                cmd.Parameters.Add(new SqlParameter("@P_C_V", P_C_V));
                cmd.Parameters.Add(new SqlParameter("@M_C_V", M_C_V));
                cmd.Parameters.Add(new SqlParameter("@M_C_H", M_C_H));
                cmd.Parameters.Add(new SqlParameter("@M_C_H_C", M_C_H_C));
                cmd.Parameters.Add(new SqlParameter("@E_S_R_1hour", E_S_R_1hour));
                cmd.Parameters.Add(new SqlParameter("@BLOOD_SUGAR_RANDOM", BLOOD_SUGAR_RANDOM));
                cmd.Parameters.Add(new SqlParameter("@SerumCreatinine", SerumCreatinine));
                cmd.Parameters.Add(new SqlParameter("@Urea", Urea));
                cmd.Parameters.Add(new SqlParameter("@BLOOD_SUGAR_FASTING", BLOOD_SUGAR_FASTING));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_CHOLESTROL", TOTAL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@HDL_CHOLESTROL", HDL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@VLDL", VLDL));
                cmd.Parameters.Add(new SqlParameter("@LDH", LDH));
                cmd.Parameters.Add(new SqlParameter("@TRIGLYCERIDERS", TRIGLYCERIDERS));
                cmd.Parameters.Add(new SqlParameter("@LDL_CHOLESTROL", LDL_CHOLESTROL));
                cmd.Parameters.Add(new SqlParameter("@CHOLESTROL_RATIO", CHOLESTROL_RATIO));
                cmd.Parameters.Add(new SqlParameter("@S_BILIRUBIN", S_BILIRUBIN));
                cmd.Parameters.Add(new SqlParameter("@SGPT", SGPT));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_PROTEIN", TOTAL_PROTEIN));
                cmd.Parameters.Add(new SqlParameter("@GLOBULIN", GLOBULIN));
                cmd.Parameters.Add(new SqlParameter("@SGOT", SGOT));
                cmd.Parameters.Add(new SqlParameter("@SAP", SAP));
                cmd.Parameters.Add(new SqlParameter("@LFT_ALBUMIN", LFT_ALBUMIN));
                cmd.Parameters.Add(new SqlParameter("@AG_RATIO", AG_RATIO));
                cmd.Parameters.Add(new SqlParameter("@Colour", Colour));
                cmd.Parameters.Add(new SqlParameter("@Appearance", Appearance));
                cmd.Parameters.Add(new SqlParameter("@Reaction", Reaction));
                cmd.Parameters.Add(new SqlParameter("@ALBUMIN", ALBUMIN));
                cmd.Parameters.Add(new SqlParameter("@SUGAR", SUGAR));
                cmd.Parameters.Add(new SqlParameter("@Micro_PUS_Cell", Micro_PUS_Cell));
                cmd.Parameters.Add(new SqlParameter("@Micro_EPITHELIAL_CELLS", Micro_EPITHELIAL_CELLS));
                cmd.Parameters.Add(new SqlParameter("@Micro_RBC_CAST", Micro_RBC_CAST));
                cmd.Parameters.Add(new SqlParameter("@Micro_CRYSTALS", Micro_CRYSTALS));
                cmd.Parameters.Add(new SqlParameter("@Micro_OTHERS", Micro_OTHERS));
                cmd.Parameters.Add(new SqlParameter("@Stool_PUS_CELL", Stool_PUS_CELL));
                cmd.Parameters.Add(new SqlParameter("@Stool_RBCS", Stool_RBCS));
                cmd.Parameters.Add(new SqlParameter("@Stool_MUCUS", Stool_MUCUS));
                cmd.Parameters.Add(new SqlParameter("@Stool_TROPHOZOITES", Stool_TROPHOZOITES));
                cmd.Parameters.Add(new SqlParameter("@Stool_OVA", Stool_OVA));
                cmd.Parameters.Add(new SqlParameter("@Stool_CYST", Stool_CYST));
                cmd.Parameters.Add(new SqlParameter("@Stool_MICRO_ORGANISM", Stool_MICRO_ORGANISM));
                cmd.Parameters.Add(new SqlParameter("@Stool_Others", Stool_Others));
                cmd.Parameters.Add(new SqlParameter("@Stool_CULTURE_and_SENSITIVITY", Stool_CULTURE_and_SENSITIVITY));
                cmd.Parameters.Add(new SqlParameter("@RESPIRATORY_SYSTEM", RESPIRATORY_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@CARDIO_VASCULAR_SYSTEM", CARDIO_VASCULAR_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@CENTRAL_NERVOUS_SYSTEM", CENTRAL_NERVOUS_SYSTEM));
                cmd.Parameters.Add(new SqlParameter("@ABDOMEN", ABDOMEN));
                cmd.Parameters.Add(new SqlParameter("@SKIN", SKIN));
                cmd.Parameters.Add(new SqlParameter("@ECG", ECG));
                cmd.Parameters.Add(new SqlParameter("@PFT", PFT));
                cmd.Parameters.Add(new SqlParameter("@AUDIO", AUDIO));
                cmd.Parameters.Add(new SqlParameter("@XRAY", X_RAY));
                cmd.Parameters.Add(new SqlParameter("@Refer_To_Eye_pecialist_of_DV_Correction", Refer_To_Eye_pecialist_of_DV_Correction));
                cmd.Parameters.Add(new SqlParameter("@Decrease_Stress_With_Relaxation_Excercise", Decrease_Stress_With_Relaxation_Excercise));
                cmd.Parameters.Add(new SqlParameter("@Avoid_Spicy_Oliy_Foods", Avoid_Spicy_Oliy_Foods));
                cmd.Parameters.Add(new SqlParameter("@Drink_Plenty_Of_Fluids", Drink_Plenty_Of_Fluids));
                cmd.Parameters.Add(new SqlParameter("@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol", Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol));
                cmd.Parameters.Add(new SqlParameter("@Maintain_Healthy_Weight", Maintain_Healthy_Weight));
                cmd.Parameters.Add(new SqlParameter("@Eat_Nutritious_And_Balanced_Diet", Eat_Nutritious_And_Balanced_Diet));
                cmd.Parameters.Add(new SqlParameter("@Advice_Specialist_Opinion", Advice_Specialist_Opinion));
                cmd.Parameters.Add(new SqlParameter("@DIETARYADVICE", DIETARYADVICE));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_dv", RIGHT_dv));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_NV", RIGHT_NV));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_COLOUR_VISION", RIGHT_COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@RIGHT_CORRECTION", RIGHT_CORRECTION));
                cmd.Parameters.Add(new SqlParameter("@LEFT_dv", LEFT_dv));
                cmd.Parameters.Add(new SqlParameter("@LEFT_NV", LEFT_NV));
                cmd.Parameters.Add(new SqlParameter("@LEFT_COLOUR_VISION", LEFT_COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@LEFT_CORRECTION", LEFT_CORRECTION));
                cmd.Parameters.Add(new SqlParameter("@IMPRESSIONRECOMMENDATION", IMPRESSION_RECOMMENDATION));
                cmd.Parameters.Add(new SqlParameter("@COLOUR_VISION", COLOUR_VISION));
                cmd.Parameters.Add(new SqlParameter("@TYPE1", TYPE1));
                cmd.Parameters.Add(new SqlParameter("@TYPE2", TYPE2));
                cmd.Parameters.Add(new SqlParameter("@ACTIVITY1", ACTIVITY1));
                cmd.Parameters.Add(new SqlParameter("@ACTIVITY2", ACTIVITY2));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_KCALS1", TOTAL_KCALS1));
                cmd.Parameters.Add(new SqlParameter("@TOTAL_KCALS2", TOTAL_KCALS2));
                cmd.Parameters.Add(new SqlParameter("@Heamogramnormal", Heamogramnormal));
                cmd.Parameters.Add(new SqlParameter("@Heamogramempty", Heamogramempty));
                cmd.Parameters.Add(new SqlParameter("@LipidEmpty", LipidEmpty));
                cmd.Parameters.Add(new SqlParameter("@LipidNormal", LipidNormal));
                cmd.Parameters.Add(new SqlParameter("@LFTEmpty", LFTEmpty));
                cmd.Parameters.Add(new SqlParameter("@LipidOverallEmpty", LipidOverallEmpty));
                cmd.Parameters.Add(new SqlParameter("@UrineNormal", UrineNormal));
                cmd.Parameters.Add(new SqlParameter("@UrineEmpty", UrineEmpty));
                cmd.Parameters.Add(new SqlParameter("@FamilyHistory", FamilyHistory));

                cmd.Parameters.Add(new SqlParameter("@ScoreCard", ScoreCard));
                cmd.Parameters.Add(new SqlParameter("@ScorePFT", ScorePFT));
                cmd.Parameters.Add(new SqlParameter("@ScoreChronic", ScoreChronic));
                cmd.Parameters.Add(new SqlParameter("@ScoreExc", ScoreExc));
                cmd.Parameters.Add(new SqlParameter("@ScoreEcg", ScoreEcg));
                cmd.Parameters.Add(new SqlParameter("@ScoreFamHis", ScoreFamHis));
                cmd.Parameters.Add(new SqlParameter("@ScoreAduio", ScoreAduio));

                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@Year", dtyear));
                cmd.Parameters.Add(new SqlParameter("@HtUnit", HtUnit));
                cmd.Parameters.Add(new SqlParameter("@DiagonizeDate", DiagonizeDate));

                cmd.Parameters.Add(new SqlParameter("@plateletcount", plateletcount));
                cmd.Parameters.Add(new SqlParameter("@uricacid", uricacid));
                cmd.Parameters.Add(new SqlParameter("@gammagt", gammagt));
                cmd.Parameters.Add(new SqlParameter("@tsh", tsh));
                cmd.Parameters.Add(new SqlParameter("@psa", psa));
                cmd.Parameters.Add(new SqlParameter("@Vertigo", Vertigo));
                cmd.Parameters.Add(new SqlParameter("@PotentialHydrogen", PotentialHydrogen));
                cmd.Parameters.Add(new SqlParameter("@Hemoglobin_A1c_HbA1c", Hemoglobin_A1c_HbA1c));
                cmd.Parameters.Add(new SqlParameter("@HBSAg", HBsAg));
                cmd.Parameters.Add(new SqlParameter("@HIV", HIV));
                cmd.Parameters.Add(new SqlParameter("@T3", T3));
                cmd.Parameters.Add(new SqlParameter("@T4", T4));
                cmd.Parameters.Add(new SqlParameter("@UrineLead", UrineLead));   // NEW
                cmd.Parameters.Add(new SqlParameter("@pBloodLead", pBloodLead)); // NEW
                // New fields
                cmd.Parameters.Add(new SqlParameter("@Hepatitis_A", Hepatitis_A));
                cmd.Parameters.Add(new SqlParameter("@Hepatitis_B", Hepatitis_B));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Consistency", BacFaeces_Consistency));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Mucus", BacFaeces_Mucus));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Leucocytes", BacFaeces_Leucocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Erythrocytes", BacFaeces_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Parasites", BacFaeces_Parasites));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Shigella", BacFaeces_Shigella));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Campylobacter", BacFaeces_Campylobacter));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Aeromonas", BacFaeces_Aeromonas));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Appearance", BacUrine_Appearance));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_PusCells", BacUrine_PusCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Erythrocytes", BacUrine_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Bacteria", BacUrine_Bacteria));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_YeastCells", BacUrine_YeastCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Culture", BacUrine_Culture));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_CultureSensitivity", BacUrine_CultureSensitivity));
                cmd.Parameters.Add(new SqlParameter("@Stool_Colour", Stool_Colour));
                cmd.Parameters.Add(new SqlParameter("@Stool_FormConsistency", Stool_FormConsistency));
                cmd.Parameters.Add(new SqlParameter("@Stool_VisibleBlood", Stool_VisibleBlood));
                cmd.Parameters.Add(new SqlParameter("@Stool_OccultBlood", Stool_OccultBlood));
                cmd.Parameters.Add(new SqlParameter("@Stool_Reaction", Stool_Reaction));
                cmd.Parameters.Add(new SqlParameter("@Stool_ReducingSubstances", Stool_ReducingSubstances));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Specimen", BacDysentery_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Consistency", BacDysentery_Consistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Mucus", BacDysentery_Mucus ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Culture", BacDysentery_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_GramStain", BacDysentery_GramStain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_BiochemicalId", BacDysentery_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_AntibioticSusceptibility", BacDysentery_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_FinalReport", BacDysentery_FinalReport ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Specimen", BioTyphoid_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Culture", BioTyphoid_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_OrganismIsolated", BioTyphoid_OrganismIsolated ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Stain", BioTyphoid_Stain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_BiochemicalId", BioTyphoid_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Serotyping", BioTyphoid_Serotyping ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_AntibioticSusceptibility", BioTyphoid_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_FinalInterpretation", BioTyphoid_FinalInterpretation ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@SerumSodium", SerumSodium));
                cmd.Parameters.Add(new SqlParameter("@SerumPotassium", SerumPotassium));
                cmd.Parameters.Add(new SqlParameter("@SerumChloride", SerumChloride));
                cmd.Parameters.Add(new SqlParameter("@SerumCalcium", SerumCalcium));
                cmd.Parameters.Add(new SqlParameter("@BUN", BUN));
                cmd.Parameters.Add(new SqlParameter("@VitaminD", VitaminD));
                cmd.Parameters.Add(new SqlParameter("@VitaminB12", VitaminB12));

                cmd.Parameters.Add(new SqlParameter("@Task", "UpdatePart1"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool MedPersonalDetailsPart2InsertionDA(
          string Ref_No, string Emp_id, string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate,
          string BacFaeces_Consistency = "", string BacFaeces_Mucus = "", string BacFaeces_Leucocytes = "", string BacFaeces_Erythrocytes = "", string BacFaeces_Parasites = "", string BacFaeces_Shigella = "", string BacFaeces_Campylobacter = "", string BacFaeces_Aeromonas = "",
          string BacUrine_Appearance = "", string BacUrine_PusCells = "", string BacUrine_Erythrocytes = "", string BacUrine_Bacteria = "", string BacUrine_YeastCells = "", string BacUrine_Culture = "", string BacUrine_CultureSensitivity = "",
          string Stool_Colour = "", string Stool_FormConsistency = "", string Stool_VisibleBlood = "", string Stool_OccultBlood = "", string Stool_Reaction = "", string Stool_ReducingSubstances = "",
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "",
          string SerumSodium = "", string SerumPotassium = "", string SerumChloride = "", string SerumCalcium = "")
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Ref_No", Ref_No));
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@Year", dtyear));
                cmd.Parameters.Add(new SqlParameter("@HtUnit", HtUnit));
                cmd.Parameters.Add(new SqlParameter("@DiagonizeDate", DiagonizeDate));
                cmd.Parameters.Add(new SqlParameter("@StaffId", Properties.Settings.Default.SId));

                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Consistency", BacFaeces_Consistency));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Mucus", BacFaeces_Mucus));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Leucocytes", BacFaeces_Leucocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Erythrocytes", BacFaeces_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Parasites", BacFaeces_Parasites));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Shigella", BacFaeces_Shigella));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Campylobacter", BacFaeces_Campylobacter));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Aeromonas", BacFaeces_Aeromonas));

                cmd.Parameters.Add(new SqlParameter("@BacUrine_Appearance", BacUrine_Appearance));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_PusCells", BacUrine_PusCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Erythrocytes", BacUrine_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Bacteria", BacUrine_Bacteria));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_YeastCells", BacUrine_YeastCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Culture", BacUrine_Culture));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_CultureSensitivity", BacUrine_CultureSensitivity));

                cmd.Parameters.Add(new SqlParameter("@Stool_Colour", Stool_Colour ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_FormConsistency", Stool_FormConsistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_VisibleBlood", Stool_VisibleBlood ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_OccultBlood", Stool_OccultBlood ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_Reaction", Stool_Reaction ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_ReducingSubstances", Stool_ReducingSubstances ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Specimen", BacDysentery_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Consistency", BacDysentery_Consistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Mucus", BacDysentery_Mucus ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Culture", BacDysentery_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_GramStain", BacDysentery_GramStain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_BiochemicalId", BacDysentery_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_AntibioticSusceptibility", BacDysentery_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_FinalReport", BacDysentery_FinalReport ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Specimen", BioTyphoid_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Culture", BioTyphoid_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_OrganismIsolated", BioTyphoid_OrganismIsolated ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Stain", BioTyphoid_Stain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_BiochemicalId", BioTyphoid_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Serotyping", BioTyphoid_Serotyping ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_AntibioticSusceptibility", BioTyphoid_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_FinalInterpretation", BioTyphoid_FinalInterpretation ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@Task", "InsertPart2"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool MedPersonalDetailsPart2UpdationDA(
          int id, string Ref_No, string Emp_id, string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate,
          string BacFaeces_Consistency = "", string BacFaeces_Mucus = "", string BacFaeces_Leucocytes = "", string BacFaeces_Erythrocytes = "", string BacFaeces_Parasites = "", string BacFaeces_Shigella = "", string BacFaeces_Campylobacter = "", string BacFaeces_Aeromonas = "",
          string BacUrine_Appearance = "", string BacUrine_PusCells = "", string BacUrine_Erythrocytes = "", string BacUrine_Bacteria = "", string BacUrine_YeastCells = "", string BacUrine_Culture = "", string BacUrine_CultureSensitivity = "",
          string Stool_Colour = "", string Stool_FormConsistency = "", string Stool_VisibleBlood = "", string Stool_OccultBlood = "", string Stool_Reaction = "", string Stool_ReducingSubstances = "",
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "",
          string SerumSodium = "", string SerumPotassium = "", string SerumChloride = "", string SerumCalcium = "")
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Ref_No", Ref_No));
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", Emp_id));
                cmd.Parameters.Add(new SqlParameter("@CompanyName", CompanyName));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", CompanyCode));
                cmd.Parameters.Add(new SqlParameter("@Year", dtyear));
                cmd.Parameters.Add(new SqlParameter("@HtUnit", HtUnit));
                cmd.Parameters.Add(new SqlParameter("@DiagonizeDate", DiagonizeDate));
                cmd.Parameters.Add(new SqlParameter("@StaffId", Properties.Settings.Default.SId));

                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Consistency", BacFaeces_Consistency));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Mucus", BacFaeces_Mucus));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Leucocytes", BacFaeces_Leucocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Erythrocytes", BacFaeces_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Parasites", BacFaeces_Parasites));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Shigella", BacFaeces_Shigella));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Campylobacter", BacFaeces_Campylobacter));
                cmd.Parameters.Add(new SqlParameter("@BacFaeces_Aeromonas", BacFaeces_Aeromonas));

                cmd.Parameters.Add(new SqlParameter("@BacUrine_Appearance", BacUrine_Appearance));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_PusCells", BacUrine_PusCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Erythrocytes", BacUrine_Erythrocytes));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Bacteria", BacUrine_Bacteria));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_YeastCells", BacUrine_YeastCells));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_Culture", BacUrine_Culture));
                cmd.Parameters.Add(new SqlParameter("@BacUrine_CultureSensitivity", BacUrine_CultureSensitivity));

                cmd.Parameters.Add(new SqlParameter("@Stool_Colour", Stool_Colour ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_FormConsistency", Stool_FormConsistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_VisibleBlood", Stool_VisibleBlood ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_OccultBlood", Stool_OccultBlood ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_Reaction", Stool_Reaction ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@Stool_ReducingSubstances", Stool_ReducingSubstances ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Specimen", BacDysentery_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Consistency", BacDysentery_Consistency ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Mucus", BacDysentery_Mucus ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_Culture", BacDysentery_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_GramStain", BacDysentery_GramStain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_BiochemicalId", BacDysentery_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_AntibioticSusceptibility", BacDysentery_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BacDysentery_FinalReport", BacDysentery_FinalReport ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Specimen", BioTyphoid_Specimen ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Culture", BioTyphoid_Culture ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_OrganismIsolated", BioTyphoid_OrganismIsolated ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Stain", BioTyphoid_Stain ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_BiochemicalId", BioTyphoid_BiochemicalId ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_Serotyping", BioTyphoid_Serotyping ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_AntibioticSusceptibility", BioTyphoid_AntibioticSusceptibility ?? (object)DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@BioTyphoid_FinalInterpretation", BioTyphoid_FinalInterpretation ?? (object)DBNull.Value));

                cmd.Parameters.Add(new SqlParameter("@id", id));
                cmd.Parameters.Add(new SqlParameter("@Task", "UpdatePart2"));
                if (Conn.State == ConnectionState.Closed)
                {
                    Conn.Open();
                }
                cmd.ExecuteNonQuery();
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable GetDetails(string emp_ID, string ref_NO, string Task, DateTime dtyear, string compcode)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Emp_Id", emp_ID));
                cmd.Parameters.Add(new SqlParameter("@Ref_No", ref_NO));
                cmd.Parameters.Add(new SqlParameter("@Year", dtyear));
                cmd.Parameters.Add(new SqlParameter("@CompanyCode", compcode));
                cmd.Parameters.Add(new SqlParameter("@Task", Task));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);

            }
            catch (Exception ex)
            {
                new DataTable();
            }
            return dt;
        }

        public DataTable GetExportDetails(string Task)
        {
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddUpdateGetPersonal_SP";
                cmd.Connection = Conn;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@Task", Task));
                sda.SelectCommand = cmd;
                dt = new DataTable();
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                new DataTable();
            }
            return dt;
        }
    }
}
