class Employee
{
    public string Name { get; set; }
    public int EmployeeID { get; set; }
    protected double _baseSalary;

    public Employee(string name, int employeeID, double baseSalary)
    {
        Name = name;
        EmployeeID = employeeID;
        _baseSalary = baseSalary;

    }

    public virtual double CalculateSalary()
    {
        return _baseSalary;
    }

    public virtual void DisplayEmployeeInfo()
    {
        Console.WriteLine($"Employee: {Name} (ID: {EmployeeID})");
        Console.WriteLine($"Salary : {CalculateSalary():C}");    

    }
    


    
}