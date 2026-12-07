using Model.BankServices;

namespace Model.Employees
{
    /// <summary>
    /// Абстрактный базовый класс сотрудника.
    /// Является базовым компонентом для паттерна «Декоратор» и контекстом для паттерна «Стратегия» (IBankService).
    /// </summary>
    public abstract class Employee
    {
        private string name;
        private double baseSalary;
        private IBankService bankService;

        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public virtual string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Базовая месячная зарплата сотрудника (до вычета комиссии банка).
        /// </summary>
        public virtual double BaseSalary
        {
            get { return baseSalary; }
            set { baseSalary = value; }
        }

        /// <summary>
        /// Банковский сервис (стратегия), через который рассчитывается и переводится зарплата.
        /// Может быть изменён во время работы программы «на лету».
        /// </summary>
        public virtual IBankService BankService
        {
            get { return bankService; }
            set { bankService = value; }
        }

        /// <summary>
        /// Инициализирует базовые данные сотрудника.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая месячная зарплата.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            this.name = name;
            this.baseSalary = baseSalary;
            this.bankService = bankService;
        }

        /// <summary>
        /// Возвращает текстовую информацию о должности сотрудника и его дополнительных характеристиках.
        /// </summary>
        /// <returns>Строка с описанием должности (и характеристик, добавленных декораторами).</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Вычисляет итоговую зарплату к перечислению с помощью текущей банковской стратегии.
        /// </summary>
        /// <returns>Сумма зарплаты с учётом комиссии выбранного банка.</returns>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
