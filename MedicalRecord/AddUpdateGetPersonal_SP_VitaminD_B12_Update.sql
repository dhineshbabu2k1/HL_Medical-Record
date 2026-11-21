-- ============================================================


-- AddUpdateGetPersonal_SP - Updated with new fields


-- New fields: Hepatitis_A, Hepatitis_B, BacFaeces_*, BacUrine_*,


--             Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood,


--             Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances


-- ============================================================


CREATE PROCEDURE [dbo].[AddUpdateGetPersonal_SP]    


	@id int=null,    


	@Ref_No nvarchar(max)=null,    


	@Emp_Id nvarchar(max)=null,    


	@Marital_Status nvarchar(max)=null,    


	@Cigarettes nvarchar(max)=null,    


	@Bp_at_rest nvarchar(max)=null,    


	@Weight nvarchar(max)='-',    


	@Typhoid_Vaccination nvarchar(max)=null,    


	@Presenting_Complaints nvarchar(max)=null,    


	@AllergicTo nvarchar(max)=null,    


	@Defects_Disability nvarchar(max)=null,    


	@No_of_Childrens nvarchar(max)=null,    


	@Tobacco_snuff nvarchar(max)=null,    


	@Pulse_rate_at_rest nvarchar(max)=null,    


	@Blood_Group nvarchar(max)=null,    


	@TT_Injection nvarchar(max)=null,    


	@Present_Medications nvarchar(max)=null,    


	@Oral_Cavity nvarchar(max)=null,    


	@Lymph_Nodes nvarchar(max)=null,    


	@Diet nvarchar(max)=null,    


	@Alcohol nvarchar(max)=null,    


	@Height nvarchar(max)='-',    


	@BMI nvarchar(max)=null,    


	@De_Worming nvarchar(max)=null,    


	@Obstric_Menstrual_History nvarchar(max)=null,    


	@Tuning_Fork_Test nvarchar(max)=null,    


	@Pallor nvarchar(max)=null,    


	@FATHER_ASTHMA nvarchar(max)=null,    


	@FATHER_HYPERTENSION nvarchar(max)=null,    


	@FATHER_DIABETES nvarchar(max)=null,    


	@FATHER_HEART_DISEASE nvarchar(max)=null,    


	@FATHER_EPILEPSY nvarchar(max)=null,    


	@FATHER_CANCER nvarchar(max)=null,    


	@FATHER_STROKE nvarchar(max)=null,    


	@MOTHER_ASTHMA nvarchar(max)=null,    


	@MOTHER_HYPERTENSION nvarchar(max)=null,    


	@MOTHER_DIABETES nvarchar(max)=null,    


	@MOTHER_HEART_DISEASE nvarchar(max)=null,    


	@MOTHER_EPILEPSY nvarchar(max)=null,    


	@MOTHER_CANCER nvarchar(max)=null,    


	@MOTHER_STROKE nvarchar(max)=null,    


	@BROTHER_ASTHMA nvarchar(max)=null,    


	@BROTHER_HYPERTENSION nvarchar(max)=null,    


	@BROTHER_DIABETES nvarchar(max)=null,    


	@BROTHER_HEART_DISEASE nvarchar(max)=null,    


	@BROTHER_EPILEPSY nvarchar(max)=null,    


	@BROTHER_CANCER nvarchar(max)=null,    


	@BROTHER_STROKE nvarchar(max)=null,    


	@SISTER_ASTHMA nvarchar(max)=null,    


	@SISTER_HYPERTENSION nvarchar(max)=null,    


	@SISTER_DIABETES nvarchar(max)=null,    


	@SISTER_HEART_DISEASE nvarchar(max)=null,    


	@SISTER_EPILEPSY nvarchar(max)=null,    


	@SISTER_CANCER nvarchar(max)=null,    


	@SISTER_STROKE nvarchar(max)=null,    


	@Heamogram nvarchar(max)=null,    


	@Total_WBC nvarchar(max)=null,    


	@VDRL nvarchar(max)=null,    


	@Salmonella_typhi_O nvarchar(max)=null,    


	@Salmonella_typhi_H nvarchar(max)=null,    


	@Salmonella_typhi_AH nvarchar(max)=null,    


	@Salmonella_typhi_BH nvarchar(max)=null,    


	@Neutrophils nvarchar(max)=null,    


	@Lymphocytes nvarchar(max)=null,    


	@Eosinophils nvarchar(max)=null,    


	@Basiphil nvarchar(max)=null,    


	@Monocytes nvarchar(max)=null,    


	@Red_Blood_Cells nvarchar(max)=null,    


	@P_C_V nvarchar(max)=null,    


	@M_C_V nvarchar(max)=null,    


	@M_C_H nvarchar(max)=null,    


	@M_C_H_C nvarchar(max)=null,    


	@E_S_R_1hour nvarchar(max)=null,    


	@BLOOD_SUGAR_RANDOM nvarchar(max)=null,    


	@SerumCreatinine nvarchar(max)=null,    


	@Urea nvarchar(max)=null,    


	@BLOOD_SUGAR_FASTING nvarchar(max)=null,    


	@TOTAL_CHOLESTROL nvarchar(max)=null,    


	@HDL_CHOLESTROL nvarchar(max)=null,    


	@VLDL nvarchar(max)=null,    


	@LDH nvarchar(max)=null, 


	@TRIGLYCERIDERS nvarchar(max)=null,    


	@LDL_CHOLESTROL nvarchar(max)=null,    


	@CHOLESTROL_RATIO nvarchar(max)=null,    


	@S_BILIRUBIN nvarchar(max)=null,    


	@SGPT nvarchar(max)=null,    


	@TOTAL_PROTEIN nvarchar(max)=null,    


	@GLOBULIN nvarchar(max)=null,    


	@SGOT nvarchar(max)=null,    


	@SAP nvarchar(max)=null,    


	@LFT_ALBUMIN nvarchar(max)=null,    


	@AG_RATIO nvarchar(max)=null,    


	@Colour nvarchar(max)=null,    


	@Appearance nvarchar(max)=null,    


	@Reaction nvarchar(max)=null,    


	@ALBUMIN nvarchar(max)=null,    


	@SUGAR nvarchar(max)=null,    


	@Micro_PUS_Cell nvarchar(max)=null,    


	@Micro_EPITHELIAL_CELLS nvarchar(max)=null,    


	@Micro_RBC_CAST nvarchar(max)=null,    


	@Micro_CRYSTALS nvarchar(max)=null,    


	@Micro_OTHERS nvarchar(max)=null,    


	@Stool_PUS_CELL nvarchar(max)=null,    


	@Stool_RBCS nvarchar(max)=null,    


	@Stool_MUCUS nvarchar(max)=null,    


	@Stool_TROPHOZOITES nvarchar(max)=null,    


	@Stool_OVA nvarchar(max)=null,    


	@Stool_CYST nvarchar(max)=null,    


	@Stool_MICRO_ORGANISM nvarchar(max)=null,    


	@Stool_Others nvarchar(max)=null,    


	@Stool_CULTURE_and_SENSITIVITY nvarchar(max)=null,    


	@RESPIRATORY_SYSTEM nvarchar(max)=null,    


	@CARDIO_VASCULAR_SYSTEM nvarchar(max)=null,    


	@CENTRAL_NERVOUS_SYSTEM nvarchar(max)=null,    


	@ABDOMEN nvarchar(max)=null,    


	@SKIN nvarchar(max)=null,    


	@ECG nvarchar(max)=null,    


	@PFT nvarchar(max)=null,    


	@AUDIO nvarchar(max)=null,    


	@XRAY nvarchar(max)=null,    


	@Refer_To_Eye_pecialist_of_DV_Correction bit=0,    


	@Decrease_Stress_With_Relaxation_Excercise bit=0,    


	@Avoid_Spicy_Oliy_Foods bit=0,    


	@Drink_Plenty_Of_Fluids bit=0,    


	@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol bit=0,    


	@Maintain_Healthy_Weight bit=0,    


	@Eat_Nutritious_And_Balanced_Diet bit=0,


	@Advice_Specialist_Opinion bit =0,    


	@DIETARYADVICE bit =0,    


	@RIGHT_dv nvarchar(max)=null,    


	@RIGHT_NV nvarchar(max)=null,    


	@RIGHT_COLOUR_VISION nvarchar(max)=null,    


	@RIGHT_CORRECTION nvarchar(max)=null,    


	@LEFT_dv nvarchar(max)=null,    


	@LEFT_NV nvarchar(max)=null,    


	@LEFT_COLOUR_VISION nvarchar(max)=null,    


	@LEFT_CORRECTION nvarchar(max)=null,    


	@IMPRESSIONRECOMMENDATION nvarchar(max)=null,    


	@COLOUR_VISION nvarchar(max)=null,    


	@TYPE1 nvarchar(max)=null,    


	@TYPE2 nvarchar(max)=null,    


	@ACTIVITY1 nvarchar(max)=null,    


	@ACTIVITY2 nvarchar(max)=null,    


	@TOTAL_KCALS1 nvarchar(max)=null,    


	@TOTAL_KCALS2 nvarchar(max)=null,    


	@Task nvarchar(250),


	@Heamogramnormal bit =null,


	@Heamogramempty  bit =null,


	@LipidEmpty bit =null,


	@LipidNormal bit =null,


	@LFTEmpty bit =null,


	@LipidOverallEmpty bit =null,


	@UrineNormal  bit =null,


	@UrineEmpty bit =null,


	@Familyhistory bit =null, 


	@CompanyName nvarchar(MAX) =null,


	@CompanyCode nvarchar(100) =null,


	@Year smalldatetime = null,


	@ScoreCard	int	= null,


	@ScorePFT	int	= null,


	@ScoreChronic	int	= null,


	@ScoreExc	int	= null,


	@ScoreEcg	int	= null,


	@ScoreFamHis int = null,


	@ScoreAduio int = null,


	@HtUnit nvarchar(50)=null,


	@DiagonizeDate smalldatetime = null,


	@StaffId int=null,


	@plateletcount nvarchar(max)=null,


	@uricacid	nvarchar(max)=null,


	@gammagt	nvarchar(max)=null,


	@tsh	nvarchar(max)=null,


	@psa	nvarchar(max)=null,


	@Vertigo nvarchar(50) = null,


	@PotentialHydrogen nvarchar(50) = null,


	@Hemoglobin_A1c_HbA1c nvarchar(50) = null,


	@HBsAg nvarchar(50) = null,


	@HIV nvarchar(50) = null,


	@T3 nvarchar(50) = null,


	@T4 nvarchar(50) = null,


	@UrineLead nvarchar(100) = null,


	@pBloodLead nvarchar(100) = null,


	@SerumSodium nvarchar(50) = null,


	@SerumPotassium nvarchar(50) = null,


	@SerumChloride nvarchar(50) = null,


	@SerumCalcium nvarchar(50) = null,


	-- NEW PARAMETERS


	@Hepatitis_A nvarchar(max) = null,


	@Hepatitis_B nvarchar(max) = null,


	@BacFaeces_Consistency nvarchar(max) = null,


	@BacFaeces_Mucus nvarchar(max) = null,


	@BacFaeces_Leucocytes nvarchar(max) = null,


	@BacFaeces_Erythrocytes nvarchar(max) = null,


	@BacFaeces_Parasites nvarchar(max) = null,


	@BacFaeces_Shigella nvarchar(max) = null,


	@BacFaeces_Campylobacter nvarchar(max) = null,


	@BacFaeces_Aeromonas nvarchar(max) = null,


	@BacUrine_Appearance nvarchar(max) = null,


	@BacUrine_PusCells nvarchar(max) = null,


	@BacUrine_Erythrocytes nvarchar(max) = null,


	@BacUrine_Bacteria nvarchar(max) = null,


	@BacUrine_YeastCells nvarchar(max) = null,


	@BacUrine_Culture nvarchar(max) = null,


	@BacUrine_CultureSensitivity nvarchar(max) = null,


	@Stool_Colour nvarchar(max) = null,


	@Stool_FormConsistency nvarchar(max) = null,


	@Stool_VisibleBlood nvarchar(max) = null,


	@Stool_OccultBlood nvarchar(max) = null,


	@Stool_Reaction nvarchar(max) = null,


	@Stool_ReducingSubstances nvarchar(max) = null,


	@BacDysentery_Specimen nvarchar(max) = null,


	@BacDysentery_Consistency nvarchar(max) = null,


	@BacDysentery_Mucus nvarchar(max) = null,


	@BacDysentery_Culture nvarchar(max) = null,


	@BacDysentery_GramStain nvarchar(max) = null,


	@BacDysentery_BiochemicalId nvarchar(max) = null,


	@BacDysentery_AntibioticSusceptibility nvarchar(max) = null,


	@BacDysentery_FinalReport nvarchar(max) = null,


	@BioTyphoid_Specimen nvarchar(max) = null,


	@BioTyphoid_Culture nvarchar(max) = null,


	@BioTyphoid_OrganismIsolated nvarchar(max) = null,


	@BioTyphoid_Stain nvarchar(max) = null,


	@BioTyphoid_BiochemicalId nvarchar(max) = null,


	@BioTyphoid_Serotyping nvarchar(max) = null,


	@BioTyphoid_AntibioticSusceptibility nvarchar(max) = null,


	@BioTyphoid_FinalInterpretation nvarchar(max) = null,


	@BUN varchar(50) = null,
	@VitaminD nvarchar(50) = null,
	@VitaminB12 nvarchar(50) = null


 


