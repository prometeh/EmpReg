namespace EmpReg;

public class Employee : IEquatable<Employee>
{
    private string name;
    private int salary;

    public string Name
    {
        get => name;
        set => name = value;
    }
    public int Salary
    {
        get => salary;
        set => salary = value;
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
            this.name = name;
        }
        else
            this.name = "john";

        if (salary > 0 && salary < int.MaxValue)
        {
            this.salary = salary;
        }
        else
            this.salary = 0;
    }
}
