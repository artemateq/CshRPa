using System;
using System.Globalization;

internal class Employee
{
    private decimal salary;

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }

    public string Name { get; set; }

    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Зарплата не може бути від'ємною.");
            salary = value;
        }
    }

    public static Employee operator +(Employee employee, decimal amount)
    {
        return new Employee(employee.Name, employee.Salary + amount);
    }

    public static Employee operator -(Employee employee, decimal amount)
    {
        return new Employee(employee.Name, employee.Salary - amount);
    }

    public static bool operator ==(Employee a, Employee b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.Salary == b.Salary;
    }

    public static bool operator !=(Employee a, Employee b)
    {
        return !(a == b);
    }

    public static bool operator <(Employee a, Employee b)
    {
        return a.Salary < b.Salary;
    }

    public static bool operator >(Employee a, Employee b)
    {
        return a.Salary > b.Salary;
    }

    public override bool Equals(object obj)
    {
        Employee other = obj as Employee;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return Salary.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Name}: {Salary.ToString("0.##", CultureInfo.InvariantCulture)}";
    }
}
