namespace Employees;

public abstract class Employee
{
    public abstract string GetInfo();
}

public class Engineer : Employee
{
    public override string GetInfo() => "Инженер";
}

public class Researcher : Employee
{
    public override string GetInfo() => "Научный сотрудник";
}

public class Assistant : Employee
{
    public override string GetInfo() => "Лаборант";
}
