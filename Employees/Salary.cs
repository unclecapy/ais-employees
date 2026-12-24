namespace Employees;

public interface ISalaryService
{
    decimal Calculate(decimal salary);
}

public class Sberbank : ISalaryService
{
    public decimal Calculate(decimal salary) =>
        Math.Round(salary * 0.99m, 2, MidpointRounding.AwayFromZero);
}

public class Gazprombank : ISalaryService
{
    public decimal Calculate(decimal salary) =>
        Math.Round(salary * 0.985m, 2, MidpointRounding.AwayFromZero);
}
