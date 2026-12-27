namespace Employees;

public abstract class EmployeeDecorator(Employee employee) : Employee
{
    /// <summary>Получает описание сотрудника от вложенного объекта</summary>
    /// <returns>Описание с учётом вложенных характеристик</returns>
    public override string GetInfo() => employee.GetInfo();
}

public class English(Employee employee, IEnumerable<CertificateInfo> certificates)
    : EmployeeDecorator(employee)
{
    /// <summary>Дополняет описание уровнем английского и всеми сертификатами</summary>
    /// <returns>Описание сотрудника со сведениями о языке</returns>
    public override string GetInfo()
    {
        string info = base.GetInfo() + "\nАнглийский — Intermediate";
        foreach (var certificate in certificates)
            info += "\n  • Сертификат " + certificate.Description;
        return info;
    }
}

public class Degree(Employee employee, DegreeInfo degree) : EmployeeDecorator(employee)
{
    /// <summary>Добавляет к описанию одну учёную степень</summary>
    /// <returns>Описание с учётом всех вложенных характеристик</returns>
    public override string GetInfo() => base.GetInfo() + "\n" + degree.Description;
}
