using System.Collections.Generic;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику характеристику «Знание английского на уровне Intermediate».
    /// Позволяет указать наименование подтверждающего сертификата и год его получения.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Наименование подтверждающего сертификата или экзамена (например, IELTS, TOEFL, FCE).
        /// </summary>
        public string ExaminationTitle { get; set; }

        /// <summary>
        /// Год получения сертификата (0, если не указан).
        /// </summary>
        public int YearOfCertificate { get; set; }

        /// <summary>
        /// Добавляет сотруднику характеристику знания английского Intermediate с необязательными данными сертификата.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется характеристика.</param>
        /// <param name="examinationTitle">Наименование сертификата (можно оставить пустым).</param>
        /// <param name="yearOfCertificate">Год получения сертификата (0, если не указан).</param>
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle = "", int yearOfCertificate = 0)
            : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }

        /// <summary>
        /// Возвращает информацию об оборачиваемом сотруднике, дополненную сведениями о знании английского.
        /// </summary>
        /// <returns>Строка с должностью и характеристиками сотрудника.</returns>
        public override string GetInfo()
        {
            List<string> details = new List<string>();

            if (!string.IsNullOrWhiteSpace(ExaminationTitle))
            {
                details.Add("сертификат: " + ExaminationTitle);
            }
            if (YearOfCertificate > 0)
            {
                details.Add("год: " + YearOfCertificate);
            }

            if (details.Count == 0)
            {
                return Employee.GetInfo() + " | Английский Intermediate";
            }

            return Employee.GetInfo() + " | Английский Intermediate (" + string.Join(", ", details) + ")";
        }
    }
}