As    


    


If @Task='Insert' or @Task='InsertPart1'    


Begin    


INSERT INTO tbl_PersonalDetails    


           (Ref_No    


		   ,Emp_Id    


		   ,Marital_Status    


           ,Cigarettes    


           ,Bp_at_rest    


           ,Weight    


           ,Typhoid_Vaccination    


           ,Presenting_Complaints    


           ,AllergicTo    


           ,Defects_Disability    


           ,No_of_Childrens    


           ,Tobacco_snuff    


           ,Pulse_rate_at_rest    


           ,Blood_Group    


           ,TT_Injection    


           ,Present_Medications    


           ,Oral_Cavity    


           ,Lymph_Nodes    


           ,Diet    


           ,Alcohol    


           ,Height    


           ,BMI    


           ,De_Worming    


           ,Obstric_Menstrual_History    


           ,Tuning_Fork_Test    


           ,Pallor    


           ,FATHER_ASTHMA    


           ,FATHER_HYPERTENSION    


           ,FATHER_DIABETES    


           ,FATHER_HEART_DISEASE    


           ,FATHER_EPILEPSY    


           ,FATHER_CANCER    


           ,FATHER_STROKE    


           ,MOTHER_ASTHMA    


           ,MOTHER_HYPERTENSION    


           ,MOTHER_DIABETES    


           ,MOTHER_HEART_DISEASE    


           ,MOTHER_EPILEPSY    


           ,MOTHER_CANCER    


           ,MOTHER_STROKE    


           ,BROTHER_ASTHMA    


           ,BROTHER_HYPERTENSION    


           ,BROTHER_DIABETES    


           ,BROTHER_HEART_DISEASE    


           ,BROTHER_EPILEPSY    


           ,BROTHER_CANCER    


           ,BROTHER_STROKE    


           ,SISTER_ASTHMA    


           ,SISTER_HYPERTENSION    


           ,SISTER_DIABETES    


           ,SISTER_HEART_DISEASE    


           ,SISTER_EPILEPSY    


           ,SISTER_CANCER    


           ,SISTER_STROKE    


           ,Heamogram    


           ,Total_WBC    


           ,VDRL    


           ,Salmonella_typhi_O    


           ,Salmonella_typhi_H    


           ,Salmonella_typhi_AH    


           ,Salmonella_typhi_BH    


           ,Neutrophils    


           ,Lymphocytes    


           ,Eosinophils    


           ,Basiphil    


           ,Monocytes    


           ,Red_Blood_Cells    


      ,P_C_V    


           ,M_C_V    


           ,M_C_H 


           ,M_C_H_C    


           ,E_S_R_1hour    


           ,BLOOD_SUGAR_RANDOM    


           ,SerumCreatinine    


           ,Urea    


           ,BLOOD_SUGAR_FASTING    


           ,TOTAL_CHOLESTROL    


           ,HDL_CHOLESTROL    


           ,VLDL


           ,LDH    


           ,TRIGLYCERIDERS    


           ,LDL_CHOLESTROL    


           ,CHOLESTROL_RATIO    


           ,S_BILIRUBIN    


           ,SGPT    


           ,TOTAL_PROTEIN    


           ,GLOBULIN    


           ,SGOT    


           ,SAP    


           ,LFT_ALBUMIN    


           ,AG_RATIO    


           ,Colour    


           ,Appearance    


           ,Reaction    


           ,ALBUMIN    


           ,SUGAR    


           ,Micro_PUS_Cell    


           ,Micro_EPITHELIAL_CELLS    


           ,Micro_RBC_CAST    


           ,Micro_CRYSTALS    


           ,Micro_OTHERS    


           ,Stool_PUS_CELL    


           ,Stool_RBCS    


           ,Stool_MUCUS    


           ,Stool_TROPHOZOITES    


           ,Stool_OVA    


           ,Stool_CYST    


           ,Stool_MICRO_ORGANISM    


           ,Stool_Others    


           ,Stool_CULTURE_and_SENSITIVITY    


           ,RESPIRATORY_SYSTEM    


           ,CARDIO_VASCULAR_SYSTEM    


           ,CENTRAL_NERVOUS_SYSTEM    


           ,ABDOMEN    


           ,SKIN    


           ,ECG    


           ,PFT    


           ,AUDIO    


           ,XRAY    


           ,Refer_To_Eye_pecialist_of_DV_Correction    


           ,Decrease_Stress_With_Relaxation_Excercise    


           ,Avoid_Spicy_Oliy_Foods    


           ,Drink_Plenty_Of_Fluids    


           ,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol    


           ,Maintain_Healthy_Weight    


           ,Eat_Nutritious_And_Balanced_Diet  


           ,Advice_Specialist_Opinion  


           ,DIETARYADVICE    


           ,RIGHT_dv    


           ,RIGHT_NV    


           ,RIGHT_COLOUR_VISION    


           ,RIGHT_CORRECTION    


           ,LEFT_dv    


           ,LEFT_NV    


           ,LEFT_COLOUR_VISION    


           ,LEFT_CORRECTION    


           ,IMPRESSION_RECOMMENDATION    


           ,COLOUR_VISION    


           ,TYPE1    


           ,TYPE2    


           ,ACTIVITY1    


           ,ACTIVITY2    


           ,TOTAL_KCALS1    


           ,TOTAL_KCALS2


           ,Heamogramnormal  


           ,Heamogramempty  


           ,LipidEmpty 


           ,LipidNormal 


           ,LFTEmpty 


           ,LipidOverallEmpty 


           ,UrineNormal 


           ,UrineEmpty


           ,Familyhistory


           ,CompanyName


		   ,CompanyCode


		   ,Year


		   ,ScoreCard	


		   ,ScorePFT	


		   ,ScoreChronic	


		   ,ScoreExc	


		   ,ScoreEcg


		   ,ScoreFamHis


		   ,ScoreAduio


		   ,StaffId,DiagonizeDate,HtUnit


		   ,plateletcount


		   ,uricacid


		    ,gammagt


		    ,tsh


		    ,psa,Vertigo,PotentialHydrogen,Hemoglobin_A1c_HbA1c,HBSAg,HIV,T3,T4,UrineLead,pBloodLead,SerumSodium,SerumPotassium,SerumChloride,SerumCalcium


		   -- NEW COLUMNS


		   ,Hepatitis_A,Hepatitis_B


		   ,BacFaeces_Consistency,BacFaeces_Mucus,BacFaeces_Leucocytes,BacFaeces_Erythrocytes


		   ,BacFaeces_Parasites,BacFaeces_Shigella,BacFaeces_Campylobacter,BacFaeces_Aeromonas


		   ,BacUrine_Appearance,BacUrine_PusCells,BacUrine_Erythrocytes,BacUrine_Bacteria


		   ,BacUrine_YeastCells,BacUrine_Culture,BacUrine_CultureSensitivity


		   ,Stool_Colour,Stool_FormConsistency,Stool_VisibleBlood,Stool_OccultBlood,Stool_Reaction,Stool_ReducingSubstances


		   ,BacDysentery_Specimen,BacDysentery_Consistency,BacDysentery_Mucus,BacDysentery_Culture


		   ,BacDysentery_GramStain,BacDysentery_BiochemicalId,BacDysentery_AntibioticSusceptibility,BacDysentery_FinalReport


		   ,BioTyphoid_Specimen,BioTyphoid_Culture,BioTyphoid_OrganismIsolated,BioTyphoid_Stain


		   ,BioTyphoid_BiochemicalId,BioTyphoid_Serotyping,BioTyphoid_AntibioticSusceptibility,BioTyphoid_FinalInterpretation,BUN,VitaminD,VitaminB12


		   )


     VALUES    


           (@Ref_No    


     ,@Emp_Id    


     ,@Marital_Status    


           ,@Cigarettes    


           ,@Bp_at_rest    


           ,@Weight    


           ,@Typhoid_Vaccination    


           ,@Presenting_Complaints    


           ,@AllergicTo    


           ,@Defects_Disability    


           ,@No_of_Childrens    


           ,@Tobacco_snuff    


           ,@Pulse_rate_at_rest    


           ,@Blood_Group    


           ,@TT_Injection    


           ,@Present_Medications    


           ,@Oral_Cavity    


           ,@Lymph_Nodes    


           ,@Diet    


           ,@Alcohol    


           ,@Height    


           ,@BMI    


           ,@De_Worming    


           ,@Obstric_Menstrual_History    


           ,@Tuning_Fork_Test    


           ,@Pallor    


           ,@FATHER_ASTHMA    


           ,@FATHER_HYPERTENSION    


           ,@FATHER_DIABETES    


           ,@FATHER_HEART_DISEASE    


           ,@FATHER_EPILEPSY    


           ,@FATHER_CANCER    


           ,@FATHER_STROKE    


           ,@MOTHER_ASTHMA    


           ,@MOTHER_HYPERTENSION    


           ,@MOTHER_DIABETES    


           ,@MOTHER_HEART_DISEASE    


           ,@MOTHER_EPILEPSY    


           ,@MOTHER_CANCER    


           ,@MOTHER_STROKE    


           ,@BROTHER_ASTHMA    


           ,@BROTHER_HYPERTENSION    


           ,@BROTHER_DIABETES    


           ,@BROTHER_HEART_DISEASE    


           ,@BROTHER_EPILEPSY    


           ,@BROTHER_CANCER    


           ,@BROTHER_STROKE    


           ,@SISTER_ASTHMA    


           ,@SISTER_HYPERTENSION    


           ,@SISTER_DIABETES    


           ,@SISTER_HEART_DISEASE    


           ,@SISTER_EPILEPSY    


           ,@SISTER_CANCER    


           ,@SISTER_STROKE    


           ,@Heamogram    


           ,@Total_WBC    


           ,@VDRL    


           ,@Salmonella_typhi_O    


           ,@Salmonella_typhi_H    


           ,@Salmonella_typhi_AH    


           ,@Salmonella_typhi_BH    


           ,@Neutrophils    


           ,@Lymphocytes    


           ,@Eosinophils    


           ,@Basiphil    


           ,@Monocytes    


           ,@Red_Blood_Cells    


           ,@P_C_V    


           ,@M_C_V    


           ,@M_C_H    


           ,@M_C_H_C    


           ,@E_S_R_1hour    


           ,@BLOOD_SUGAR_RANDOM    


           ,@SerumCreatinine    


           ,@Urea    


           ,@BLOOD_SUGAR_FASTING    


           ,@TOTAL_CHOLESTROL    


           ,@HDL_CHOLESTROL    


           ,@VLDL 


           ,@LDH   


           ,@TRIGLYCERIDERS    


           ,@LDL_CHOLESTROL    


           ,@CHOLESTROL_RATIO    


           ,@S_BILIRUBIN    


           ,@SGPT    


           ,@TOTAL_PROTEIN    


           ,@GLOBULIN    


           ,@SGOT    


           ,@SAP    


           ,@LFT_ALBUMIN    


           ,@AG_RATIO    


           ,@Colour    


           ,@Appearance    


           ,@Reaction    


           ,@ALBUMIN    


           ,@SUGAR    


           ,@Micro_PUS_Cell    


           ,@Micro_EPITHELIAL_CELLS    


           ,@Micro_RBC_CAST    


           ,@Micro_CRYSTALS    


           ,@Micro_OTHERS    


           ,@Stool_PUS_CELL    


           ,@Stool_RBCS    


           ,@Stool_MUCUS    


           ,@Stool_TROPHOZOITES    


           ,@Stool_OVA    


           ,@Stool_CYST    


           ,@Stool_MICRO_ORGANISM    


           ,@Stool_Others    


           ,@Stool_CULTURE_and_SENSITIVITY    


           ,@RESPIRATORY_SYSTEM    


           ,@CARDIO_VASCULAR_SYSTEM    


           ,@CENTRAL_NERVOUS_SYSTEM    


           ,@ABDOMEN    


           ,@SKIN    


           ,@ECG    


           ,@PFT    


           ,@AUDIO    


           ,@XRAY    


   ,@Refer_To_Eye_pecialist_of_DV_Correction    


           ,@Decrease_Stress_With_Relaxation_Excercise    


           ,@Avoid_Spicy_Oliy_Foods    


           ,@Drink_Plenty_Of_Fluids    


           ,@Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol    


           ,@Maintain_Healthy_Weight    


           ,@Eat_Nutritious_And_Balanced_Diet    


           ,@Advice_Specialist_Opinion


           ,@DIETARYADVICE    


           ,@RIGHT_dv    


           ,@RIGHT_NV    


           ,@RIGHT_COLOUR_VISION    


           ,@RIGHT_CORRECTION    


           ,@LEFT_dv    


           ,@LEFT_NV    


           ,@LEFT_COLOUR_VISION    


           ,@LEFT_CORRECTION    


           ,@IMPRESSIONRECOMMENDATION    


           ,@COLOUR_VISION    


           ,@TYPE1    


           ,@TYPE2    


           ,@ACTIVITY1    


           ,@ACTIVITY2    


           ,@TOTAL_KCALS1    


           ,@TOTAL_KCALS2


           ,@Heamogramnormal


           ,@Heamogramempty


           ,@LipidEmpty


           ,@LipidNormal


           ,@LFTEmpty


           ,@LipidOverallEmpty


           ,@UrineNormal


           ,@UrineEmpty


           ,@Familyhistory


           ,@CompanyName


		   ,@CompanyCode


		   ,@Year


		   ,@ScoreCard	


		   ,@ScorePFT	


		   ,@ScoreChronic	


		   ,@ScoreExc	


		   ,@ScoreEcg


		   ,@ScoreFamHis


		   ,@ScoreAduio


		   ,@StaffId,@DiagonizeDate,@HtUnit


		   ,@plateletcount


		   ,@uricacid


		    ,@gammagt


		    ,@tsh


		    ,@psa,@Vertigo,@PotentialHydrogen,@Hemoglobin_A1c_HbA1c,@HBSAg,@HIV,@T3,@T4,@UrineLead,@pBloodLead,@SerumSodium,@SerumPotassium,@SerumChloride,@SerumCalcium


		   -- NEW VALUES


		   ,@Hepatitis_A,@Hepatitis_B


		   ,@BacFaeces_Consistency,@BacFaeces_Mucus,@BacFaeces_Leucocytes,@BacFaeces_Erythrocytes


		   ,@BacFaeces_Parasites,@BacFaeces_Shigella,@BacFaeces_Campylobacter,@BacFaeces_Aeromonas


		   ,@BacUrine_Appearance,@BacUrine_PusCells,@BacUrine_Erythrocytes,@BacUrine_Bacteria


		   ,@BacUrine_YeastCells,@BacUrine_Culture,@BacUrine_CultureSensitivity


		   ,@Stool_Colour,@Stool_FormConsistency,@Stool_VisibleBlood,@Stool_OccultBlood,@Stool_Reaction,@Stool_ReducingSubstances


		   ,@BacDysentery_Specimen,@BacDysentery_Consistency,@BacDysentery_Mucus,@BacDysentery_Culture


		   ,@BacDysentery_GramStain,@BacDysentery_BiochemicalId,@BacDysentery_AntibioticSusceptibility,@BacDysentery_FinalReport


		   ,@BioTyphoid_Specimen,@BioTyphoid_Culture,@BioTyphoid_OrganismIsolated,@BioTyphoid_Stain


		   ,@BioTyphoid_BiochemicalId,@BioTyphoid_Serotyping,@BioTyphoid_AntibioticSusceptibility,@BioTyphoid_FinalInterpretation,@BUN,@VitaminD,@VitaminB12


		   )


