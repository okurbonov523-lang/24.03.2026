using System;

namespace day_2;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string PhoneNumber { get; set; }
    public decimal Salary { get; set; }

    public Employee(){}
    public Employee(string name, string surname)
    {
        FirstName = name;
        LastName = surname;
    }
    public int GetBirthYear()
    {
        int currentYear = DateTime.Now.Year;
        return currentYear - Age;
    }
}
