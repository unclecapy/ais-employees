namespace Employees;

public abstract class Employee
{
    /// <summary>Определяет должность сотрудника.</summary>
    /// <returns>Название занимаемой должности.</returns>
    public abstract string GetInfo();
}

public class Engineer : Employee
{
    /// <summary>Определяет должность сотрудника.</summary>
    /// <returns>Название занимаемой должности.</returns>
    public override string GetInfo() => "Инженер";
}

public class Researcher : Employee
{
    /// <summary>Определяет должность сотрудника.</summary>
    /// <returns>Название занимаемой должности.</returns>
    public override string GetInfo() => "Научный сотрудник";
}

public class Assistant : Employee
{
    /// <summary>Определяет должность сотрудника.</summary>
    /// <returns>Название занимаемой должности.</returns>
    public override string GetInfo() => "Лаборант";
}
