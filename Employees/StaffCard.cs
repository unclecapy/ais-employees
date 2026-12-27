using System.Collections.ObjectModel;

namespace Employees;

public record CertificateInfo(string Title, DateTime? Issued)
{
    public string Description => Issued.HasValue ? $"{Title} от {Issued:dd.MM.yyyy}" : Title;
}

public record DegreeInfo(string Title, string Field, string Topic, int? Year)
{
    public string Description => string.Join(", ", new[]
    {
        Title == "" ? "Учёная степень" : Title, Field, Topic == "" ? "" : $"«{Topic}»",
        Year.HasValue ? $"{Year} г." : ""
    }.Where(value => value != ""));
}

public class StaffCard(string name, Employee position, decimal salary)
{
    public string Name { get; } = name;
    public decimal Salary { get; } = salary;
    public ISalaryService Bank { get; set; } = new Sberbank();
    public decimal Payment => Bank.Calculate(Salary);

    public bool HasEnglish { get; set; }
    public ObservableCollection<CertificateInfo> Certificates { get; } = new();
    public ObservableCollection<DegreeInfo> Degrees { get; } = new();

    /// <summary>Собирает цепочку декораторов заново из текущих квалификаций сотрудника</summary>
    /// <returns>Должность, сведения о языке, сертификатах и учёных степенях</returns>
    public string GetInfo()
    {
        Employee employee = position;
        if (HasEnglish || Certificates.Count > 0)
            employee = new English(employee, Certificates);
        foreach (var degree in Degrees)
            employee = new Degree(employee, degree);
        return employee.GetInfo();
    }
}
