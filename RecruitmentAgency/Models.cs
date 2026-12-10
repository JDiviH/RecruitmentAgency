using System;

namespace RecruitmentAgency
{
    // 1. Модель "Работодатель" (по ER-диаграмме и ПР № 7)
    public class Employer
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = "";
        public string ContactInfo { get; set; } = "";

        // Проверка корректности данных работодателя
        public bool Validate(out string error)
        {
            if (string.IsNullOrWhiteSpace(CompanyName))
            {
                error = "Укажите название организации!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ContactInfo))
            {
                error = "Укажите контактные данные работодателя!";
                return false;
            }
            error = "";
            return true;
        }
    }

    // 2. Модель "Вакансия" (по ER-диаграмме и ПР № 7)
    public class Vacancy
    {
        public int Id { get; set; }
        public int EmployerId { get; set; }
        public string CompanyName { get; set; } = ""; // для красивого вывода в таблице
        public string ContactInfo { get; set; } = ""; // для карточки просмотра
        public string Position { get; set; } = "";
        public string Requirements { get; set; } = "";
        public int RequiredExperience { get; set; }
        public string Education { get; set; } = "";
        public decimal Salary { get; set; }
        public string Schedule { get; set; } = "";

        // Проверка корректности данных вакансии
        public bool Validate(out string error)
        {
            if (EmployerId <= 0)
            {
                error = "Выберите работодателя из списка!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Position))
            {
                error = "Укажите наименование должности!";
                return false;
            }
            if (RequiredExperience < 0)
            {
                error = "Необходимый опыт не может быть отрицательным!";
                return false;
            }
            if (Salary < 0)
            {
                error = "Заработная плата не может быть отрицательной!";
                return false;
            }
            error = "";
            return true;
        }
    }

    // 3. Модель "Соискатель" (по ER-диаграмме и ПР № 7)
    public class Applicant
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string ContactInfo { get; set; } = "";

        // Проверка корректности данных соискателя (как в ПР № 8: возраст 18..65)
        public bool Validate(out string error)
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                error = "Укажите ФИО соискателя!";
                return false;
            }
            if (Age < 18 || Age > 65)
            {
                error = "Возраст соискателя должен быть от 18 до 65 лет!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ContactInfo))
            {
                error = "Укажите контактные данные соискателя!";
                return false;
            }
            error = "";
            return true;
        }
    }

    // 4. Модель "Резюме" (по ER-диаграмме и ПР № 7)
    public class Resume
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public string FullName { get; set; } = "";    // для вывода в таблице
        public int Age { get; set; }                  // для карточки просмотра
        public string ContactInfo { get; set; } = ""; // для карточки просмотра
        public string DesiredPosition { get; set; } = "";
        public string Education { get; set; } = "";
        public string Specialty { get; set; } = "";
        public int WorkExperience { get; set; }
        public string Skills { get; set; } = "";
        public decimal DesiredSalary { get; set; }

        // Проверка корректности данных резюме (соответствует Алгоритму 1 из ПР № 8)
        public bool Validate(out string error)
        {
            if (ApplicantId <= 0)
            {
                error = "Выберите соискателя из списка!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(DesiredPosition))
            {
                error = "Укажите желаемую должность!";
                return false;
            }
            if (WorkExperience < 0)
            {
                error = "Опыт работы не может быть отрицательным!";
                return false;
            }
            if (DesiredSalary < 0)
            {
                error = "Желаемая зарплата не может быть отрицательной!";
                return false;
            }
            error = "";
            return true;
        }
    }
}