using System;
using System.Collections.Generic;
using System.Globalization;
using Model.BankServices;
using Model.Decorators;
using Model.Employees;

namespace ConsoleApp
{
    /// <summary>
    /// Консольный интерфейс пользователя для управления сотрудниками.
    /// Демонстрирует работу паттернов «Декоратор» (добавление характеристик сотрудникам)
    /// и «Стратегия» (смена банковского сервиса расчёта зарплаты «на лету»).
    /// </summary>
    public class EmployeeMenu
    {
        /// <summary>
        /// Список сотрудников предприятия (в памяти, без подключения к БД).
        /// </summary>
        private List<Employee> employees = new List<Employee>();

        /// <summary>
        /// Инициализирует меню и заполняет список несколькими демонстрационными сотрудниками.
        /// </summary>
        public EmployeeMenu()
        {
            employees.Add(new Engineer("Иван Петров", 100000, new Sberbank()));
            employees.Add(new Manager("Анна Смирнова", 120000, new Sberbank()));
            employees.Add(new Scientist("Дмитрий Соколов", 150000, new Gazprombank()));
        }

        /// <summary>
        /// Запускает главный цикл меню и обрабатывает команды пользователя.
        /// </summary>
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                PrintMenu();
                Console.Write("Введите ваш выбор: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice.Trim())
                {
                    case "1":
                        ShowEmployees();
                        Pause();
                        break;

                    case "2":
                        AddEmployee();
                        Pause();
                        break;

                    case "3":
                        AddEnglishCertificate();
                        Pause();
                        break;

                    case "4":
                        AddAcademicDegree();
                        Pause();
                        break;

                    case "5":
                        ChangeBankService();
                        Pause();
                        break;

                    case "6":
                        DeleteEmployee();
                        Pause();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        Pause();
                        break;
                }
            }
        }