End    


Else IF @Task='Update' or @Task='UpdatePart1'    


Begin    


UPDATE tbl_PersonalDetails    


   SET Ref_No=@Ref_No    


   ,Emp_Id=@Emp_Id    


   ,Marital_Status = @Marital_Status    


      ,Cigarettes = @Cigarettes    


      ,Bp_at_rest = @Bp_at_rest    


      ,Weight = @Weight    


      ,Typhoid_Vaccination = @Typhoid_Vaccination    


      ,Presenting_Complaints = @Presenting_Complaints    


      ,AllergicTo = @AllergicTo    


      ,Defects_Disability = @Defects_Disability    


      ,No_of_Childrens = @No_of_Childrens    


      ,Tobacco_snuff = @Tobacco_snuff    


      ,Pulse_rate_at_rest = @Pulse_rate_at_rest    


      ,Blood_Group = @Blood_Group    


      ,TT_Injection = @TT_Injection    


      ,Present_Medications = @Present_Medications    


      ,Oral_Cavity = @Oral_Cavity    


      ,Lymph_Nodes = @Lymph_Nodes    


      ,Diet = @Diet    


      ,Alcohol = @Alcohol    


      ,Height = @Height    


      ,BMI = @BMI    


      ,De_Worming = @De_Worming    


      ,Obstric_Menstrual_History = @Obstric_Menstrual_History    


      ,Tuning_Fork_Test = @Tuning_Fork_Test    


      ,Pallor = @Pallor    


      ,FATHER_ASTHMA = @FATHER_ASTHMA    


      ,FATHER_HYPERTENSION = @FATHER_HYPERTENSION    


      ,FATHER_DIABETES = @FATHER_DIABETES    


      ,FATHER_HEART_DISEASE = @FATHER_HEART_DISEASE    


      ,FATHER_EPILEPSY = @FATHER_EPILEPSY    


      ,FATHER_CANCER = @FATHER_CANCER    


      ,FATHER_STROKE = @FATHER_STROKE    


      ,MOTHER_ASTHMA = @MOTHER_ASTHMA    


      ,MOTHER_HYPERTENSION = @MOTHER_HYPERTENSION    


      ,MOTHER_DIABETES = @MOTHER_DIABETES    


      ,MOTHER_HEART_DISEASE = @MOTHER_HEART_DISEASE    


      ,MOTHER_EPILEPSY = @MOTHER_EPILEPSY    


      ,MOTHER_CANCER = @MOTHER_CANCER    


      ,MOTHER_STROKE = @MOTHER_STROKE    


      ,BROTHER_ASTHMA = @BROTHER_ASTHMA    


      ,BROTHER_HYPERTENSION = @BROTHER_HYPERTENSION    


      ,BROTHER_DIABETES = @BROTHER_DIABETES    


      ,BROTHER_HEART_DISEASE = @BROTHER_HEART_DISEASE    


      ,BROTHER_EPILEPSY = @BROTHER_EPILEPSY    


      ,BROTHER_CANCER = @BROTHER_CANCER    


      ,BROTHER_STROKE = @BROTHER_STROKE    


      ,SISTER_ASTHMA = @SISTER_ASTHMA    


      ,SISTER_HYPERTENSION = @SISTER_HYPERTENSION    


      ,SISTER_DIABETES = @SISTER_DIABETES    


      ,SISTER_HEART_DISEASE = @SISTER_HEART_DISEASE    


      ,SISTER_EPILEPSY = @SISTER_EPILEPSY    


      ,SISTER_CANCER = @SISTER_CANCER    


      ,SISTER_STROKE = @SISTER_STROKE    


      ,Heamogram = @Heamogram    


      ,Total_WBC = @Total_WBC    


      ,VDRL = @VDRL   


      ,LDH=@LDH 


      ,Salmonella_typhi_O = @Salmonella_typhi_O    


      ,Salmonella_typhi_H = @Salmonella_typhi_H    


      ,Salmonella_typhi_AH = @Salmonella_typhi_AH    


      ,Salmonella_typhi_BH = @Salmonella_typhi_BH    


      ,Neutrophils = @Neutrophils    


      ,Lymphocytes = @Lymphocytes    


      ,Eosinophils = @Eosinophils    


      ,Basiphil = @Basiphil    


      ,Monocytes = @Monocytes    


      ,Red_Blood_Cells = @Red_Blood_Cells    


      ,P_C_V = @P_C_V    


      ,M_C_V = @M_C_V    


      ,M_C_H = @M_C_H    


      ,M_C_H_C = @M_C_H_C    


      ,E_S_R_1hour = @E_S_R_1hour    


      ,BLOOD_SUGAR_RANDOM = @BLOOD_SUGAR_RANDOM    


      ,SerumCreatinine = @SerumCreatinine    


      ,Urea = @Urea    


      ,BLOOD_SUGAR_FASTING = @BLOOD_SUGAR_FASTING    


      ,TOTAL_CHOLESTROL = @TOTAL_CHOLESTROL    


      ,HDL_CHOLESTROL = @HDL_CHOLESTROL    


      ,VLDL = @VLDL    


      ,TRIGLYCERIDERS = @TRIGLYCERIDERS    


      ,LDL_CHOLESTROL = @LDL_CHOLESTROL    


      ,CHOLESTROL_RATIO = @CHOLESTROL_RATIO    


      ,S_BILIRUBIN = @S_BILIRUBIN    


      ,SGPT = @SGPT    


      ,TOTAL_PROTEIN = @TOTAL_PROTEIN    


      ,GLOBULIN = @GLOBULIN    


      ,SGOT = @SGOT    


      ,SAP = @SAP    


      ,LFT_ALBUMIN = @LFT_ALBUMIN    


      ,AG_RATIO = @AG_RATIO    


      ,Colour = @Colour    


      ,Appearance = @Appearance    


      ,Reaction = @Reaction    


      ,ALBUMIN = @ALBUMIN    


      ,SUGAR = @SUGAR    


      ,Micro_PUS_Cell = @Micro_PUS_Cell    


      ,Micro_EPITHELIAL_CELLS = @Micro_EPITHELIAL_CELLS    


      ,Micro_RBC_CAST = @Micro_RBC_CAST    


      ,Micro_CRYSTALS = @Micro_CRYSTALS    


      ,Micro_OTHERS = @Micro_OTHERS    


      ,Stool_PUS_CELL = @Stool_PUS_CELL    


      ,Stool_RBCS = @Stool_RBCS    


      ,Stool_MUCUS = @Stool_MUCUS    


      ,Stool_TROPHOZOITES = @Stool_TROPHOZOITES    


      ,Stool_OVA = @Stool_OVA    


      ,Stool_CYST = @Stool_CYST    


      ,Stool_MICRO_ORGANISM = @Stool_MICRO_ORGANISM    


      ,Stool_Others = @Stool_Others    


      ,Stool_CULTURE_and_SENSITIVITY = @Stool_CULTURE_and_SENSITIVITY    


      ,RESPIRATORY_SYSTEM = @RESPIRATORY_SYSTEM    


      ,CARDIO_VASCULAR_SYSTEM = @CARDIO_VASCULAR_SYSTEM    


      ,CENTRAL_NERVOUS_SYSTEM = @CENTRAL_NERVOUS_SYSTEM    


      ,ABDOMEN = @ABDOMEN    


      ,SKIN = @SKIN    


      ,ECG = @ECG    


      ,PFT = @PFT    


      ,AUDIO = @AUDIO    


      ,[XRAY] = @XRAY    


      ,Refer_To_Eye_pecialist_of_DV_Correction = @Refer_To_Eye_pecialist_of_DV_Correction    


      ,Decrease_Stress_With_Relaxation_Excercise = @Decrease_Stress_With_Relaxation_Excercise    


      ,Avoid_Spicy_Oliy_Foods = @Avoid_Spicy_Oliy_Foods    


      ,Drink_Plenty_Of_Fluids = @Drink_Plenty_Of_Fluids    


      ,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol = @Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol    


      ,Maintain_Healthy_Weight = @Maintain_Healthy_Weight    


      ,Eat_Nutritious_And_Balanced_Diet = @Eat_Nutritious_And_Balanced_Diet  


      ,Advice_Specialist_Opinion=@Advice_Specialist_Opinion  


      ,DIETARYADVICE=@DIETARYADVICE    


      ,RIGHT_dv = @RIGHT_dv    


      ,RIGHT_NV = @RIGHT_NV    


      ,RIGHT_COLOUR_VISION = @RIGHT_COLOUR_VISION    


      ,RIGHT_CORRECTION = @RIGHT_CORRECTION    


      ,LEFT_dv = @LEFT_dv    


      ,LEFT_NV = @LEFT_NV    


      ,LEFT_COLOUR_VISION = @LEFT_COLOUR_VISION    


      ,LEFT_CORRECTION = @LEFT_CORRECTION    


      ,[IMPRESSION_RECOMMENDATION] = @IMPRESSIONRECOMMENDATION    


      ,COLOUR_VISION = @COLOUR_VISION    


      ,TYPE1 = @TYPE1    


      ,TYPE2 = @TYPE2    


      ,ACTIVITY1 = @ACTIVITY1    


      ,ACTIVITY2 = @ACTIVITY2    


      ,TOTAL_KCALS1 = @TOTAL_KCALS1    


      ,TOTAL_KCALS2 = @TOTAL_KCALS2    


	  ,Heamogramnormal=@Heamogramnormal


      ,Heamogramempty=@Heamogramempty


      ,LipidEmpty=@LipidEmpty


      ,LipidNormal=@LipidNormal


      ,LFTEmpty=@LFTEmpty


      ,LipidOverallEmpty=@LipidOverallEmpty


      ,UrineNormal=@UrineNormal


      ,UrineEmpty=@UrineEmpty,


       Familyhistory=@Familyhistory


      ,ScoreCard=@ScoreCard


	  ,ScorePFT=@ScorePFT


	  ,ScoreChronic=@ScoreChronic


      ,ScoreExc=@ScoreExc


	  ,ScoreEcg=@ScoreEcg


	  ,ScoreFamHis=@ScoreFamHis


	  ,ScoreAduio=@ScoreAduio


      ,CompanyName=@CompanyName


	  ,DiagonizeDate=@DiagonizeDate	   


	  ,HtUnit=@HtUnit


	  ,plateletcount=@plateletcount


	    ,uricacid=@uricacid


	    ,gammagt=@gammagt


	    ,tsh=@tsh


	    ,psa=@psa


	    ,Vertigo=@Vertigo,PotentialHydrogen=@PotentialHydrogen,Hemoglobin_A1c_HbA1c=@Hemoglobin_A1c_HbA1c,HBSAg=@HBSAg,HIV=@HIV,T3=@T3,T4=@T4 


	    ,UrineLead=@UrineLead       


	    ,pBloodLead=@pBloodLead,SerumSodium=@SerumSodium,SerumPotassium=@SerumPotassium,SerumChloride=@SerumChloride,SerumCalcium=@SerumCalcium


	  -- NEW FIELDS UPDATE


	  ,Hepatitis_A=@Hepatitis_A


	  ,Hepatitis_B=@Hepatitis_B


	  ,BacFaeces_Consistency=@BacFaeces_Consistency


	  ,BacFaeces_Mucus=@BacFaeces_Mucus


	  ,BacFaeces_Leucocytes=@BacFaeces_Leucocytes


	  ,BacFaeces_Erythrocytes=@BacFaeces_Erythrocytes


	  ,BacFaeces_Parasites=@BacFaeces_Parasites


	  ,BacFaeces_Shigella=@BacFaeces_Shigella


	  ,BacFaeces_Campylobacter=@BacFaeces_Campylobacter


	  ,BacFaeces_Aeromonas=@BacFaeces_Aeromonas


	  ,BacUrine_Appearance=@BacUrine_Appearance


	  ,BacUrine_PusCells=@BacUrine_PusCells


	  ,BacUrine_Erythrocytes=@BacUrine_Erythrocytes


	  ,BacUrine_Bacteria=@BacUrine_Bacteria


	  ,BacUrine_YeastCells=@BacUrine_YeastCells


	  ,BacUrine_Culture=@BacUrine_Culture


	  ,BacUrine_CultureSensitivity=@BacUrine_CultureSensitivity


	  ,Stool_Colour=@Stool_Colour


	  ,Stool_FormConsistency=@Stool_FormConsistency


	  ,Stool_VisibleBlood=@Stool_VisibleBlood


	  ,Stool_OccultBlood=@Stool_OccultBlood


	  ,Stool_Reaction=@Stool_Reaction


	  ,Stool_ReducingSubstances=@Stool_ReducingSubstances


	  ,BacDysentery_Specimen=@BacDysentery_Specimen


	  ,BacDysentery_Consistency=@BacDysentery_Consistency


	  ,BacDysentery_Mucus=@BacDysentery_Mucus


	  ,BacDysentery_Culture=@BacDysentery_Culture


	  ,BacDysentery_GramStain=@BacDysentery_GramStain


	  ,BacDysentery_BiochemicalId=@BacDysentery_BiochemicalId


	  ,BacDysentery_AntibioticSusceptibility=@BacDysentery_AntibioticSusceptibility


	  ,BacDysentery_FinalReport=@BacDysentery_FinalReport


	  ,BioTyphoid_Specimen=@BioTyphoid_Specimen


	  ,BioTyphoid_Culture=@BioTyphoid_Culture


	  ,BioTyphoid_OrganismIsolated=@BioTyphoid_OrganismIsolated


	  ,BioTyphoid_Stain=@BioTyphoid_Stain


	  ,BioTyphoid_BiochemicalId=@BioTyphoid_BiochemicalId


	  ,BioTyphoid_Serotyping=@BioTyphoid_Serotyping


	  ,BioTyphoid_AntibioticSusceptibility=@BioTyphoid_AntibioticSusceptibility


	  ,BioTyphoid_FinalInterpretation=@BioTyphoid_FinalInterpretation,BUN=@BUN, VitaminD=@VitaminD, VitaminB12=@VitaminB12


 WHERE id = @id 


