using System;
class Bill
{
    public const decimal CONSULTATION = 500m;
    public const decimal BLOOD_TEST = 200m;
    public const decimal XRAY = 1000m;
    public const decimal ADMISSION = 2000m;
    public decimal totalAmount = 0;
    public decimal discount = 0;
    public decimal tax = 0;
    public decimal finalAmount = 0;
    public void AddServices(int choice)
    {
        switch (choice)
        {
            case 1:
                totalAmount += CONSULTATION;
                Console.WriteLine("Added Consultation");
                break;
            case 2:
                totalAmount += BLOOD_TEST;
                Console.WriteLine("Added Blood test");
                break;
            case 3:
                totalAmount += XRAY;
                Console.WriteLine("Added X-Ray");
                break;
        }
    }
    public void Calculation(int age)
    {
        if (age > 60)
        {
            discount = totalAmount * 0.20m;
        }

        else if (age < 10)
        {
            discount = CONSULTATION * 0.50m;
        }
        decimal AfterDiscount = totalAmount - discount;
        tax = AfterDiscount * 0.05m;
        finalAmount = AfterDiscount + tax;

    }

}
class Program
{
    public static void Main()
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       HOSPITAL BILLING CALCULATOR");
        Console.WriteLine("--------------------------------------------------");
        Console.Write("Patient Name:");
        string name = Console.ReadLine();
        Console.Write("Patient Age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Bill bill = new Bill();
        int choice;
        while (true)
        {

            Console.WriteLine("\nAdd Services:");
            Console.WriteLine("1. Consultation (500)");
            Console.WriteLine("2. Blood Test (200)");
            Console.WriteLine("3. X-Ray (1000)");
            Console.WriteLine("4. Done");
            Console.Write(" Enter a choice:");
            choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 4)
            {
                break;
            }
            bill.AddServices(choice);

            bill.Calculation(age);
            string category;
            if (age > 60)
            {
                category = "Senior Citizen";
            }
            else if (age < 10) {
                category = "Child";
            }
            else
            {
                category = "Regular";
            }

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("            FINAL BILL INVOICE");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Patient: {name} ({category})\n");
            Console.WriteLine($"Base Amount:      {bill.totalAmount:F2}");
            Console.WriteLine($"Discount:        -{bill.discount:F2}");
            Console.WriteLine($"Tax (5%):        +{bill.tax:F2}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"TOTAL PAYABLE:    {bill.finalAmount:F2}");
            Console.WriteLine("--------------------------------------------------");
        }
    }



}
