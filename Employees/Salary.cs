namespace Employees;

public interface ISalaryService
{
    string Title { get; }
    /// <summary>Рассчитывает перевод по тарифу выбранного банка.</summary>
    /// <param name="salary">Оклад до удержания комиссии в рублях.</param>
    /// <returns>Сумма к зачислению на карту.</returns>
    decimal Calculate(decimal salary);
}

public class Sberbank : ISalaryService
{
    public string Title => "Сбербанк · 1 %";

    /// <summary>Удерживает 1 % от оклада и округляет выплату до копеек.</summary>
    /// <param name="salary">Оклад до удержания комиссии в рублях.</param>
    /// <returns>Сумма к зачислению на карту.</returns>
    public decimal Calculate(decimal salary) =>
        Math.Round(salary * 0.99m, 2, MidpointRounding.AwayFromZero);
}

public class Gazprombank : ISalaryService
{
    public string Title => "Газпромбанк · 1,5 %";

    /// <summary>Удерживает 1,5 % от оклада и округляет выплату до копеек.</summary>
    /// <param name="salary">Оклад до удержания комиссии в рублях.</param>
    /// <returns>Сумма к зачислению на карту.</returns>
    public decimal Calculate(decimal salary) =>
        Math.Round(salary * 0.985m, 2, MidpointRounding.AwayFromZero);
}
