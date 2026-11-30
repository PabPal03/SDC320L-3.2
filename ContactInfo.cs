/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This class represents a ContactInfo object, which includes an
* employee's Phone and Email. A default constructor and a
* parameterized constructor are provided. Properties use private set
* so the data can only be changed inside the class. ToString is
* overridden to provide the formatted data.
*/
public class ContactInfo
{
    public string Phone { get; private set; }
    public string Email { get; private set; }

    public ContactInfo()
        : this("N/A", "N/A")
    {
    }

    public ContactInfo(string phone, string email)
    {
        Phone = phone;
        Email = email;
    }

    public override string ToString()
    {
        return string.Format("Phone: {0}\nEmail: {1}", Phone, Email);
    }
}
