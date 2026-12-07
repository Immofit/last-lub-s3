using System;
using System.Text;

namespace ConsoleApp
{
    /// <summary>
    /// Точка входа консольного приложения для практической работы №6.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Настраивает кодировку консоли и запускает пользовательское меню.
        /// </summary>
        /// <param name="args">Аргументы командной строки (не используются).</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            EmployeeMenu menu = new EmployeeMenu();
            menu.Run();
        }
    }
}
