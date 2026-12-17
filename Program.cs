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
