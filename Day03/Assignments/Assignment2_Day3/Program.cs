using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       APPOINTMENT BOOKING SYSTEM");
        Console.WriteLine("--------------------------------------------------");

        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine();

        // Departments
        List<string> departments = new List<string>
        {
            "General Medicine",
            "Dental",
            "Orthopedics"
        };

        // Doctors data
        Dictionary<string, List<string>> doctors = new Dictionary<string, List<string>>()
        {
            { "General Medicine", new List<string> { "Dr. A. Kumar", "Dr. B. Singh" } },
            { "Dental", new List<string> { "Dr. C. Roy", "Dr. D. Gupta" } },
            { "Orthopedics", new List<string> { "Dr. E. Rao" } }
        };

        // Time slots
        List<string> timeSlots = new List<string>
        {
            "10:00 AM",
            "11:00 AM",
            "12:00 PM"
        };

        int deptChoice;

        while (true)
        {
            Console.WriteLine("\nSelect Department:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i]}");
            }

            Console.Write("Enter Choice: ");
            if (int.TryParse(Console.ReadLine(), out deptChoice) &&
                deptChoice >= 1 && deptChoice <= departments.Count)
            {
                break;
            }
            Console.WriteLine("Invalid input. Try again.");
        }

        string selectedDept = departments[deptChoice - 1];

        int doctorChoice;
        List<string> selectedDoctors = doctors[selectedDept];

        while (true)
        {
            Console.WriteLine("\nSelect Doctor:");
            for (int i = 0; i < selectedDoctors.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {selectedDoctors[i]}");
            }

            Console.Write("Enter Choice: ");
            if (int.TryParse(Console.ReadLine(), out doctorChoice) &&
                doctorChoice >= 1 && doctorChoice <= selectedDoctors.Count)
            {
                break;
            }
            Console.WriteLine("Invalid input. Try again.");
        }

        string selectedDoctor = selectedDoctors[doctorChoice - 1];

        int timeChoice;

        while (true)
        {
            Console.WriteLine("\nSelect Time Slot:");
            for (int i = 0; i < timeSlots.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {timeSlots[i]}");
            }

            Console.Write("Enter Choice: ");
            if (int.TryParse(Console.ReadLine(), out timeChoice) &&
                timeChoice >= 1 && timeChoice <= timeSlots.Count)
            {
                break;
            }
            Console.WriteLine("Invalid input. Try again.");
        }

        string selectedTime = timeSlots[timeChoice - 1];

        Console.WriteLine("\n[Booking Confirmed]");

        // Ticket
        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine("            APPOINTMENT TICKET");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("Patient:    " + name);
        Console.WriteLine("Department: " + selectedDept);
        Console.WriteLine("Doctor:     " + selectedDoctor);
        Console.WriteLine("Time:       " + selectedTime);
        Console.WriteLine("Status:     Confirmed");
        Console.WriteLine("\nPlease arrive 15 mins before your slot.");
        Console.WriteLine("--------------------------------------------------");
    }
}