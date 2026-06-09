using System;

class Patient
{
    static void RegistrationManager()
    {

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       HOSPITAL PATIENT REGISTRATION SYSTEM");
        Console.WriteLine("--------------------------------------------------");

        string Name;
        while (true)
        {
            Console.Write("Enter Patient Name: ");
            Name = Console.ReadLine();

            if (!string.IsNullOrEmpty(Name))
            {
                break;
            }
            else
            {

                Console.WriteLine("Error: Name cannot be empty.");
            }
        }
        

        int Age = 0;

        while (true)
        {
            try
            {
                Console.Write("Enter Your Age: ");
                Age = Convert.ToInt32(Console.ReadLine());

                if (Age < 0 || Age > 120)
                {
                    Console.WriteLine("Age must be between 0 and 120");
                }
                else
                {
                    break; // correct age → exit loop
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid numeric age.");
            }
        }

        Console.Write("Enter Gender (Male/Female/Other): ");
        string Gender = Console.ReadLine();

        string Phone;

        while (true)
        {
            Console.Write("Enter Phone Number: ");
            Phone = Console.ReadLine();

            if (Phone.Length == 10)
            {
                break;
            }
            else
            {
                Console.WriteLine("Phone number must be 10 digits.");
            }
        }

        Console.Write("Enter City: ");
        string City = Console.ReadLine();

        Console.WriteLine("\n[Registration Complete]\n");

        Console.WriteLine("------------------------------------");
        Console.WriteLine("PATIENT REGISTRATION SLIP");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Date:" + DateTime.Now.ToShortDateString());
        Console.WriteLine("Patient ID: PAT-2025-001");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Gender: " + Gender);
        Console.WriteLine("Phone: " + Phone);
        Console.WriteLine("City: " + City);
        Console.WriteLine("------------------------------------");
    }

    static void Main()
    {
        RegistrationManager();
    }
}