End    


Else IF @Task='InsertPart2'    


Begin    


INSERT INTO tbl_PersonalDetails    


           (Ref_No, Emp_Id, CompanyCode, [Year], DiagonizeDate, HtUnit, StaffId,


            BacFaeces_Consistency, BacFaeces_Mucus, BacFaeces_Leucocytes, BacFaeces_Erythrocytes,


            BacFaeces_Parasites, BacFaeces_Shigella, BacFaeces_Campylobacter, BacFaeces_Aeromonas,


            BacUrine_Appearance, BacUrine_PusCells, BacUrine_Erythrocytes, BacUrine_Bacteria,


            BacUrine_YeastCells, BacUrine_Culture, BacUrine_CultureSensitivity,


            Stool_Colour, Stool_FormConsistency, Stool_VisibleBlood, Stool_OccultBlood, Stool_Reaction, Stool_ReducingSubstances,


            BacDysentery_Specimen, BacDysentery_Consistency, BacDysentery_Mucus, BacDysentery_Culture,


            BacDysentery_GramStain, BacDysentery_BiochemicalId, BacDysentery_AntibioticSusceptibility, BacDysentery_FinalReport,


            BioTyphoid_Specimen, BioTyphoid_Culture, BioTyphoid_OrganismIsolated, BioTyphoid_Stain,


            BioTyphoid_BiochemicalId, BioTyphoid_Serotyping, BioTyphoid_AntibioticSusceptibility, BioTyphoid_FinalInterpretation)


     VALUES    


           (@Ref_No, @Emp_Id, @CompanyCode, @Year, @DiagonizeDate, @HtUnit, @StaffId,


            @BacFaeces_Consistency, @BacFaeces_Mucus, @BacFaeces_Leucocytes, @BacFaeces_Erythrocytes,


            @BacFaeces_Parasites, @BacFaeces_Shigella, @BacFaeces_Campylobacter, @BacFaeces_Aeromonas,


            @BacUrine_Appearance, @BacUrine_PusCells, @BacUrine_Erythrocytes, @BacUrine_Bacteria,


            @BacUrine_YeastCells, @BacUrine_Culture, @BacUrine_CultureSensitivity,


            @Stool_Colour, @Stool_FormConsistency, @Stool_VisibleBlood, @Stool_OccultBlood, @Stool_Reaction, @Stool_ReducingSubstances,


            @BacDysentery_Specimen, @BacDysentery_Consistency, @BacDysentery_Mucus, @BacDysentery_Culture,


            @BacDysentery_GramStain, @BacDysentery_BiochemicalId, @BacDysentery_AntibioticSusceptibility, @BacDysentery_FinalReport,


            @BioTyphoid_Specimen, @BioTyphoid_Culture, @BioTyphoid_OrganismIsolated, @BioTyphoid_Stain,


            @BioTyphoid_BiochemicalId, @BioTyphoid_Serotyping, @BioTyphoid_AntibioticSusceptibility, @BioTyphoid_FinalInterpretation)


