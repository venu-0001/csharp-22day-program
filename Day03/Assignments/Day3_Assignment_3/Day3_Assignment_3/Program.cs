using System;

class VitalSignsMonitor
{
    static void Main(string[] args)
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       VITAL SIGNS MONITOR");
        Console.WriteLine("--------------------------------------------------");
        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine();
        double temp = ReadDouble("Enter Temperature (C): ", 30, 45);
        int oxygen = ReadInt("Enter Oxygen Level (%): ", 0, 100);
        int pulse = ReadInt("Enter Pulse Rate (BPM): ", 30, 200);
        Console.WriteLine("\n[Analyzing Data...]\n");
        string reason;
        string status = CheckStatus(temp, oxygen, pulse, out reason);

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       MEDICAL ASSESSMENT REPORT");
        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine($"Patient: {name}\n");
        Console.WriteLine("Vitals Recorded:");
        Console.WriteLine($"- Temp:   {temp} C");
        Console.WriteLine($"- Oxygen: {oxygen} %");
        Console.WriteLine($"- Pulse:  {pulse} BPM\n");
        Console.WriteLine($"Status Assessment: {status}");
        Console.WriteLine($"(Reason: {reason})");

        if (status == "CRITICAL / EMERGENCY")
            Console.WriteLine("Action: Immediate medical attention required!");
        else if (status == "OBSERVATION NEEDED")
            Console.WriteLine("Action: Nurse to monitor every hour.");
        else
            Console.WriteLine("Action: Patient stable. Routine monitoring.");

        Console.WriteLine("--------------------------------------------------");
    }
    static double ReadDouble(string message, double min, double max)
    {
        double value;
        while (true)
        {
            try
            {
                Console.Write(message);
                value = Convert.ToDouble(Console.ReadLine());
                if (value < min || value > max)
                {
                    Console.WriteLine($"Invalid range! Enter value between {min} and {max}.");
                    continue;
                }
                return value;
            }
            catch
            {
                Console.WriteLine("Invalid input! Please enter a numeric value.");
            }
        }
    }
    static int ReadInt(string message, int min, int max)
    {
        int value;
        while (true)
        {
            try
            {
                Console.Write(message);
                value = Convert.ToInt32(Console.ReadLine());
                if (value < min || value > max)
                {
                    Console.WriteLine($"Invalid range! Enter value between {min} and {max}.");
                    continue;
                }
                return value;
            }
            catch
            {
                Console.WriteLine("Invalid input! Please enter a valid integer.");
            }
        }
    }
    static string CheckStatus(double temp, int oxygen, int pulse, out string reason)
    {
        if (temp > 39.0 || oxygen < 90 || pulse < 50 || pulse > 120)
        {
            reason = "Severe abnormal vitals detected";
            return "CRITICAL / EMERGENCY";
        }
        if (temp > 37.5 || oxygen < 95 || pulse > 100)
        {
            reason = "High Pulse or Elevated Temp";
            return "OBSERVATION NEEDED";
        }
        reason = "All vitals within normal range";
        return "NORMAL";
    }
}