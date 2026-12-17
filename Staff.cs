namespace EmpReg;

public class Staff
{
    private string _basePath;
    private string _dbPath;
    private HashSet<Employee> _members;

    public Staff()
    {
        this._basePath = AppDomain.CurrentDomain.BaseDirectory;
        this._dbPath = Path.Combine(_basePath, "db.txt");
        this._members = fetchStaff();
    }

    private HashSet<Employee> fetchStaff()
    {
        HashSet<Employee> staff = new HashSet<Employee>();
        if (!File.Exists(_dbPath))
        {
            File.Create(_dbPath).Close();

            Console.WriteLine("Data has been created!");
        }
        else
        {
            var data = File.ReadAllLines(_dbPath, System.Text.Encoding.UTF8);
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
        if (this._members.Any<Employee>())
        {
            foreach (Employee e in this._members)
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

        if (!this._members.Contains(emp))
        {
            File.AppendAllText(_dbPath, line);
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
