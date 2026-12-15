namespace EmpReg;

class Program
{
    static void Main(string[] args)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string dbPath = Path.Combine(basePath, "db.txt");
        var data = File.Open(dbPath, FileMode.OpenOrCreate);

        //  TODO: make the text more persice and use a better system
        if (args.Length == 0)
        {
            Console.WriteLine("Welcome to Employee Registration!\nplease use --help or -h for getting more info for how to use.");
        }
        else if (args.Length == 1)
        {
            if (args[0] == "-h" || args[0] == "--help")
            {
                Console.WriteLine("use \"add <Name> <Salary>\" to register employees.\nuse \"list\" to see the registered employees.");
            }
            else if (args[0] == "list")
            {
                showList(dbPath);
            }
            else
            {
                Console.WriteLine("Unknown command!\nplease use --help or -h for getting more info for how to use.");
            }
        }
        else if (args.Length == 3)
        {
            var add = args[0];
            var name = args[1];
            var salary = args[2];
            int failsafe = 0;

            if (add == "add" && name.Trim().Length > 1 && int.TryParse(salary, out failsafe))
            {
                // addEmp(name, salary);
            }
        }


        
    }
            private static void showList(String dbPath) {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            var emps = File.ReadAllLines(dbPath);
            foreach (string l in emps) {
                Console.WriteLine(l);
            }
        }



}

public class Employee
{

    private string name;
    private int salary;



    public Employee(string name, int salary)
    {

        if (name.Trim().Length > 0)
        {
            this.name = name;
        }
        else this.name = "john";

        if (salary > 0 && salary < int.MaxValue)
        {
            this.salary = salary;
        }
        else this.salary = 0;

    }

    public string Name { get => name; set => name = value; }
    public int Salary { get => salary; set => salary = value; }


}
