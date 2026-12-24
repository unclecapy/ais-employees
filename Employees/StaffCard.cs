namespace Employees;

public class StaffCard(string name, Employee position, decimal salary)
{
    public string Name { get; } = name;
    public decimal Salary { get; } = salary;
    public ISalaryService Bank { get; set; } = new Sberbank();
    public decimal Payment => Bank.Calculate(Salary);

    public bool HasEnglish { get; set; }
    public string Certificate { get; set; } = "";
    public DateTime? CertificateDate { get; set; }
    public bool HasDegree { get; set; }
    public string Field { get; set; } = "";
    public string Topic { get; set; } = "";
    public int? Year { get; set; }

    /// <summary>Собирает цепочку декораторов для текущего набора характеристик.</summary>
    /// <returns>Должность и сведения о выбранных квалификациях.</returns>
    public string GetInfo()
    {
        // Начинаем с исходной должности, чтобы при повторном сохранении
        // одна и та же характеристика не добавлялась дважды.
        Employee employee = position;
        if (HasEnglish) employee = new English(employee, Certificate, CertificateDate);
        if (HasDegree) employee = new Degree(employee, Field, Topic, Year);
        return employee.GetInfo();
    }
}
