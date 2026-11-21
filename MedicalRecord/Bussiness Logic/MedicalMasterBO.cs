using System;
using System.Data;
using MedicalRecord.Data_Access;
namespace MedicalRecord.Bussiness_Logic
{
    class MedicalMasterBO
    {
        MedicalMasterDA objDA = new MedicalMasterDA();
        public DataSet GetEmployeeDetailsBO(string ref_no, int mon, int yr, string compcode)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objDA.GetEmployeeDetailsDA(ref_no, mon, yr, compcode);
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public DataSet GetEmployeeDetailsByIdBO(string Emp_Id, int mon, int yr, string compcode)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objDA.GetEmployeeDetailsByIdDA(Emp_Id, mon, yr, compcode);
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        public bool MedPersonalDetailsInsertionBO(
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
            string ScoreChronic, string ScoreExc, string ScoreEcg, string ScoreFamHis, string ScoreAduio, string CompanyName, string CompanyCode, DateTime dtyr, string HtUnit, DateTime DiagonizeDate, string plateletcount, string uricacid, string gammagt, string tsh, string psa, string Vertigo, string PotentialHydrogen, string Hemoglobin_A1c_HbA1c, string HBsAg, string HIV, string T3, string T4,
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
                objDA.MedPersonalDetailsInsertionDA(Ref_No, Emp_id,
             Marital_Status, Cigarettes, Bp_at_rest, Weight, Typhoid_Vaccination,
             Presenting_Complaints, AllergicTo, Defects_Disability, No_of_Childrens, Tobacco_snuff,
             Pulse_rate_at_rest, Blood_Group, TT_Injection, Present_Medications, Oral_Cavity,
             Lymph_Nodes, Diet, Alcohol, Height, BMI,
             De_Worming, Obstric_Menstrual_History, Tuning_Fork_Test, Pallor, FATHER_ASTHMA,
             FATHER_HYPERTENSION, FATHER_DIABETES, FATHER_HEART_DISEASE, FATHER_EPILEPSY, FATHER_CANCER,
             FATHER_STROKE, MOTHER_ASTHMA, MOTHER_HYPERTENSION, MOTHER_DIABETES, MOTHER_HEART_DISEASE,
             MOTHER_EPILEPSY, MOTHER_CANCER, MOTHER_STROKE, BROTHER_ASTHMA, BROTHER_HYPERTENSION,
             BROTHER_DIABETES, BROTHER_HEART_DISEASE, BROTHER_EPILEPSY, BROTHER_CANCER, BROTHER_STROKE,
             SISTER_ASTHMA, SISTER_HYPERTENSION, SISTER_DIABETES, SISTER_HEART_DISEASE, SISTER_EPILEPSY,
             SISTER_CANCER, SISTER_STROKE, Heamogram, Total_WBC, VDRL,
             Salmonella_typhi_O, Salmonella_typhi_H, Salmonella_typhi_AH, Salmonella_typhi_BH, Neutrophils,
             Lymphocytes, Eosinophils, Basiphil, Monocytes, Red_Blood_Cells,
             P_C_V, M_C_V, M_C_H, M_C_H_C, E_S_R_1hour,
             BLOOD_SUGAR_RANDOM, BLOOD_SUGAR_FASTING, SerumCreatinine, Urea, TOTAL_CHOLESTROL,
             HDL_CHOLESTROL, VLDL, LDH, TRIGLYCERIDERS, LDL_CHOLESTROL, CHOLESTROL_RATIO,
             S_BILIRUBIN, SGPT, TOTAL_PROTEIN, GLOBULIN, SGOT,
             SAP, LFT_ALBUMIN, AG_RATIO, Colour, Appearance,
             Reaction, ALBUMIN, SUGAR, Micro_PUS_Cell, Micro_EPITHELIAL_CELLS,
             Micro_RBC_CAST, Micro_CRYSTALS, Micro_OTHERS, Stool_PUS_CELL, Stool_RBCS,
             Stool_MUCUS, Stool_TROPHOZOITES, Stool_OVA, Stool_CYST, Stool_MICRO_ORGANISM,
             Stool_Others, Stool_CULTURE_and_SENSITIVITY, RESPIRATORY_SYSTEM, CARDIO_VASCULAR_SYSTEM, CENTRAL_NERVOUS_SYSTEM,
             ABDOMEN, SKIN, ECG, PFT, AUDIO,
             X_RAY, Refer_To_Eye_pecialist_of_DV_Correction, Decrease_Stress_With_Relaxation_Excercise, Avoid_Spicy_Oliy_Foods, Drink_Plenty_Of_Fluids,
             Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol, Maintain_Healthy_Weight, Eat_Nutritious_And_Balanced_Diet, Advice_Specialist_Opinion, DIETARYADVICE, RIGHT_dv, RIGHT_NV,
             RIGHT_COLOUR_VISION, RIGHT_CORRECTION, LEFT_dv, LEFT_NV, LEFT_COLOUR_VISION,
             LEFT_CORRECTION, IMPRESSION_RECOMMENDATION, COLOUR_VISION, TYPE1, TYPE2,
             ACTIVITY1, ACTIVITY2, TOTAL_KCALS1, TOTAL_KCALS2, Heamogramnormal,
             Heamogramempty, LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty,
            UrineNormal, UrineEmpty, FamilyHistory, ScoreCard, ScorePFT,
             ScoreChronic, ScoreExc, ScoreEcg, ScoreFamHis, ScoreAduio, CompanyName, CompanyCode, dtyr, HtUnit, DiagonizeDate, plateletcount, uricacid, gammagt, tsh, psa, Vertigo, PotentialHydrogen, Hemoglobin_A1c_HbA1c, HBsAg, HIV, T3, T4, UrineLead, pBloodLead,
             Hepatitis_A, Hepatitis_B,
             BacFaeces_Consistency, BacFaeces_Mucus, BacFaeces_Leucocytes, BacFaeces_Erythrocytes,
             BacFaeces_Parasites, BacFaeces_Shigella, BacFaeces_Campylobacter, BacFaeces_Aeromonas,
             BacUrine_Appearance, BacUrine_PusCells, BacUrine_Erythrocytes, BacUrine_Bacteria,
             BacUrine_YeastCells, BacUrine_Culture, BacUrine_CultureSensitivity,
             Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood, Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances,
             BacDysentery_Specimen, BacDysentery_Consistency, BacDysentery_Mucus, BacDysentery_Culture, BacDysentery_GramStain, BacDysentery_BiochemicalId, BacDysentery_AntibioticSusceptibility, BacDysentery_FinalReport,
             BioTyphoid_Specimen, BioTyphoid_Culture, BioTyphoid_OrganismIsolated, BioTyphoid_Stain, BioTyphoid_BiochemicalId, BioTyphoid_Serotyping, BioTyphoid_AntibioticSusceptibility, BioTyphoid_FinalInterpretation, SerumSodium, SerumPotassium, SerumChloride, SerumCalcium, BUN, VitaminD, VitaminB12);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool MedPersonalDetailsUpdationBO(int id,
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
            string ScoreChronic, string ScoreExc, string ScoreEcg, string ScoreFamHis, string ScoreAduio, string CompanyName, string CompanyCode, DateTime dtyr, string HtUnit, DateTime DiagonizeDate, string plateletcount, string uricacid, string gammagt, string tsh, string psa, string Vertigo, string PotentialHydrogen, string Hemoglobin_A1c_HbA1c, string HBsAg, string HIV, string T3, string T4,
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
                objDA.MedPersonalDetailsUpdationDA(id, Ref_No, Emp_id,
             Marital_Status, Cigarettes, Bp_at_rest, Weight, Typhoid_Vaccination,
             Presenting_Complaints, AllergicTo, Defects_Disability, No_of_Childrens, Tobacco_snuff,
             Pulse_rate_at_rest, Blood_Group, TT_Injection, Present_Medications, Oral_Cavity,
             Lymph_Nodes, Diet, Alcohol, Height, BMI,
             De_Worming, Obstric_Menstrual_History, Tuning_Fork_Test, Pallor, FATHER_ASTHMA,
             FATHER_HYPERTENSION, FATHER_DIABETES, FATHER_HEART_DISEASE, FATHER_EPILEPSY, FATHER_CANCER,
             FATHER_STROKE, MOTHER_ASTHMA, MOTHER_HYPERTENSION, MOTHER_DIABETES, MOTHER_HEART_DISEASE,
             MOTHER_EPILEPSY, MOTHER_CANCER, MOTHER_STROKE, BROTHER_ASTHMA, BROTHER_HYPERTENSION,
             BROTHER_DIABETES, BROTHER_HEART_DISEASE, BROTHER_EPILEPSY, BROTHER_CANCER, BROTHER_STROKE,
             SISTER_ASTHMA, SISTER_HYPERTENSION, SISTER_DIABETES, SISTER_HEART_DISEASE, SISTER_EPILEPSY,
             SISTER_CANCER, SISTER_STROKE, Heamogram, Total_WBC, VDRL,
             Salmonella_typhi_O, Salmonella_typhi_H, Salmonella_typhi_AH, Salmonella_typhi_BH, Neutrophils,
             Lymphocytes, Eosinophils, Basiphil, Monocytes, Red_Blood_Cells,
             P_C_V, M_C_V, M_C_H, M_C_H_C, E_S_R_1hour,
             BLOOD_SUGAR_RANDOM, BLOOD_SUGAR_FASTING, SerumCreatinine, Urea, TOTAL_CHOLESTROL,
             HDL_CHOLESTROL, VLDL,  LDH, TRIGLYCERIDERS, LDL_CHOLESTROL, CHOLESTROL_RATIO,
             S_BILIRUBIN, SGPT, TOTAL_PROTEIN, GLOBULIN, SGOT,
             SAP, LFT_ALBUMIN, AG_RATIO, Colour, Appearance,
             Reaction, ALBUMIN, SUGAR, Micro_PUS_Cell, Micro_EPITHELIAL_CELLS,
             Micro_RBC_CAST, Micro_CRYSTALS, Micro_OTHERS, Stool_PUS_CELL, Stool_RBCS,
             Stool_MUCUS, Stool_TROPHOZOITES, Stool_OVA, Stool_CYST, Stool_MICRO_ORGANISM,
             Stool_Others, Stool_CULTURE_and_SENSITIVITY, RESPIRATORY_SYSTEM, CARDIO_VASCULAR_SYSTEM, CENTRAL_NERVOUS_SYSTEM,
             ABDOMEN, SKIN, ECG, PFT, AUDIO,
             X_RAY, Refer_To_Eye_pecialist_of_DV_Correction, Decrease_Stress_With_Relaxation_Excercise, Avoid_Spicy_Oliy_Foods, Drink_Plenty_Of_Fluids,
             Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol, Maintain_Healthy_Weight, Eat_Nutritious_And_Balanced_Diet, Advice_Specialist_Opinion, DIETARYADVICE, RIGHT_dv, RIGHT_NV,
             RIGHT_COLOUR_VISION, RIGHT_CORRECTION, LEFT_dv, LEFT_NV, LEFT_COLOUR_VISION,
             LEFT_CORRECTION, IMPRESSION_RECOMMENDATION, COLOUR_VISION, TYPE1, TYPE2,
             ACTIVITY1, ACTIVITY2, TOTAL_KCALS1, TOTAL_KCALS2, Heamogramnormal,
             Heamogramempty, LipidEmpty, LipidNormal, LFTEmpty, LipidOverallEmpty,
            UrineNormal, UrineEmpty, FamilyHistory, ScoreCard, ScorePFT,
             ScoreChronic, ScoreExc, ScoreEcg, ScoreFamHis, ScoreAduio, CompanyName, CompanyCode, dtyr, HtUnit, DiagonizeDate, plateletcount, uricacid, gammagt, tsh, psa, Vertigo, PotentialHydrogen, Hemoglobin_A1c_HbA1c, HBsAg, HIV, T3, T4, UrineLead, pBloodLead,
             Hepatitis_A, Hepatitis_B,
             BacFaeces_Consistency, BacFaeces_Mucus, BacFaeces_Leucocytes, BacFaeces_Erythrocytes,
             BacFaeces_Parasites, BacFaeces_Shigella, BacFaeces_Campylobacter, BacFaeces_Aeromonas,
             BacUrine_Appearance, BacUrine_PusCells, BacUrine_Erythrocytes, BacUrine_Bacteria,
             BacUrine_YeastCells, BacUrine_Culture, BacUrine_CultureSensitivity,
             Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood, Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances,
             BacDysentery_Specimen, BacDysentery_Consistency, BacDysentery_Mucus, BacDysentery_Culture, BacDysentery_GramStain, BacDysentery_BiochemicalId, BacDysentery_AntibioticSusceptibility, BacDysentery_FinalReport,
             BioTyphoid_Specimen, BioTyphoid_Culture, BioTyphoid_OrganismIsolated, BioTyphoid_Stain, BioTyphoid_BiochemicalId, BioTyphoid_Serotyping, BioTyphoid_AntibioticSusceptibility, BioTyphoid_FinalInterpretation, SerumSodium, SerumPotassium, SerumChloride, SerumCalcium, BUN, VitaminD, VitaminB12);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable GetPersonalDetails(string emp_ID, string ref_NO, string Task, DateTime dtyear, string compcode)
        {
            try
            {
                return objDA.GetDetails(emp_ID, ref_NO, Task, dtyear, compcode);

            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public DataTable GetExportDetails(string Task)
        {
            try
            {
                return objDA.GetExportDetails(Task);
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        public void updateempdet(string RefNo, string Dept, string Name, string Gender, string Plant, string Empid, string Grade, string Age,
           string Agent, string experience, string bloodgroup, string companycode)
        {
            try
            {
                objDA.UpadteEmployeeDetails(RefNo, Dept, Name, Gender, Plant, Empid, Grade, Age, Agent, experience, bloodgroup, companycode);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        public bool MedPersonalDetailsPart2InsertionBO(
          string Ref_No, string Emp_id, string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate,
          string BacFaeces_Consistency = "", string BacFaeces_Mucus = "", string BacFaeces_Leucocytes = "", string BacFaeces_Erythrocytes = "", string BacFaeces_Parasites = "", string BacFaeces_Shigella = "", string BacFaeces_Campylobacter = "", string BacFaeces_Aeromonas = "",
          string BacUrine_Appearance = "", string BacUrine_PusCells = "", string BacUrine_Erythrocytes = "", string BacUrine_Bacteria = "", string BacUrine_YeastCells = "", string BacUrine_Culture = "", string BacUrine_CultureSensitivity = "",
          string Stool_Colour = "", string Stool_FormConsistency = "", string Stool_VisibleBlood = "", string Stool_OccultBlood = "", string Stool_Reaction = "", string Stool_ReducingSubstances = "",
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "")
        {
            try
            {
                return objDA.MedPersonalDetailsPart2InsertionDA(
                    Ref_No, Emp_id, CompanyName, CompanyCode, dtyear, HtUnit, DiagonizeDate,
                    BacFaeces_Consistency, BacFaeces_Mucus, BacFaeces_Leucocytes, BacFaeces_Erythrocytes, BacFaeces_Parasites, BacFaeces_Shigella, BacFaeces_Campylobacter, BacFaeces_Aeromonas,
                    BacUrine_Appearance, BacUrine_PusCells, BacUrine_Erythrocytes, BacUrine_Bacteria, BacUrine_YeastCells, BacUrine_Culture, BacUrine_CultureSensitivity,
                    Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood, Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances,
                    BacDysentery_Specimen, BacDysentery_Consistency, BacDysentery_Mucus, BacDysentery_Culture, BacDysentery_GramStain, BacDysentery_BiochemicalId, BacDysentery_AntibioticSusceptibility, BacDysentery_FinalReport,
                    BioTyphoid_Specimen, BioTyphoid_Culture, BioTyphoid_OrganismIsolated, BioTyphoid_Stain, BioTyphoid_BiochemicalId, BioTyphoid_Serotyping, BioTyphoid_AntibioticSusceptibility, BioTyphoid_FinalInterpretation);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return false;
            }
        }

        public bool MedPersonalDetailsPart2UpdationBO(
          int id, string Ref_No, string Emp_id, string CompanyName, string CompanyCode, DateTime dtyear, string HtUnit, DateTime DiagonizeDate,
          string BacFaeces_Consistency = "", string BacFaeces_Mucus = "", string BacFaeces_Leucocytes = "", string BacFaeces_Erythrocytes = "", string BacFaeces_Parasites = "", string BacFaeces_Shigella = "", string BacFaeces_Campylobacter = "", string BacFaeces_Aeromonas = "",
          string BacUrine_Appearance = "", string BacUrine_PusCells = "", string BacUrine_Erythrocytes = "", string BacUrine_Bacteria = "", string BacUrine_YeastCells = "", string BacUrine_Culture = "", string BacUrine_CultureSensitivity = "",
          string Stool_Colour = "", string Stool_FormConsistency = "", string Stool_VisibleBlood = "", string Stool_OccultBlood = "", string Stool_Reaction = "", string Stool_ReducingSubstances = "",
          string BacDysentery_Specimen = "", string BacDysentery_Consistency = "", string BacDysentery_Mucus = "", string BacDysentery_Culture = "", string BacDysentery_GramStain = "", string BacDysentery_BiochemicalId = "", string BacDysentery_AntibioticSusceptibility = "", string BacDysentery_FinalReport = "",
          string BioTyphoid_Specimen = "", string BioTyphoid_Culture = "", string BioTyphoid_OrganismIsolated = "", string BioTyphoid_Stain = "", string BioTyphoid_BiochemicalId = "", string BioTyphoid_Serotyping = "", string BioTyphoid_AntibioticSusceptibility = "", string BioTyphoid_FinalInterpretation = "")
        {
            try
            {
                return objDA.MedPersonalDetailsPart2UpdationDA(
                    id, Ref_No, Emp_id, CompanyName, CompanyCode, dtyear, HtUnit, DiagonizeDate,
                    BacFaeces_Consistency, BacFaeces_Mucus, BacFaeces_Leucocytes, BacFaeces_Erythrocytes, BacFaeces_Parasites, BacFaeces_Shigella, BacFaeces_Campylobacter, BacFaeces_Aeromonas,
                    BacUrine_Appearance, BacUrine_PusCells, BacUrine_Erythrocytes, BacUrine_Bacteria, BacUrine_YeastCells, BacUrine_Culture, BacUrine_CultureSensitivity,
                    Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood, Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances,
                    BacDysentery_Specimen, BacDysentery_Consistency, BacDysentery_Mucus, BacDysentery_Culture, BacDysentery_GramStain, BacDysentery_BiochemicalId, BacDysentery_AntibioticSusceptibility, BacDysentery_FinalReport,
                    BioTyphoid_Specimen, BioTyphoid_Culture, BioTyphoid_OrganismIsolated, BioTyphoid_Stain, BioTyphoid_BiochemicalId, BioTyphoid_Serotyping, BioTyphoid_AntibioticSusceptibility, BioTyphoid_FinalInterpretation);
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                return false;
            }
        }

    }
}