End    


Else IF @Task='UpdatePart2'    


Begin    


UPDATE tbl_PersonalDetails    


   SET Ref_No=@Ref_No,    


       Emp_Id=@Emp_Id,    


       CompanyCode=@CompanyCode,


       [Year]=@Year,


       DiagonizeDate=@DiagonizeDate,


       HtUnit=@HtUnit,


       StaffId=@StaffId,


       BacFaeces_Consistency=@BacFaeces_Consistency,


       BacFaeces_Mucus=@BacFaeces_Mucus,


       BacFaeces_Leucocytes=@BacFaeces_Leucocytes,


       BacFaeces_Erythrocytes=@BacFaeces_Erythrocytes,


       BacFaeces_Parasites=@BacFaeces_Parasites,


       BacFaeces_Shigella=@BacFaeces_Shigella,


       BacFaeces_Campylobacter=@BacFaeces_Campylobacter,


       BacFaeces_Aeromonas=@BacFaeces_Aeromonas,


       BacUrine_Appearance=@BacUrine_Appearance,


       BacUrine_PusCells=@BacUrine_PusCells,


       BacUrine_Erythrocytes=@BacUrine_Erythrocytes,


       BacUrine_Bacteria=@BacUrine_Bacteria,


       BacUrine_YeastCells=@BacUrine_YeastCells,


       BacUrine_Culture=@BacUrine_Culture,


       BacUrine_CultureSensitivity=@BacUrine_CultureSensitivity,


       Stool_Colour=@Stool_Colour,


       Stool_FormConsistency=@Stool_FormConsistency,


       Stool_VisibleBlood=@Stool_VisibleBlood,


       Stool_OccultBlood=@Stool_OccultBlood,


       Stool_Reaction=@Stool_Reaction,


       Stool_ReducingSubstances=@Stool_ReducingSubstances,


       BacDysentery_Specimen=@BacDysentery_Specimen,


       BacDysentery_Consistency=@BacDysentery_Consistency,


       BacDysentery_Mucus=@BacDysentery_Mucus,


       BacDysentery_Culture=@BacDysentery_Culture,


       BacDysentery_GramStain=@BacDysentery_GramStain,


       BacDysentery_BiochemicalId=@BacDysentery_BiochemicalId,


       BacDysentery_AntibioticSusceptibility=@BacDysentery_AntibioticSusceptibility,


       BacDysentery_FinalReport=@BacDysentery_FinalReport,


       BioTyphoid_Specimen=@BioTyphoid_Specimen,


       BioTyphoid_Culture=@BioTyphoid_Culture,


       BioTyphoid_OrganismIsolated=@BioTyphoid_OrganismIsolated,


       BioTyphoid_Stain=@BioTyphoid_Stain,


       BioTyphoid_BiochemicalId=@BioTyphoid_BiochemicalId,


       BioTyphoid_Serotyping=@BioTyphoid_Serotyping,


       BioTyphoid_AntibioticSusceptibility=@BioTyphoid_AntibioticSusceptibility,


       BioTyphoid_FinalInterpretation=@BioTyphoid_FinalInterpretation,BUN=@BUN, VitaminD=@VitaminD, VitaminB12=@VitaminB12


 WHERE id = @id 


