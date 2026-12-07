using Model.BankServices;

namespace Model.Employees
{
    /// <summary>
    /// Сотрудник на должности «Инженер».
    /// Подготовлен для дальнейшего расширения уникальной логикой должности.
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Создаёт нового инженера с указанными именем, базовой зарплатой и банком.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая месячная зарплата.</param>
        /// <param name="bankService">Банковский сервис для перечисления зарплаты.</param>
        public Engineer(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <summary>
        /// Возвращает название должности сотрудника.
        /// </summary>
        /// <returns>Строка «Инженер».</returns>
        public override string GetInfo()
        {
            return "Инженер";
        }
    }
}
