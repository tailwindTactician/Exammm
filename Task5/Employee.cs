//Task10
public class Employee
{
    private string Name;
    private int Salary;
    public Employee(string name, int salary)
    {
        Name = name;
        Salary = salary;
    }
    public double IncreaseSalary(double percent)
    {
        if (percent < 0)
        {
            Console.WriteLine("Percent can't be negative.");
        }
        double amount = Salary * (percent / 10);
        Salary += (int)amount;
        return Salary;
    }
    public string ShowInfo()
    {
        return $"Name: {Name}, Salary: {Salary}";
    }
}