End    


Else If @Task = 'GetDetailsByRefNo'    


Begin    


 Select id,  


  Emp_Id    


     ,Marital_Status    


           ,Cigarettes    


           ,Bp_at_rest    


           ,Weight    


           ,Typhoid_Vaccination    


           ,Presenting_Complaints    


           ,AllergicTo    


           ,Defects_Disability    


           ,No_of_Childrens    


           ,Tobacco_snuff    


           ,Pulse_rate_at_rest    


           ,Blood_Group    


           ,TT_Injection    


           ,Present_Medications    


           ,Oral_Cavity    


           ,Lymph_Nodes    


           ,Diet    


           ,Alcohol    


           ,Height    


           ,BMI    


           ,De_Worming    


           ,Obstric_Menstrual_History    


           ,Tuning_Fork_Test    


           ,Pallor    


           ,FATHER_ASTHMA    


           ,FATHER_HYPERTENSION    


           ,FATHER_DIABETES    


           ,FATHER_HEART_DISEASE    


           ,FATHER_EPILEPSY    


           ,FATHER_CANCER    


           ,FATHER_STROKE    


           ,MOTHER_ASTHMA    


           ,MOTHER_HYPERTENSION    


           ,MOTHER_DIABETES    


           ,MOTHER_HEART_DISEASE    


           ,MOTHER_EPILEPSY    


           ,MOTHER_CANCER    


           ,MOTHER_STROKE    


           ,BROTHER_ASTHMA    


           ,BROTHER_HYPERTENSION    


           ,BROTHER_DIABETES    


           ,BROTHER_HEART_DISEASE    


           ,BROTHER_EPILEPSY    


           ,BROTHER_CANCER    


           ,BROTHER_STROKE    


           ,SISTER_ASTHMA    


           ,SISTER_HYPERTENSION    


           ,SISTER_DIABETES    


           ,SISTER_HEART_DISEASE    


           ,SISTER_EPILEPSY    


           ,SISTER_CANCER    


           ,SISTER_STROKE    


           ,Heamogram    


           ,Total_WBC    


           ,VDRL    


           ,Salmonella_typhi_O    


           ,Salmonella_typhi_H    


           ,Salmonella_typhi_AH    


           ,Salmonella_typhi_BH    


           ,Neutrophils    


           ,Lymphocytes    


           ,Eosinophils    


           ,Basiphil    


           ,Monocytes    


           ,Red_Blood_Cells    


           ,P_C_V    


           ,M_C_V    


           ,M_C_H    


           ,M_C_H_C    


           ,E_S_R_1hour    


           ,BLOOD_SUGAR_RANDOM    


           ,SerumCreatinine    


           ,Urea    


           ,BLOOD_SUGAR_FASTING    


           ,TOTAL_CHOLESTROL    


           ,HDL_CHOLESTROL    


           ,VLDL  


           ,LDH  


           ,TRIGLYCERIDERS    


           ,LDL_CHOLESTROL    


           ,CHOLESTROL_RATIO    


           ,S_BILIRUBIN    


           ,SGPT    


           ,TOTAL_PROTEIN    


           ,GLOBULIN    


           ,SGOT    


           ,SAP    


           ,LFT_ALBUMIN    


           ,AG_RATIO    


           ,Colour    


           ,Appearance    


           ,Reaction    


           ,ALBUMIN    


           ,SUGAR    


           ,Micro_PUS_Cell    


           ,Micro_EPITHELIAL_CELLS    


           ,Micro_RBC_CAST    


           ,Micro_CRYSTALS    


           ,Micro_OTHERS    


           ,Stool_PUS_CELL    


           ,Stool_RBCS    


           ,Stool_MUCUS    


           ,Stool_TROPHOZOITES    


           ,Stool_OVA    


           ,Stool_CYST    


           ,Stool_MICRO_ORGANISM    


           ,Stool_Others    


           ,Stool_CULTURE_and_SENSITIVITY    


           ,RESPIRATORY_SYSTEM    


           ,CARDIO_VASCULAR_SYSTEM    


           ,CENTRAL_NERVOUS_SYSTEM    


           ,ABDOMEN    


           ,SKIN    


           ,ECG    


           ,PFT    


           ,AUDIO    


           ,XRAY    


           ,Refer_To_Eye_pecialist_of_DV_Correction    


           ,Decrease_Stress_With_Relaxation_Excercise    


           ,Avoid_Spicy_Oliy_Foods    


           ,Drink_Plenty_Of_Fluids    


           ,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol    


           ,Maintain_Healthy_Weight    


           ,Eat_Nutritious_And_Balanced_Diet   


           ,Advice_Specialist_Opinion 


           ,DIETARYADVICE               


           ,RIGHT_dv    


           ,RIGHT_NV    


           ,RIGHT_COLOUR_VISION    


           ,RIGHT_CORRECTION    


           ,LEFT_dv    


           ,LEFT_NV    


           ,LEFT_COLOUR_VISION    


           ,LEFT_CORRECTION    


           ,IMPRESSION_RECOMMENDATION    


           ,COLOUR_VISION    


           ,TYPE1    


           ,TYPE2    


           ,ACTIVITY1    


           ,ACTIVITY2    


           ,TOTAL_KCALS1    


           ,TOTAL_KCALS2 


           ,Heamogramnormal  


           ,Heamogramempty  


           ,LipidEmpty 


           ,LipidNormal 


           ,LFTEmpty 


           ,LipidOverallEmpty 


           ,UrineNormal 


           ,UrineEmpty


           ,Familyhistory


           ,CompanyName


		   ,CompanyCode


		   ,ScoreCard	


		   ,ScorePFT	


		   ,ScoreChronic	


		   ,ScoreExc


		   ,ScoreFamHis	


		   ,ScoreAduio


		   ,ScoreEcg	


		   ,Year


		   ,StaffId


		   ,HtUnit,DiagonizeDate


		   ,plateletcount


		   ,uricacid


		    ,gammagt


		    ,tsh


		    ,psa,Vertigo,PotentialHydrogen,Hemoglobin_A1c_HbA1c,HBSAg,HIV,T3,T4 


		    ,UrineLead      


		    ,pBloodLead,SerumSodium,SerumPotassium,SerumChloride,SerumCalcium


		   -- NEW SELECT FIELDS


		   ,Hepatitis_A,Hepatitis_B


		   ,BacFaeces_Consistency,BacFaeces_Mucus,BacFaeces_Leucocytes,BacFaeces_Erythrocytes


		   ,BacFaeces_Parasites,BacFaeces_Shigella,BacFaeces_Campylobacter,BacFaeces_Aeromonas


		   ,BacUrine_Appearance,BacUrine_PusCells,BacUrine_Erythrocytes,BacUrine_Bacteria


		   ,BacUrine_YeastCells,BacUrine_Culture,BacUrine_CultureSensitivity


		   ,Stool_Colour,Stool_FormConsistency,Stool_VisibleBlood,Stool_OccultBlood,Stool_Reaction,Stool_ReducingSubstances


		   ,BacDysentery_Specimen,BacDysentery_Consistency,BacDysentery_Mucus,BacDysentery_Culture


		   ,BacDysentery_GramStain,BacDysentery_BiochemicalId,BacDysentery_AntibioticSusceptibility,BacDysentery_FinalReport


		   ,BioTyphoid_Specimen,BioTyphoid_Culture,BioTyphoid_OrganismIsolated,BioTyphoid_Stain


		   ,BioTyphoid_BiochemicalId,BioTyphoid_Serotyping,BioTyphoid_AntibioticSusceptibility,BioTyphoid_FinalInterpretation,BUN,VitaminD,VitaminB12


