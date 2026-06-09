/*Assignment 1*/
SELECT
    p.FullName AS ProviderName,
    d.Name AS DepartmentName,
    COUNT(e.EncounterID) AS TotalEncounters,
    RANK() OVER (ORDER BY COUNT(e.EncounterID) DESC) AS ProviderRank
FROM Provider p
JOIN Encounter e 
    ON e.ProviderId = p.ProviderId
JOIN Department d 
    ON d.DepartmentId = p.DepartmentId
GROUP BY 
    p.ProviderId,
    p.FullName,
    d.Name
ORDER BY TotalEncounters DESC;
/*Assignment 2*/
ALTER TABLE Insurance
ADD 
    ValidFrom DATETIME2 GENERATED ALWAYS AS ROW START HIDDEN
        CONSTRAINT DF_Insurance_ValidFrom DEFAULT SYSUTCDATETIME(),

    ValidTo DATETIME2 GENERATED ALWAYS AS ROW END HIDDEN
        CONSTRAINT DF_Insurance_ValidTo DEFAULT '9999-12-31 23:59:59.9999999',
    PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo);

ALTER TABLE Insurance
SET (
    SYSTEM_VERSIONING = ON 
	(HISTORY_TABLE = dbo.InsuranceHistory)
);

UPDATE Insurance
SET Payer = 'ICICI Lombard'
WHERE PatientID = 7;

SELECT
    InsuranceID,
    Payer,
    PolicyNumber,
    ValidFrom,
    ValidTo
FROM Insurance
FOR SYSTEM_TIME ALL
WHERE PatientID = 7
ORDER BY ValidFrom;

select * from Insurance

/*Assignment 3*/
CREATE VIEW vw_BillingClaims AS
SELECT 
    c.ClaimId,
    c.EncounterId,
    c.InsuranceId,
    c.BilledAmount,
    c.ReimbursedAmt,
    c.Status
FROM Claim c;

select * from vw_BillingClaims;

create or alter procedure usp_MonthlyClaimReport
as begin
select Status as ClaimStatus,
count(*) as TotalClaims,
sum(BilledAmount) as TotalBilledAmount,
Sum(ISNULL(ReimbursedAmt,0)) as TotalReimbursedAmt,
sum(BilledAmount-isnull(ReimbursedAmt,0)) as OutstandingAmount,
rank() over(order by sum(BilledAmount-isnull(ReimbursedAmt,0)) desc ) as Rank1
from vw_BillingClaims
Group by Status
order by Rank1;
end;
exec usp_MonthlyClaimReport

 /*Assignment 4 */
CREATE PROCEDURE sp_ExecutiveDashboard1
AS
BEGIN
	SELECT COUNT(p.PatientId) AS TotalActivePatients
    FROM Patient p
    WHERE p.IsActive = 1
	SELECT AVG(DATEDIFF(DAY, AdmitDate, DischargeDate)) AS AvgLov
    FROM Encounter
    WHERE DischargeDate IS NOT NULL
	SELECT COUNT(*) AS DeniedClaim
    FROM Claim
    WHERE Status = 'Denied';
END;
exec sp_ExecutiveDashboard1

  
    
select * from Patient;

/*Assignment 5*/
CREATE OR ALTER PROCEDURE usp_ReadmissionAnalytics
    @WithinDays INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    WITH VisitData AS
    (
        SELECT 
            PatientId,
            EncounterId,
            AdmitDate,
            LAG(DischargeDate) 
                OVER (PARTITION BY PatientId ORDER BY AdmitDate) 
                AS PreviousDischarge
        FROM Encounter
    )
    SELECT 
        PatientId,
        EncounterId,
        DATEDIFF(DAY, PreviousDischarge, AdmitDate) AS DaysSincePreviousVisit
    FROM VisitData
    WHERE PreviousDischarge IS NOT NULL
AND PreviousDischarge <= AdmitDate
AND DATEDIFF(DAY, PreviousDischarge, AdmitDate) <= @WithinDays;

END;

EXEC usp_ReadmissionAnalytics 30;

CREATE OR ALTER PROCEDURE usp_HighRiskPatients
AS
BEGIN
    SET NOCOUNT ON;
	SELECT  p.PatientId,p.FullName,COUNT(*) AS TotalAdmissions
    FROM Patient p
    JOIN Encounter e
        ON p.PatientId = e.PatientId
    GROUP BY p.PatientId, p.FullName
    HAVING COUNT(*) >= 3;
END;

EXEC usp_HighRiskPatients;

CREATE OR ALTER PROCEDURE usp_ProviderWorkload
AS
BEGIN
    SET NOCOUNT ON;
SELECT 
     p.ProviderId,p.FullName,COUNT(e.EncounterId) AS TotalEncounters
FROM Provider p
    LEFT JOIN Encounter e
        ON p.ProviderId = e.ProviderId
    GROUP BY p.ProviderId, p.FullName
    ORDER BY TotalEncounters DESC;
END;

EXEC usp_ProviderWorkload;

CREATE OR ALTER PROCEDURE usp_RevenueAnalysis
AS
BEGIN
    SET NOCOUNT ON;
SELECT 
        SUM(BilledAmount) AS TotalBilled,SUM(ISNULL(ReimbursedAmt, 0)) AS TotalReimbursed,SUM(BilledAmount - ISNULL(ReimbursedAmt, 0)) AS OutstandingAmount
    FROM Claim;
END;

EXEC usp_RevenueAnalysis;

/*Assignment 6*/
create or alter Procedure usp_ClinicalTeam
as begin
CREATE VIEW vw_Clinical AS
SELECT 
    d.DiagnosisId,
    d.Description,
    d.DiagnosedOn,
    e.EncounterId,
    e.PatientId,
    e.AdmitDate,
    e.EncounterType,
    e.DischargeDate
FROM Diagnosis d
JOIN Encounter e 
    ON d.EncounterId = e.EncounterId;
create or alter Procedure usp_ClinicalTeam
as begin
select * from vw_Clinical
end
create view vw_Billing as 
select c.ClaimId,
	c.EncounterId,
	c.ReimbursedAmt,
	c.Status
	from Claim c
create or alter Procedure usp_BillingTeam
as begin
select * from vw_Billing
end
create view vw_Analytics_DeId as
select case 
	when datediff(year,p.DateOfBirth,getdate())<18 then '0-17'
	when datediff(year,p.DateOfBirth,getdate())<65 then '18-64'
	else '65+'
	end as AgeBand,
	e.EncounterType
	from Patient p join Encounter e 
	on p.PatientId=e.PatientId
create or alter Procedure usp_AnalyticsTeam
as begin
select * from vw_Analytics_DeId
end

select * from Encounter
