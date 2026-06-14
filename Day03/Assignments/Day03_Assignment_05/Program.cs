using System;
using System.Collections.Generic;

namespace HospitalReport
{
    class PatientRecord
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal BillAmount { get; set; }
        public string Status { get; set; }
        
        public PatientRecord(string name,string dept,decimal BillAmt,string status) {
            Name = name;
            Department=dept;
            BillAmount = BillAmt;
            Status = status;
        }

        
    }

    class Program
    {
        static void Main()
        {
            List<PatientRecord> patients = new List<PatientRecord>()
            {
                new PatientRecord("John Doe", "General", 500, "Discharged"),
                new PatientRecord("Jane Smith", "Dental", 1200, "Admitted"),
                new PatientRecord("Bob Brown", "General", 400, "Discharged"),
                new PatientRecord("Alice W.", "Ortho", 2500, "Admitted"),
                new PatientRecord("Sam K.", "Dental", 800, "Discharged")

            };
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("       DAILY HOSPITAL ACTIVITY REPORT");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Date: " + DateTime.Now.ToShortDateString());
            Console.WriteLine("\nPatient List:");
            int i =0;
            foreach(var p in patients)
            {

                Console.WriteLine($"{i}. {p.Name} - {p.Department} - ${p.BillAmount}");
                i++;

            };
            int totalPatients=patients.Count;
            decimal totalRevenue = 0;
            int general = 0, dental = 0, ortho = 0;
            foreach(var patient in patients)
            {
                totalRevenue += patient.BillAmount;

                if (patient.Department == "General") general++;
                else if (patient.Department == "Dental") dental++;
                else if (patient.Department == "Ortho") ortho++;

            }

            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("SUMMARY STATISTICS");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine($"Total Patients Visited:  {totalPatients}");
            Console.WriteLine($"Total Revenue:           ${totalRevenue}");

            Console.WriteLine("\nTraffic by Department:");
            Console.WriteLine($"- General: {general}");
            Console.WriteLine($"- Dental:  {dental}");
            Console.WriteLine($"- Ortho:   {ortho}");

            Console.WriteLine("\nEnd of Report.");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}