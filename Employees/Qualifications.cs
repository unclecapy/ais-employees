namespace Employees;

public abstract class EmployeeDecorator(Employee employee) : Employee
{
    /// <summary>Получает описание сотрудника от вложенного объекта.</summary>
    /// <returns>Описание с учётом вложенных характеристик.</returns>
    public override string GetInfo() => employee.GetInfo();
}

public class English(Employee employee, string certificate = "", DateTime? date = null)
    : EmployeeDecorator(employee)
{
    /// <summary>Дополняет описание уровнем английского и сведениями о сертификате.</summary>
    /// <returns>Описание с учётом вложенных характеристик.</returns>
    public override string GetInfo()
    {
        string info = base.GetInfo() + "\nАнглийский — Intermediate";
        if (certificate != "") info += $", сертификат {certificate}";
        if (date.HasValue) info += $" от {date:dd.MM.yyyy}";
        return info;
    }
}

public class Degree(Employee employee, string field = "", string topic = "", int? year = null)
    : EmployeeDecorator(employee)
{
    /// <summary>Добавляет учёную степень и указанные сведения о защите.</summary>
    /// <returns>Описание с учётом вложенных характеристик.</returns>
    public override string GetInfo()
    {
        string info = base.GetInfo() + "\nУчёная степень";
        if (field != "") info += $", {field}";
        if (topic != "") info += $", «{topic}»";
        if (year.HasValue) info += $", {year} г.";
        return info;
    }
}
