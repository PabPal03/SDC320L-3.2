/*******************************************************************
* Name: Pablo Pallas
* Date: 11/29/2026
* Assignment: SDC320L Project Week 3 - Employee Management Application
** This interface defines the CalculatePay method that all employee
* types implement so each type can calculate weekly pay in its own
* way.
*/
public interface IPayable
{
    decimal CalculatePay();
}
