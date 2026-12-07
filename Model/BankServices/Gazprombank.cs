using System;

namespace Model.BankServices
{
    /// <summary>
    /// Стратегия расчёта зарплаты через сервис Газпромбанка.
    /// Удерживает комиссию 1,5% от базовой месячной зарплаты.
    /// </summary>
    public class Gazprombank : IBankService
    {
        /// <summary>
        /// Процент комиссии Газпромбанка (1,5%).
        /// </summary>
        private const double CommissionRate = 0.015;

        /// <summary>
        /// Название банковского сервиса.
        /// </summary>
        public string Name
        {
            get { return "Газпромбанк (комиссия 1,5%)"; }
        }

        /// <summary>
        /// Вычисляет зарплату к перечислению за вычетом 1,5% комиссии Газпромбанка.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника.</param>
        /// <returns>Итоговая сумма к выплате.</returns>
        public double CalculateSalary(double baseSalary)
        {
            double result = baseSalary - baseSalary * CommissionRate;
            return Math.Round(result, 2);
        }
    }
}
