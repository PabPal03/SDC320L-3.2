/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This abstract class represents an Employee object, which is the
* base class for all employee types in this application. It includes
* the Id, Name, JobTitle, and Contact properties and implements the
* IPayable interface. Abstract methods CalculatePay and
* GetEmployeeType are overridden by each derived class so the base
* class can display pay and type without knowing the specific class.
* A protected default constructor and a parameterized constructor are
* provided. Properties use private set so the data can only be
* changed inside the class. ToString is overridden to provide the
* formatted data.
*/
public abstract class Employee : IPayable
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string JobTitle { get; private set; }
    public ContactInfo Contact { get; private set; }

    protected Employee()
        : this(0, "Unknown", "Unknown", new ContactInfo())
    {
    }

    public Employee(int id, string name, string jobTitle, ContactInfo contact)
    {
        Id = id;
        Name = name;
        JobTitle = jobTitle;
        Contact = contact;
    }

    public abstract decimal CalculatePay();

    public abstract string GetEmployeeType();

    public override string ToString()
    {
        return string.Format("Employee Type: {0}\nEmployee ID: {1}\nName: {2}\nJob Title: {3}\n{4}",
            GetEmployeeType(), Id, Name, JobTitle, Contact);
    }
}
