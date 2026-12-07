namespace Model.BankServices
{
    /// <summary>
    /// Интерфейс стратегии расчёта перечисляемой зарплаты через банковский сервис.
    /// Позволяет менять способ расчёта комиссии «на лету» без изменения класса сотрудника.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Название банковского сервиса.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Вычисляет итоговую сумму зарплаты к перечислению с учётом комиссии банка.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника.</param>
        /// <returns>Сумма зарплаты после вычета комиссии.</returns>
        double CalculateSalary(double baseSalary);
    }
}
