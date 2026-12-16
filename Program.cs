namespace EmpReg;

class Program
{
    static void Main(string[] args)
    {
        var welcomeText =
            "Welcome to Employee Registration!\nplease use --help or -h for getting more info for how to use.";
        var helpText =
            "use \"add <Name> <Salary>\" to register employees.\nUse \"list\" to see the registered employees.";
        var invalidCommandText =
            "Unknown command!\nplease use --help or -h for getting more info for how to use.";

        if (args.Length == 0)
        {
            Console.WriteLine(welcomeText);
        }
        else if (args.Length == 1)
        {
            if (args[0] == "-h" || args[0] == "--help")
            {
                Console.WriteLine(helpText);
            }
            else if (args[0] == "list")
            {
                var staff = new Staff();
                staff.listStaff();
            }
            else
            {
                Console.WriteLine(invalidCommandText);
            }
        }
        else if (args.Length == 3)
        {
            var add = args[0];
            var name = args[1];
            var salary = args[2];
            int failsafe = 0;

            if (add == "add" && name.Trim().Length > 0 && int.TryParse(salary, out failsafe))
            {
                Employee emp = new Employee(name, int.Parse(salary));

                var staff = new Staff();
                staff.regEmp(emp);
            }
            else
            {
                Console.WriteLine(invalidCommandText);
            }
        }
        else
        {
            Console.WriteLine(invalidCommandText);
        }
    }
}

public class Employee : IEquatable<Employee>
{
    private string name;
    private int salary;

    // the three methods under here are from internet after googleing
    // how to make HashSet<T> treat objects with thesame key as duplicates.
    public bool Equals(Employee? other)
    {
        return other is not null && name == other.name;
    }

    public override bool Equals(object? obj)
    {
        return obj is Employee other && Equals(other);
    }

    public override int GetHashCode()
    {
        return name.GetHashCode();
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

    public int Salary
    {
        get => salary;
        set => salary = value;
    }
    public string Name
    {
        get => name;
        set => name = value;
    }
}

public class Staff
{
    private string basePath;
    private string dbPath;
    private HashSet<Employee> members;

    public Staff()
    {
        this.basePath = AppDomain.CurrentDomain.BaseDirectory;
        this.dbPath = Path.Combine(basePath, "db.txt");
        this.members = fetchStaff();
    }

    private HashSet<Employee> fetchStaff()
    {
        HashSet<Employee> staff = new HashSet<Employee>();
        if (!File.Exists(dbPath))
        {
            File.Create(dbPath).Close();

            Console.WriteLine("Data has been created!");
        }
        else
        {
            var data = File.ReadAllLines(dbPath, System.Text.Encoding.UTF8);
            var failSafe = 0;
            if (data.Any())
            {
                foreach (string line in data)
                {
                    var lineData = line.Split(" ");
                    if (lineData.Length == 2 && int.TryParse(lineData[1], out failSafe))
                    {
                        var member = new Employee(lineData[0], int.Parse(lineData[1]));
                        staff.Add(member);
                    }
                    else
                        Console.WriteLine("Error: corrupted data @ line " + data.IndexOf(line) + 1);
                }
            }
        }

        return staff;
    }

    public void listStaff()
    {
        if (this.members.Any<Employee>())
        {
            foreach (Employee e in this.members)
            {
                Console.WriteLine("Name: " + e.Name + ", Salary: " + e.Salary + "$");
            }
        }
        else
        {
            Console.WriteLine("No memebers in staff yet!");
        }
    }

    public void regEmp(Employee emp)
    {
        string line = emp.Name + " " + emp.Salary + Environment.NewLine;

        if (!this.members.Contains(emp))
        {
            File.AppendAllText(dbPath, line);
            Console.WriteLine(
                "Employee " + emp.Name + " with sallary of " + emp.Salary + "$ has been added!"
            );
        }
        else
        {
            Console.WriteLine("There is already a member with this name!");
        }
    }
}
