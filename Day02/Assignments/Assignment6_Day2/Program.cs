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
            Console.WriteLine("HIPAA-Compliant Access Portal");
            Console.WriteLine("1.Clinical Team");
            Console.WriteLine("2.Billing Team");
            Console.WriteLine("3.Analytics Team");
            Console.WriteLine("4.Exit");
            Console.Write("Select an option");
            String choice= Console.ReadLine();
            switch (choice) {
                case "1":
                    ExecuteProcedure(connectionString,"usp_ClinicalTeam");
                    break;
                case "2":
                    ExecuteProcedure(connectionString, "usp_BillingTeam");
                    break;
                case "3":
                    ExecuteProcedure(connectionString, "usp_AnalyticsTeam");
                    break;
                case "4":
                    Console.WriteLine("exiting");
                    return;
                default:
                    Console.WriteLine("invaild Choice");
                    break;
            }
        }
        static void ExecuteProcedure(string connectionString, string ProcedureName)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd=new SqlCommand(ProcedureName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            Console.WriteLine($"{ProcedureName} Results");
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
}
