using Microsoft.Data.SqlClient;
using System;
using System.Data;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=CareBridgeDB;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        while (true)
        {
            Console.WriteLine("\n CareBridge Clinical Operations Console");
            Console.WriteLine("1. 30-Day Readmissions");
            Console.WriteLine("2. High-Risk Patients");
            Console.WriteLine("3. Provider Workload");
            Console.WriteLine("4. Revenue Analysis");
            Console.WriteLine("5. Exit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ExecuteProcedure(connectionString, "usp_ReadmissionAnalytics");
                    break;

                case "2":
                    ExecuteProcedure(connectionString, "usp_HighRiskPatients");
                    break;

                case "3":
                    ExecuteProcedure(connectionString, "usp_ProviderWorkload");
                    break;

                case "4":
                    ExecuteProcedure(connectionString, "usp_RevenueAnalysis");
                    break;

                case "5":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }


    static void ExecuteProcedure(string connectionString, string procedureName)
    {
        using SqlConnection conn = new SqlConnection(connectionString);
        using SqlCommand cmd = new SqlCommand(procedureName, conn);

        cmd.CommandType = CommandType.StoredProcedure;

      
        if (procedureName == "usp_ReadmissionAnalytics")
        {
            cmd.Parameters.AddWithValue("@WithinDays", 30);
        }

        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();

        Console.WriteLine("\n");
        Console.WriteLine($"{procedureName} Results");
        

        
        for (int i = 0; i < reader.FieldCount; i++)
        {
            Console.Write(reader.GetName(i) + "\t");
        }
        Console.WriteLine();

       
        while (reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                Console.Write(reader[i] + "\t");
            }
            Console.WriteLine();
        }
    }
}
