using CareBridge.PerformanceLab.Models;
using CareBridge.PerformanceLab.Models.DTO;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

while (true)
{
    Console.Clear();

    Console.WriteLine("=================================");
    Console.WriteLine(" CAREBRIDGE PERFORMANCE LAB");
    Console.WriteLine("=================================");
    Console.WriteLine();

    Console.WriteLine("1. View Patient");
    Console.WriteLine("2. View Patient Encounters");
    Console.WriteLine("3. Simulate N+1 Problem");
    Console.WriteLine("4. Eager Loading Demo");
    Console.WriteLine("5. Explicit Loading Demo");
    Console.WriteLine("6. AsNoTracking Demo");
    Console.WriteLine("7. Exit");
    Console.WriteLine("8. Revenue At Risk Dashboard"); 

    Console.WriteLine();
    Console.Write("Choose Option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowPatient();
            break;

        case "2":
            ShowEncounters();
            break;

        case "3":
            SimulateNPlusOne();
            break;

        case "4":
            EagerLoadingDemo();
            break;

        case "5":
            ExplicitLoadingDemo();
            break;

        case "6":
            AsNoTrackingDemo();
            break;

        case "7":
            return;

        case "8":
            RevenueAtRiskDashboard();
            break;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
}


static void ShowPatient()
{
    using var db = new CareBridgeContext();

    var patient = db.Patients
        .FirstOrDefault(p => p.Mrn == "MRN999999");

    if (patient == null)
    {
        Console.WriteLine("Patient not found.");
        return;
    }

    Console.WriteLine("\nPATIENT DETAILS");
    Console.WriteLine("----------------------------");

    Console.WriteLine($"Patient Id : {patient.PatientId}");
    Console.WriteLine($"MRN        : {patient.Mrn}");
    Console.WriteLine($"Name       : {patient.FullName}");
    Console.WriteLine($"City       : {patient.City}");
}



static void ShowEncounters()
{
    using var db = new CareBridgeContext();

    var patient = db.Patients
        .FirstOrDefault(p => p.Mrn == "MRN999999");

    if (patient == null) return;

    var encounters = db.Encounters
        .Where(e => e.PatientId == patient.PatientId)
        .ToList();

    Console.WriteLine($"\nEncounters: {encounters.Count}");
}


static void SimulateNPlusOne()
{
    using var db = new CareBridgeContext();

    var patient = db.Patients
        .FirstOrDefault(p => p.Mrn == "MRN999999");

    if (patient == null) return;

    var stopwatch = Stopwatch.StartNew();

    var encounters = db.Encounters
        .Where(e => e.PatientId == patient.PatientId)
        .ToList();

    int totalClaims = 0;

    foreach (var encounter in encounters)
    {
        var claims = db.Claims
            .Where(c => c.EncounterId == encounter.EncounterId)
            .ToList();

        totalClaims += claims.Count;
    }

    stopwatch.Stop();

    Console.WriteLine($"Claims Loaded: {totalClaims}");
    Console.WriteLine($"Queries: {encounters.Count + 2}");
    Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");
}



static void EagerLoadingDemo()
{
    using var db = new CareBridgeContext();

    var stopwatch = Stopwatch.StartNew();

    var patient = db.Patients
        .Include(p => p.Encounters)
        .ThenInclude(e => e.Claims)
        .FirstOrDefault(p => p.Mrn == "MRN999999");

    stopwatch.Stop();

    if (patient == null) return;

    Console.WriteLine($"Claims: {patient.Encounters.SelectMany(e => e.Claims).Count()}");
    Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");
}



static void ExplicitLoadingDemo()
{
    using var db = new CareBridgeContext();

    var patient = db.Patients
        .FirstOrDefault(p => p.Mrn == "MRN999999");

    if (patient == null) return;

    db.Entry(patient)
      .Collection(p => p.Encounters)
      .Load();

    Console.WriteLine($"Encounters: {patient.Encounters.Count}");
}



static void AsNoTrackingDemo()
{
    using var db = new CareBridgeContext();

    var claims = db.Claims
        .AsNoTracking()
        .ToList();

    Console.WriteLine($"Claims Loaded: {claims.Count}");
    Console.WriteLine($"Tracked Entities: {db.ChangeTracker.Entries().Count()}");
}


static void RevenueAtRiskDashboard()
{
    using var db = new CareBridgeContext();

    var stopwatch = Stopwatch.StartNew();

    var summary = db.Claims
        .AsNoTracking()
        .GroupBy(c => c.Status)
        .Select(g => new ClaimsSummaryDTO
        {
            Status = g.Key,
            ClaimCount = g.Count(),
            TotalBilled = g.Sum(c => c.BilledAmount),
            TotalReimbursed = g.Sum(c => c.ReimbursedAmt),
            Gap = g.Sum(c => c.BilledAmount) - g.Sum(c => c.ReimbursedAmt)
        })
        .ToList();

    var revenueAtRisk = db.Claims
        .AsNoTracking()
        .Where(c => c.Status != "Paid")
        .Sum(c => c.BilledAmount);

    stopwatch.Stop();

    Console.WriteLine("\nREVENUE-AT-RISK DASHBOARD");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine($"{"Status",-12} {"Claims",-10} {"Billed",-12} {"Reimbursed",-15} {"Gap",-10}");

    foreach (var item in summary)
    {
        Console.WriteLine(
            $"{item.Status,-12} {item.ClaimCount,-10} {item.TotalBilled,-12:F2} {item.TotalReimbursed,-15:F2} {item.Gap,-10:F2}");
    }

    Console.WriteLine("------------------------------------------------------------");

    Console.WriteLine($"REVENUE AT RISK (not Paid) : {revenueAtRisk:F2}");
    Console.WriteLine($"Tracked Entities : {db.ChangeTracker.Entries().Count()}");
    Console.WriteLine($"Elapsed Time : {stopwatch.ElapsedMilliseconds} ms");
}
