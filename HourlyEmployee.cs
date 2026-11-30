/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This class represents an HourlyEmployee object, which is derived
* from the Employee class by adding the hourly rate and the hours
* worked per week. A default constructor and parameterized
* constructors are provided. CalculatePay and GetEmployeeType are
* overridden from the abstract base class. Properties use private
* set, and CalculateWeeklyPay is private because it is only used
* inside this class. ToString is overridden and calls the base class
* ToString method, then adds this class's information.
*/
public class HourlyEmployee : Employee
{
    public decimal HourlyRate { get; private set; }
    public double HoursPerWeek { get; private set; }

    public HourlyEmployee()
        : this(0, "Unknown", "Unknown", new ContactInfo(), 0m, 0)
    {
    }

    public HourlyEmployee(int id, string name, string jobTitle,
        decimal hourlyRate, double hoursPerWeek)
        : this(id, name, jobTitle, new ContactInfo(), hourlyRate, hoursPerWeek)
    {
    }

    public HourlyEmployee(int id, string name, string jobTitle,
        ContactInfo contact, decimal hourlyRate, double hoursPerWeek)
        : base(id, name, jobTitle, contact)
    {
        HourlyRate = hourlyRate;
        HoursPerWeek = hoursPerWeek;
    }

    public override decimal CalculatePay()
    {
        return CalculateWeeklyPay();
    }

    public override string GetEmployeeType()
    {
        return "Hourly";
    }

    private decimal CalculateWeeklyPay()
    {
        return HourlyRate * (decimal)HoursPerWeek;
    }

    public override string ToString()
    {
        return string.Format("{0}\nHourly Rate: {1:C}\nHours Per Week: {2}",
            base.ToString(), HourlyRate, HoursPerWeek);
    }
}
