-- =========================================================================================
-- SQL Migration & Procedures Script for Lab Reports 3, 4, 5, 6
-- =========================================================================================

-- 1. ALTER TABLE: Add columns for Bacteriological Testing for Dysentery & Biological Testing for Typhoid
-- =========================================================================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[tbl_PersonalDetails]') AND name = 'BacDysentery_Specimen')
BEGIN
    ALTER TABLE [dbo].[tbl_PersonalDetails] ADD
        -- Bacteriological testing for Dysentery (Report 5)
        [BacDysentery_Specimen] [nvarchar](100) NULL,
        [BacDysentery_Consistency] [nvarchar](100) NULL,
        [BacDysentery_Mucus] [nvarchar](100) NULL,
        [BacDysentery_Culture] [nvarchar](100) NULL,
        [BacDysentery_GramStain] [nvarchar](100) NULL,
        [BacDysentery_BiochemicalId] [nvarchar](100) NULL,
        [BacDysentery_AntibioticSusceptibility] [nvarchar](100) NULL,
        [BacDysentery_FinalReport] [nvarchar](255) NULL,
        
        -- Biological testing for Typhoid (Report 6)
        [BioTyphoid_Specimen] [nvarchar](100) NULL,
        [BioTyphoid_Culture] [nvarchar](100) NULL,
        [BioTyphoid_OrganismIsolated] [nvarchar](100) NULL,
        [BioTyphoid_Stain] [nvarchar](100) NULL,
        [BioTyphoid_BiochemicalId] [nvarchar](100) NULL,
        [BioTyphoid_Serotyping] [nvarchar](100) NULL,
        [BioTyphoid_AntibioticSusceptibility] [nvarchar](100) NULL,
        [BioTyphoid_FinalInterpretation] [nvarchar](255) NULL;
    PRINT 'Successfully added 16 columns for Dysentery and Typhoid to tbl_PersonalDetails.';
END
ELSE
BEGIN
    PRINT 'Columns already exist in tbl_PersonalDetails.';
END
GO

-- =========================================================================================
-- 2. SELECT QUERIES for XSD DataSets (Lab Reports 3, 4, 5, 6)
-- =========================================================================================

-- Lab Report 3 (Bacteriological Testing of Faeces):
/*
SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
       a.BacFaeces_Consistency, a.BacFaeces_Mucus, a.BacFaeces_Leucocytes, a.BacFaeces_Erythrocytes, a.BacFaeces_Parasites, a.BacFaeces_Shigella, a.BacFaeces_Campylobacter, a.BacFaeces_Aeromonas
FROM tbl_PersonalDetails AS a INNER JOIN
     tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode)
*/

-- Lab Report 4 (Bacteriological Testing of Urine):
/*
SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
       a.BacUrine_Appearance, a.BacUrine_PusCells, a.BacUrine_Erythrocytes, a.BacUrine_Bacteria, a.BacUrine_YeastCells, a.BacUrine_Culture, a.BacUrine_CultureSensitivity
FROM tbl_PersonalDetails AS a INNER JOIN
     tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode)
*/

-- Lab Report 5 (Bacteriological Testing for Dysentery):
/*
SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
       a.BacDysentery_Specimen, a.BacDysentery_Consistency, a.BacDysentery_Mucus, a.BacDysentery_Culture, a.BacDysentery_GramStain, a.BacDysentery_BiochemicalId, a.BacDysentery_AntibioticSusceptibility, a.BacDysentery_FinalReport
FROM tbl_PersonalDetails AS a INNER JOIN
     tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode)
*/

-- Lab Report 6 (Biological Testing for Typhoid):
/*
SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
       a.BioTyphoid_Specimen, a.BioTyphoid_Culture, a.BioTyphoid_OrganismIsolated, a.BioTyphoid_Stain, a.BioTyphoid_BiochemicalId, a.BioTyphoid_Serotyping, a.BioTyphoid_AntibioticSusceptibility, a.BioTyphoid_FinalInterpretation
FROM tbl_PersonalDetails AS a INNER JOIN
     tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode)
*/

