using System;

namespace Model.BankServices
{
    /// <summary>
    /// Стратегия расчёта зарплаты через сервис Сбербанка.
    /// Удерживает комиссию 1% от базовой месячной зарплаты.
    /// </summary>
    public class Sberbank : IBankService
    {
        /// <summary>
        /// Процент комиссии Сбербанка (1%).
        /// </summary>
        private const double CommissionRate = 0.01;

        /// <summary>
        /// Название банковского сервиса.
        /// </summary>
        public string Name
        {
            get { return "Сбербанк (комиссия 1%)"; }
        }

        /// <summary>
        /// Вычисляет зарплату к перечислению за вычетом 1% комиссии Сбербанка.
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
