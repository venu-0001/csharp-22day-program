using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using CareBridge.PerformanceLab.Models;

namespace CartesianExplosionDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("------ CARTESIAN EXPLOSION DEMO ------\n");

            CartesianExplosionDemo();
            Console.WriteLine("\n--------------------------------------\n");
            SplitQueryDemo();
        }

       
        public static void CartesianExplosionDemo()
        {
            using (var context = new CareBridgeContext())
            {
                var stopwatch = Stopwatch.StartNew();

                var patient = context.Patients
                    .AsNoTracking()
                    .Include(p => p.Encounters)
                        .ThenInclude(e => e.Diagnoses)
                    .Include(p => p.Encounters)
                        .ThenInclude(e => e.Claims)
                    .FirstOrDefault(p => p.Mrn == "MRN888888");

                stopwatch.Stop();

                
                var encounters = patient?.Encounters.Count ?? 0;
                var diagnoses = patient?.Encounters.SelectMany(e => e.Diagnoses).Count();
                var claims = patient?.Encounters.SelectMany(e => e.Claims).Count();

                Console.WriteLine("SINGLE QUERY (Default Include)");
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Encounters : {encounters}");
                Console.WriteLine($"Diagnoses  : {diagnoses}");
                Console.WriteLine($"Claims     : {claims}");
                Console.WriteLine($"Elapsed Time: {stopwatch.ElapsedMilliseconds} ms");

                Console.WriteLine("\nProfiler Insight:");
                Console.WriteLine("SQL Statements: 1");
                Console.WriteLine("Rows Returned : ~900 (100 * 3 * 3)");
            }
        }

        
        public static void SplitQueryDemo()
        {
            using (var context = new CareBridgeContext())
            {
                var stopwatch = Stopwatch.StartNew();

                var patient = context.Patients
                    .AsNoTracking()
                    .Include(p => p.Encounters)
                        .ThenInclude(e => e.Diagnoses)
                    .Include(p => p.Encounters)
                        .ThenInclude(e => e.Claims)
                    .AsSplitQuery() 
                    .FirstOrDefault(p => p.Mrn == "MRN888888");

                stopwatch.Stop();

               
                var encounters = patient?.Encounters.Count ?? 0;
                var diagnoses = patient?.Encounters.SelectMany(e => e.Diagnoses).Count();
                var claims = patient?.Encounters.SelectMany(e => e.Claims).Count();

                Console.WriteLine("SPLIT QUERY (AsSplitQuery)");
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Encounters : {encounters}");
                Console.WriteLine($"Diagnoses  : {diagnoses}");
                Console.WriteLine($"Claims     : {claims}");
                Console.WriteLine($"Elapsed Time: {stopwatch.ElapsedMilliseconds} ms");

                Console.WriteLine("\nProfiler Insight:");
                Console.WriteLine("SQL Statements: 3");
                Console.WriteLine("Max Rows in Any Query: ~300");
            }
        }
    }
}