-- =========================================================================================
-- 3. STORED PROCEDURES (GetLabReport3, 4, 5, 6)
-- =========================================================================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLabReport3_SP')
    DROP PROCEDURE [dbo].[GetLabReport3_SP]
GO
CREATE PROCEDURE [dbo].[GetLabReport3_SP]
    @Year DATETIME,
    @Emp_Id NVARCHAR(100),
    @CompanyCode NVARCHAR(100)
AS
BEGIN
    SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
           a.BacFaeces_Consistency, a.BacFaeces_Mucus, a.BacFaeces_Leucocytes, a.BacFaeces_Erythrocytes, a.BacFaeces_Parasites, a.BacFaeces_Shigella, a.BacFaeces_Campylobacter, a.BacFaeces_Aeromonas
    FROM tbl_PersonalDetails AS a INNER JOIN
         tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
    WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode);
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLabReport4_SP')
    DROP PROCEDURE [dbo].[GetLabReport4_SP]
GO
CREATE PROCEDURE [dbo].[GetLabReport4_SP]
    @Year DATETIME,
    @Emp_Id NVARCHAR(100),
    @CompanyCode NVARCHAR(100)
AS
BEGIN
    SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
           a.BacUrine_Appearance, a.BacUrine_PusCells, a.BacUrine_Erythrocytes, a.BacUrine_Bacteria, a.BacUrine_YeastCells, a.BacUrine_Culture, a.BacUrine_CultureSensitivity
    FROM tbl_PersonalDetails AS a INNER JOIN
         tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
    WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode);
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLabReport5_SP')
    DROP PROCEDURE [dbo].[GetLabReport5_SP]
GO
CREATE PROCEDURE [dbo].[GetLabReport5_SP]
    @Year DATETIME,
    @Emp_Id NVARCHAR(100),
    @CompanyCode NVARCHAR(100)
AS
BEGIN
    SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
           a.BacDysentery_Specimen, a.BacDysentery_Consistency, a.BacDysentery_Mucus, a.BacDysentery_Culture, a.BacDysentery_GramStain, a.BacDysentery_BiochemicalId, a.BacDysentery_AntibioticSusceptibility, a.BacDysentery_FinalReport
    FROM tbl_PersonalDetails AS a INNER JOIN
         tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
    WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode);
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLabReport6_SP')
    DROP PROCEDURE [dbo].[GetLabReport6_SP]
GO
CREATE PROCEDURE [dbo].[GetLabReport6_SP]
    @Year DATETIME,
    @Emp_Id NVARCHAR(100),
    @CompanyCode NVARCHAR(100)
AS
BEGIN
    SELECT b.Ref_No, b.CompanyName, b.CompanyCode, b.Age, b.Emp_ID, b.Plant, b.Department, b.Grade, b.LastName, b.Sex, b.Agent, b.Photo, b.experience, CONVERT(nvarchar(10), a.DiagonizeDate, 103) AS Reportdate,
           a.BioTyphoid_Specimen, a.BioTyphoid_Culture, a.BioTyphoid_OrganismIsolated, a.BioTyphoid_Stain, a.BioTyphoid_BiochemicalId, a.BioTyphoid_Serotyping, a.BioTyphoid_AntibioticSusceptibility, a.BioTyphoid_FinalInterpretation
    FROM tbl_PersonalDetails AS a INNER JOIN
         tbl_EmployeeMaster AS b ON a.Ref_No = b.Ref_No AND a.Emp_id = b.Emp_ID AND a.CompanyCode = b.CompanyCode AND a.CompanyName = b.CompanyName
    WHERE (DATEPART(m, b.Year) = DATEPART(m, @Year)) AND (DATEPART(yyyy, b.Year) = DATEPART(yyyy, @Year)) AND (b.Emp_ID = @Emp_Id) AND (b.CompanyCode = @CompanyCode);
END
GO
