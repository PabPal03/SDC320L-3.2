/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This class represents a CommissionEmployee object, which is derived
* from the Employee class by adding the weekly base salary, sales
* amount, and commission rate. A default constructor and parameterized
* constructors are provided. CalculatePay and GetEmployeeType are
* overridden from the abstract base class. Properties use private
* set, and CalculateCommission is private because it is only used
* inside this class. ToString is overridden and calls the base class
* ToString method, then adds this class's information.
*/
public class CommissionEmployee : Employee
{
    public decimal BaseSalary { get; private set; }
    public decimal SalesAmount { get; private set; }
    public decimal CommissionRate { get; private set; }

    public CommissionEmployee()
        : this(0, "Unknown", "Unknown", new ContactInfo(), 0m, 0m, 0m)
    {
    }

    public CommissionEmployee(int id, string name, string jobTitle,
        decimal baseSalary, decimal salesAmount, decimal commissionRate)
        : this(id, name, jobTitle, new ContactInfo(), baseSalary, salesAmount, commissionRate)
    {
    }

    public CommissionEmployee(int id, string name, string jobTitle,
        ContactInfo contact, decimal baseSalary, decimal salesAmount,
        decimal commissionRate)
        : base(id, name, jobTitle, contact)
    {
        BaseSalary = baseSalary;
        SalesAmount = salesAmount;
        CommissionRate = commissionRate;
    }

    public override decimal CalculatePay()
    {
        return BaseSalary + CalculateCommission();
    }

    public override string GetEmployeeType()
    {
        return "Commission";
    }

    private decimal CalculateCommission()
    {
        return SalesAmount * CommissionRate;
    }

    public override string ToString()
    {
        return string.Format("{0}\nBase Salary: {1:C}\nSales Amount: {2:C}\nCommission Rate: {3:P}",
            base.ToString(), BaseSalary, SalesAmount, CommissionRate);
    }
}
