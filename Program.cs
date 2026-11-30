/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** Main application class.
*/
public class EmployeeManagement
{
    static void Main(string[] args)
    {
        Console.WriteLine("Pablo Pallas - Project Week 3 - Employee Management Application");
        Console.WriteLine();
        Console.WriteLine("Welcome to the Employee Management Application!");
        Console.WriteLine("This program displays the information and weekly pay for each employee.");
        Console.Write("Press Enter to view the employees...");
        Console.ReadLine();

        SalariedEmployee s1 = new SalariedEmployee(1001, "Maria Lopez", "Office Manager",
            new ContactInfo("757-555-0142", "maria.lopez@company.com"), 58000m);
        SalariedEmployee s2 = new SalariedEmployee(1002, "James Carter", "Software Developer",
            new ContactInfo("757-555-0187", "james.carter@company.com"), 82000m);

        HourlyEmployee h1 = new HourlyEmployee(1003, "Aisha Patel", "Customer Service Rep",
            new ContactInfo("757-555-0123", "aisha.patel@company.com"), 18.50m, 40);
        HourlyEmployee h2 = new HourlyEmployee(1004, "Daniel Kim", "Warehouse Associate",
            new ContactInfo("757-555-0199", "daniel.kim@company.com"), 16.75m, 32);

        CommissionEmployee c1 = new CommissionEmployee(1005, "Sophia Ramirez", "Sales Representative",
            new ContactInfo("757-555-0164", "sophia.ramirez@company.com"), 600m, 12000m, 0.05m);
        CommissionEmployee c2 = new CommissionEmployee(1006, "Marcus Johnson", "Account Executive",
            new ContactInfo("757-555-0175", "marcus.johnson@company.com"), 750m, 18500m, 0.04m);

        List<Employee> employees = new List<Employee> { s1, s2, h1, h2, c1, c2 };

        foreach (Employee emp in employees)
        {
            Console.WriteLine();
            Console.WriteLine(emp);
            Console.WriteLine(string.Format("Weekly Pay: {0:C}", emp.CalculatePay()));
        }
        Console.WriteLine();
    }
}
