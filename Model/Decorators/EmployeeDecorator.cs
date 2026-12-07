using Model.BankServices;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Абстрактный базовый декоратор сотрудника (паттерн «Декоратор»).
    /// Наследуется от Employee и хранит ссылку на оборачиваемого сотрудника,
    /// делегируя ему все базовые свойства и расчёт зарплаты.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        /// Оборачиваемый сотрудник (может быть как базовой должностью, так и другим декоратором).
        /// </summary>
        public Employee Employee { get; }

        /// <summary>
        /// Имя оборачиваемого сотрудника.
        /// </summary>
        public override string Name
        {
            get { return Employee.Name; }
            set { Employee.Name = value; }
        }

        /// <summary>
        /// Базовая зарплата оборачиваемого сотрудника.
        /// </summary>
        public override double BaseSalary
        {
            get { return Employee.BaseSalary; }
            set { Employee.BaseSalary = value; }
        }

        /// <summary>
        /// Банковская стратегия оборачиваемого сотрудника.
        /// Позволяет менять банк «на лету» даже после добавления нескольких декораторов.
        /// </summary>
        public override IBankService BankService
        {
            get { return Employee.BankService; }
            set { Employee.BankService = value; }
        }

        /// <summary>
        /// Создаёт декоратор поверх переданного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, к которому добавляется новая характеристика.</param>
        protected EmployeeDecorator(Employee employee)
            : base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            Employee = employee;
        }

        /// <summary>
        /// Вычисляет зарплату оборачиваемого сотрудника через его текущую банковскую стратегию.
        /// </summary>
        /// <returns>Сумма зарплаты к перечислению.</returns>
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }
    }
}