        /// <summary>
        /// Выводит главное меню на экран.
        /// </summary>
        private void PrintMenu()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine("УПРАВЛЕНИЕ СОТРУДНИКАМИ");
            Console.WriteLine("1 - Показать всех сотрудников");
            Console.WriteLine("2 - Добавить сотрудника");
            Console.WriteLine("3 - Добавить сотруднику знание английского");
            Console.WriteLine("4 - Добавить сотруднику учёную степень");
            Console.WriteLine("5 - Сменить банк для начисления зарплаты");
            Console.WriteLine("6 - Удалить сотрудника");
            Console.WriteLine("0 - Выход");
            Console.WriteLine();
        }

        /// <summary>
        /// Выводит список всех сотрудников с их должностью, характеристиками, банком и зарплатой.
        /// </summary>
        private void ShowEmployees()
        {
            Console.WriteLine();
            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.");
                return;
            }

            Console.WriteLine("Список сотрудников:");
            for (int i = 0; i < employees.Count; i++)
            {
                Employee employee = employees[i];
                Console.WriteLine((i + 1) + ". " + employee.Name + " | " + employee.GetInfo());
                Console.WriteLine("   Базовая зарплата: " + employee.BaseSalary + " руб. | Банк: " + employee.BankService.Name + " | К перечислению: " + employee.CalculateSalary() + " руб.");
            }
        }

        /// <summary>
        /// Запрашивает у пользователя данные нового сотрудника и добавляет его в список.
        /// </summary>
        private void AddEmployee()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите должность:");
            Console.WriteLine("1 - Инженер");
            Console.WriteLine("2 - Менеджер");
            Console.WriteLine("3 - Учёный");
            int roleChoice = ReadIntInRange("Номер должности: ", 1, 3);

            string name = ReadNonEmptyString("Введите имя сотрудника: ", "Имя не может быть пустым.");
            double baseSalary = ReadPositiveDouble("Введите базовую зарплату: ");
            IBankService bankService = ChooseBankService();

            Employee newEmployee;
            if (roleChoice == 1)
            {
                newEmployee = new Engineer(name, baseSalary, bankService);
            }
            else if (roleChoice == 2)
            {
                newEmployee = new Manager(name, baseSalary, bankService);
            }
            else
            {
                newEmployee = new Scientist(name, baseSalary, bankService);
            }

            employees.Add(newEmployee);
            Console.WriteLine("Сотрудник добавлен: " + newEmployee.Name + " (" + newEmployee.GetInfo() + ").");
        }

        /// <summary>
        /// Оборачивает выбранного сотрудника декоратором IntermediateEnglishCertificate.
        /// Если характеристика уже добавлена, выводит сообщение и ничего не меняет.
        /// </summary>
        private void AddEnglishCertificate()
        {
            int index = SelectEmployeeIndex();
            if (index == -1)
            {
                return;
            }

            if (HasEnglishCertificate(employees[index]))
            {
                Console.WriteLine("У сотрудника уже есть характеристика «Английский Intermediate».");
                return;
            }

            Console.Write("Введите название сертификата (или нажмите Enter, чтобы пропустить): ");
            string examinationTitle = (Console.ReadLine() ?? "").Trim();

            int year = 0;
            if (examinationTitle != "")
            {
                year = ReadOptionalYear("Введите год получения сертификата (или нажмите Enter, чтобы пропустить): ");
            }

            employees[index] = new IntermediateEnglishCertificate(employees[index], examinationTitle, year);
            Console.WriteLine("Характеристика добавлена!");
            Console.WriteLine("Теперь информация о сотруднике: " + employees[index].Name + " | " + employees[index].GetInfo());
        }

        /// <summary>
        /// Оборачивает выбранного сотрудника декоратором AcademicDegree.
        /// Если характеристика уже добавлена, выводит сообщение и ничего не меняет.
        /// </summary>
        private void AddAcademicDegree()
        {
            int index = SelectEmployeeIndex();
            if (index == -1)
            {
                return;
            }

            if (HasAcademicDegree(employees[index]))
            {
                Console.WriteLine("У сотрудника уже есть характеристика «Учёная степень».");
                return;
            }

            Console.Write("Введите область наук (или нажмите Enter, чтобы пропустить): ");
            string scienceArea = (Console.ReadLine() ?? "").Trim();

            Console.Write("Введите тему диссертации (или нажмите Enter, чтобы пропустить): ");
            string dissertationTitle = (Console.ReadLine() ?? "").Trim();

            int year = ReadOptionalYear("Введите год защиты диссертации (или нажмите Enter, чтобы пропустить): ");

            employees[index] = new AcademicDegree(employees[index], scienceArea, dissertationTitle, year);
            Console.WriteLine("Характеристика добавлена!");
            Console.WriteLine("Теперь информация о сотруднике: " + employees[index].Name + " | " + employees[index].GetInfo());
        }

        /// <summary>
        /// Меняет банковскую стратегию выбранного сотрудника «на лету» и выводит пересчитанную зарплату.
        /// </summary>
        private void ChangeBankService()
        {
            int index = SelectEmployeeIndex();
            if (index == -1)
            {
                return;
            }

            Employee employee = employees[index];
            double oldSalary = employee.CalculateSalary();
            string oldBank = employee.BankService.Name;

            IBankService newBank = ChooseBankService();
            employee.BankService = newBank;

            double newSalary = employee.CalculateSalary();
            Console.WriteLine("Банк для сотрудника " + employee.Name + " изменён:");
            Console.WriteLine("Было:  " + oldBank + " -> " + oldSalary + " руб.");
            Console.WriteLine("Стало: " + employee.BankService.Name + " -> " + newSalary + " руб.");
        }

        /// <summary>
        /// Удаляет выбранного сотрудника из списка.
        /// </summary>
        private void DeleteEmployee()
        {
            int index = SelectEmployeeIndex();
            if (index == -1)
            {
                return;
            }

            string removedName = employees[index].Name;
            employees.RemoveAt(index);
            Console.WriteLine("Сотрудник «" + removedName + "» удалён.");
        }

        /// <summary>
        /// Проверяет, есть ли в цепочке декораторов сотрудника характеристика «Знание английского».
        /// </summary>
        /// <param name="employee">Сотрудник, у которого проверяется цепочка.</param>
        /// <returns>true, если декоратор IntermediateEnglishCertificate уже добавлен.</returns>
        private bool HasEnglishCertificate(Employee employee)
        {
            Employee current = employee;
            bool finished = false;

            while (!finished)
            {
                if (current is IntermediateEnglishCertificate)
                {
                    return true;
                }

                if (current is EmployeeDecorator)
                {
                    EmployeeDecorator decorator = (EmployeeDecorator)current;
                    current = decorator.Employee;
                }
                else
                {
                    finished = true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверяет, есть ли в цепочке декораторов сотрудника характеристика «Учёная степень».
        /// </summary>
        /// <param name="employee">Сотрудник, у которого проверяется цепочка.</param>
        /// <returns>true, если декоратор AcademicDegree уже добавлен.</returns>
        private bool HasAcademicDegree(Employee employee)
        {
            Employee current = employee;
            bool finished = false;

            while (!finished)
            {
                if (current is AcademicDegree)
                {
                    return true;
                }

                if (current is EmployeeDecorator)
                {
                    EmployeeDecorator decorator = (EmployeeDecorator)current;
                    current = decorator.Employee;
                }
                else
                {
                    finished = true;
                }
            }

            return false;
        }

        /// <summary>
        /// Показывает список сотрудников и просит пользователя выбрать номер сотрудника.
        /// </summary>
        /// <returns>Индекс выбранного сотрудника в списке или -1, если список пуст.</returns>
        private int SelectEmployeeIndex()
        {
            ShowEmployees();
            if (employees.Count == 0)
            {
                return -1;
            }

            int number = ReadIntInRange("Введите номер сотрудника: ", 1, employees.Count);
            return number - 1;
        }

        /// <summary>
        /// Предлагает пользователю выбрать банковский сервис (стратегию расчёта зарплаты).
        /// </summary>
        /// <returns>Выбранная реализация интерфейса IBankService.</returns>
        private IBankService ChooseBankService()
        {
            Console.WriteLine("Выберите банковский сервис:");
            Console.WriteLine("1 - Сбербанк (комиссия 1%)");
            Console.WriteLine("2 - Газпромбанк (комиссия 1,5%)");
            int choice = ReadIntInRange("Номер банка: ", 1, 2);

            if (choice == 1)
            {
                return new Sberbank();
            }
            return new Gazprombank();
        }

        /// <summary>
        /// Запрашивает у пользователя непустую строку и повторяет ввод при пустом значении.
        /// </summary>
        /// <param name="prompt">Подсказка для ввода.</param>
        /// <param name="errorMessage">Сообщение при пустом вводе.</param>
        /// <returns>Введённая непустая строка.</returns>
        private string ReadNonEmptyString(string prompt, string errorMessage)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            while (input == "")
            {
                Console.WriteLine(errorMessage);
                Console.Write(prompt);
                input = (Console.ReadLine() ?? "").Trim();
            }

            return input;
        }

        /// <summary>
        /// Запрашивает целое число в указанном диапазоне.
        /// </summary>
        /// <param name="prompt">Подсказка для ввода.</param>
        /// <param name="min">Минимально допустимое значение.</param>
        /// <param name="max">Максимально допустимое значение.</param>
        /// <returns>Корректное целое число из диапазона.</returns>
        private int ReadIntInRange(string prompt, int min, int max)
        {
            int result;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out result) || result < min || result > max)
            {
                Console.WriteLine("Введите число от " + min + " до " + max + ".");
                Console.Write(prompt);
            }
            return result;
        }

        
        /// <summary>
        /// Запрашивает положительное число для базовой зарплаты.
        /// Значения NaN и бесконечность не принимаются.
        /// </summary>
        /// <param name="prompt">Подсказка для ввода.</param>
        /// <returns>Положительное число (базовая зарплата).</returns>
        private double ReadPositiveDouble(string prompt)
        {
            double result = 0;
            bool correct = false;

            while (!correct)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
                {
                    if (!double.IsNaN(result) && !double.IsInfinity(result) && result > 0)
                    {
                        correct = true;
                    }
                }

                if (!correct)
                {
                    Console.WriteLine("Введите корректное положительное число.");
                }
            }

            return result;
        }

        /// <summary>
        /// Запрашивает необязательный год (от 1950 до текущего). Если пользователь нажал Enter — возвращает 0.
        /// </summary>
        /// <param name="prompt">Подсказка для ввода.</param>
        /// <returns>Введённый год или 0, если ввод пропущен.</returns>
        private int ReadOptionalYear(string prompt)
        {
            int currentYear = DateTime.Now.Year;
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();
                if (raw == "")
                {
                    return 0;
                }

                if (int.TryParse(raw, out int year) && year >= 1950 && year <= currentYear)
                {
                    return year;
                }

                Console.WriteLine("Введите корректный год (от 1950 до " + currentYear + ") или нажмите Enter.");
            }
        }

        /// <summary>
        /// Ожидает нажатия клавиши перед возвратом в главное меню.
        /// </summary>
        private void Pause()
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }
}
