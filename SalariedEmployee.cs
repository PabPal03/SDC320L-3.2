/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This class represents a SalariedEmployee object, which is derived
* from the Employee class by adding the employee's annual salary. A
* default constructor and parameterized constructors are provided.
* CalculatePay and GetEmployeeType are overridden from the abstract
* base class. Properties use private set, and CalculateWeeklyPay is
* private because it is only used inside this class. ToString is
* overridden and calls the base class ToString method, then adds this
* class's information.
*/
public class SalariedEmployee : Employee
{
    public decimal AnnualSalary { get; private set; }

    public SalariedEmployee()
        : this(0, "Unknown", "Unknown", new ContactInfo(), 0m)
    {
    }

    public SalariedEmployee(int id, string name, string jobTitle, decimal annualSalary)
        : this(id, name, jobTitle, new ContactInfo(), annualSalary)
    {
    }

    public SalariedEmployee(int id, string name, string jobTitle,
        ContactInfo contact, decimal annualSalary)
        : base(id, name, jobTitle, contact)
    {
        AnnualSalary = annualSalary;
    }

    public override decimal CalculatePay()
    {
        return CalculateWeeklyPay();
    }

    public override string GetEmployeeType()
    {
        return "Salaried";
    }

    private decimal CalculateWeeklyPay()
    {
        return AnnualSalary / 52;
    }

    public override string ToString()
    {
        return string.Format("{0}\nAnnual Salary: {1:C}",
            base.ToString(), AnnualSalary);
    }
}