from tbl_PersonalDetails where Ref_No=@Ref_No and datepart(m,[Year])= datepart(m,@Year) and datepart(yyyy,[Year])= datepart(yyyy,@Year) and CompanyCode=@CompanyCode        


End    


Else If @Task = 'GetDetailsByEmpId'    


Begin    


  


 Select  id,  


		    Ref_No    


		   ,Marital_Status    


           ,Cigarettes    


           ,Bp_at_rest    


           ,Weight    


           ,Typhoid_Vaccination    


           ,Presenting_Complaints    


           ,AllergicTo    


           ,Defects_Disability    


           ,No_of_Childrens    


    ,Tobacco_snuff    


           ,Pulse_rate_at_rest    


           ,Blood_Group    


           ,TT_Injection    


           ,Present_Medications    


           ,Oral_Cavity    


           ,Lymph_Nodes    


           ,Diet    


           ,Alcohol    


           ,Height    


           ,BMI    


           ,De_Worming    


           ,Obstric_Menstrual_History    


           ,Tuning_Fork_Test    


           ,Pallor    


           ,FATHER_ASTHMA    


           ,FATHER_HYPERTENSION    


           ,FATHER_DIABETES    


           ,FATHER_HEART_DISEASE    


           ,FATHER_EPILEPSY    


           ,FATHER_CANCER    


           ,FATHER_STROKE    


           ,MOTHER_ASTHMA    


           ,MOTHER_HYPERTENSION    


           ,MOTHER_DIABETES    


           ,MOTHER_HEART_DISEASE    


           ,MOTHER_EPILEPSY    


           ,MOTHER_CANCER    


           ,MOTHER_STROKE    


           ,BROTHER_ASTHMA    


           ,BROTHER_HYPERTENSION    


           ,BROTHER_DIABETES    


           ,BROTHER_HEART_DISEASE    


           ,BROTHER_EPILEPSY    


           ,BROTHER_CANCER    


           ,BROTHER_STROKE    


           ,SISTER_ASTHMA    


           ,SISTER_HYPERTENSION    


           ,SISTER_DIABETES    


           ,SISTER_HEART_DISEASE    


           ,SISTER_EPILEPSY    


           ,SISTER_CANCER    


           ,SISTER_STROKE    


           ,Heamogram    


           ,Total_WBC    


           ,VDRL    


           ,Salmonella_typhi_O    


           ,Salmonella_typhi_H    


           ,Salmonella_typhi_AH    


           ,Salmonella_typhi_BH    


           ,Neutrophils    


           ,Lymphocytes    


           ,Eosinophils    


           ,Basiphil    


           ,Monocytes    


           ,Red_Blood_Cells    


           ,P_C_V    


           ,M_C_V    


           ,M_C_H    


           ,M_C_H_C    


           ,E_S_R_1hour    


           ,BLOOD_SUGAR_RANDOM    


           ,SerumCreatinine    


           ,Urea    


           ,BLOOD_SUGAR_FASTING    


           ,TOTAL_CHOLESTROL    


           ,HDL_CHOLESTROL    


           ,VLDL  


           ,LDH  


           ,TRIGLYCERIDERS    


           ,LDL_CHOLESTROL    


           ,CHOLESTROL_RATIO    


           ,S_BILIRUBIN    


           ,SGPT    


           ,TOTAL_PROTEIN    


           ,GLOBULIN    


           ,SGOT    


           ,SAP    


           ,LFT_ALBUMIN    


           ,AG_RATIO    


           ,Colour    


           ,Appearance    


           ,Reaction    


           ,ALBUMIN    


           ,SUGAR    


           ,Micro_PUS_Cell    


           ,Micro_EPITHELIAL_CELLS    


           ,Micro_RBC_CAST    


           ,Micro_CRYSTALS    


           ,Micro_OTHERS    


           ,Stool_PUS_CELL    


           ,Stool_RBCS    


           ,Stool_MUCUS    


           ,Stool_TROPHOZOITES    


           ,Stool_OVA    


           ,Stool_CYST    


           ,Stool_MICRO_ORGANISM    


           ,Stool_Others    


           ,Stool_CULTURE_and_SENSITIVITY    


           ,RESPIRATORY_SYSTEM    


           ,CARDIO_VASCULAR_SYSTEM    


           ,CENTRAL_NERVOUS_SYSTEM    


           ,ABDOMEN    


           ,SKIN    


           ,ECG    


           ,PFT    


           ,AUDIO    


           ,XRAY    


           ,Refer_To_Eye_pecialist_of_DV_Correction    


           ,Decrease_Stress_With_Relaxation_Excercise    


           ,Avoid_Spicy_Oliy_Foods    


           ,Drink_Plenty_Of_Fluids    


           ,Stop_Smoking_and_Consuming_Too_Much_Of_Alcohol    


           ,Maintain_Healthy_Weight    


           ,Eat_Nutritious_And_Balanced_Diet  


           ,Advice_Specialist_Opinion  


           ,DIETARYADVICE     


           ,RIGHT_dv    


           ,RIGHT_NV    


           ,RIGHT_COLOUR_VISION    


           ,RIGHT_CORRECTION    


           ,LEFT_dv    


           ,LEFT_NV    


           ,LEFT_COLOUR_VISION    


           ,LEFT_CORRECTION    


          ,IMPRESSION_RECOMMENDATION    


           ,COLOUR_VISION    


           ,TYPE1    


           ,TYPE2    


           ,ACTIVITY1    


           ,ACTIVITY2    


           ,TOTAL_KCALS1    


           ,TOTAL_KCALS2 


           ,Heamogramnormal  


           ,Heamogramempty  


           ,LipidEmpty 


           ,LipidNormal 


           ,LFTEmpty 


           ,LipidOverallEmpty 


           ,UrineNormal 


           ,UrineEmpty 


           ,Familyhistory 


           ,ScoreCard	


		   ,ScorePFT	


		   ,ScoreChronic	


		   ,ScoreExc	


		   ,ScoreEcg


		   ,ScoreFamHis	


		   ,ScoreAduio


           ,CompanyName


		   ,CompanyCode


		   ,Year 


		   ,StaffId


		   ,HtUnit,DiagonizeDate


		   ,plateletcount


		   ,uricacid


		    ,gammagt


		    ,tsh


		    ,psa,Vertigo,PotentialHydrogen,Hemoglobin_A1c_HbA1c,HBSAg,HIV,T3,T4


		    ,UrineLead      


		    ,pBloodLead,SerumSodium,SerumPotassium,SerumChloride,SerumCalcium


		   -- NEW SELECT FIELDS


		   ,Hepatitis_A,Hepatitis_B


		   ,BacFaeces_Consistency,BacFaeces_Mucus,BacFaeces_Leucocytes,BacFaeces_Erythrocytes


		   ,BacFaeces_Parasites,BacFaeces_Shigella,BacFaeces_Campylobacter,BacFaeces_Aeromonas


		   ,BacUrine_Appearance,BacUrine_PusCells,BacUrine_Erythrocytes,BacUrine_Bacteria


		   ,BacUrine_YeastCells,BacUrine_Culture,BacUrine_CultureSensitivity


		   ,Stool_Colour,Stool_FormConsistency,Stool_VisibleBlood,Stool_OccultBlood,Stool_Reaction,Stool_ReducingSubstances


		   ,BacDysentery_Specimen,BacDysentery_Consistency,BacDysentery_Mucus,BacDysentery_Culture


		   ,BacDysentery_GramStain,BacDysentery_BiochemicalId,BacDysentery_AntibioticSusceptibility,BacDysentery_FinalReport


		   ,BioTyphoid_Specimen,BioTyphoid_Culture,BioTyphoid_OrganismIsolated,BioTyphoid_Stain


		   ,BioTyphoid_BiochemicalId,BioTyphoid_Serotyping,BioTyphoid_AntibioticSusceptibility,BioTyphoid_FinalInterpretation,BUN,VitaminD,VitaminB12


from tbl_PersonalDetails where Emp_Id=@Emp_Id and datepart(m,[Year])= datepart(m,@Year) and datepart(yyyy,[Year])= datepart(yyyy,@Year) and CompanyCode=@CompanyCode        


End


else if @Task='ExportExcel'


Begin


select * from tbl_PersonalDetails


End