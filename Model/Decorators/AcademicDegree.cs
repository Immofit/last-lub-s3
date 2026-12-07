using System.Collections.Generic;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику характеристику «Учёная степень».
    /// Позволяет указать область наук, тему диссертационной работы и год защиты.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Область наук, в которой получена учёная степень.
        /// </summary>
        public string ScienceArea { get; set; }

        /// <summary>
        /// Тема диссертационной работы.
        /// </summary>
        public string DissertationTitle { get; set; }

        /// <summary>
        /// Год защиты диссертации (0, если не указан).
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Добавляет сотруднику учёную степень с необязательными сведениями о диссертации.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется характеристика.</param>
        /// <param name="scienceArea">Область наук (можно оставить пустой).</param>
        /// <param name="dissertationTitle">Тема диссертации (можно оставить пустой).</param>
        /// <param name="year">Год защиты (0, если не указан).</param>
        public AcademicDegree(Employee employee, string scienceArea = "", string dissertationTitle = "", int year = 0)
            : base(employee)
        {
            ScienceArea = scienceArea;
            DissertationTitle = dissertationTitle;
            Year = year;
        }

        /// <summary>
        /// Возвращает информацию об оборачиваемом сотруднике, дополненную сведениями об учёной степени.
        /// </summary>
        /// <returns>Строка с должностью и характеристиками сотрудника.</returns>
        public override string GetInfo()
        {
            List<string> details = new List<string>();

            if (!string.IsNullOrWhiteSpace(ScienceArea))
            {
                details.Add("область наук: " + ScienceArea);
            }
            if (!string.IsNullOrWhiteSpace(DissertationTitle))
            {
                details.Add("диссертация: \"" + DissertationTitle + "\"");
            }
            if (Year > 0)
            {
                details.Add("год защиты: " + Year);
            }

            if (details.Count == 0)
            {
                return Employee.GetInfo() + " | Учёная степень";
            }

            return Employee.GetInfo() + " | Учёная степень (" + string.Join(", ", details) + ")";
        }
    }
}
