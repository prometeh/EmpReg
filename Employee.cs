namespace EmpReg;

public class Employee : IEquatable<Employee>
{
    private string _name;
    private int _salary;

    public string Name
    {
        get => _name;
        set => _name = value;
    }
    public int Salary
    {
        get => _salary;
        set => _salary = value;
    }

    // the three methods under here are from internet after googleing
    // how to make HashSet<T> treat objects with thesame key as duplicates.
    public bool Equals(Employee? other)
    {
        return other is not null && Name == other.Name;
    }

    public override bool Equals(object? obj)
    {
        return obj is Employee other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    public Employee(string name, int salary)
    {
        if (name.Trim().Length > 0)
        {
            this._name = name;
        }
        else
            this._name = "john";

        if (salary > 0 && salary < int.MaxValue)
        {
            this._salary = salary;
        }
        else
            this._salary = 0;
    }
}
