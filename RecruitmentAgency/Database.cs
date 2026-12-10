using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace RecruitmentAgency
{
    public static class Database
    {
        // Файл базы данных создастся автоматически в папке с программой
        private static readonly string ConnectionString = "Data Source=agency.db";

        // 1. Создание таблиц и начальное заполнение при первом запуске
        public static void Initialize()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            // Включаем поддержку внешних ключей и каскадного удаления в SQLite
            using (var pragma = conn.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            // Создаём 4 таблицы строго по ER-диаграмме (ПР № 3)
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Employers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CompanyName TEXT NOT NULL,
                    ContactInfo TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Vacancies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployerId INTEGER NOT NULL,
                    Position TEXT NOT NULL,
                    Requirements TEXT,
                    RequiredExperience INTEGER NOT NULL,
                    Education TEXT,
                    Salary REAL NOT NULL,
                    Schedule TEXT,
                    FOREIGN KEY (EmployerId) REFERENCES Employers(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Applicants (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Age INTEGER NOT NULL,
                    ContactInfo TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Resumes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ApplicantId INTEGER NOT NULL,
                    DesiredPosition TEXT NOT NULL,
                    Education TEXT,
                    Specialty TEXT,
                    WorkExperience INTEGER NOT NULL,
                    Skills TEXT,
                    DesiredSalary REAL NOT NULL,
                    FOREIGN KEY (ApplicantId) REFERENCES Applicants(Id) ON DELETE CASCADE
                );";
                cmd.ExecuteNonQuery();
            }

            // Проверяем, пустая ли база — если да, добавляем тестовые примеры
            using (var checkCmd = conn.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM Employers;";
                long count = (long)(checkCmd.ExecuteScalar() ?? 0);
                if (count == 0)
                {
                    SeedData(conn);
                }
            }
        }

        // Начальные данные (чтобы при запуске таблицы сразу были заполнены)
        private static void SeedData(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            INSERT INTO Employers (CompanyName, ContactInfo) VALUES
            ('ООО «ТехноСофт»', 'г. Санкт-Петербург, Невский пр., 10, тел. +7 (812) 555-01-10'),
            ('АО «Невские Системы»', 'г. Санкт-Петербург, ул. Садовая, 25, hr@nevsys.ru'),
            ('ООО «Балтик Логистик»', 'г. Санкт-Петербург, Московский пр., 112, тел. +7 (812) 555-02-20');

            INSERT INTO Vacancies (EmployerId, Position, Requirements, RequiredExperience, Education, Salary, Schedule) VALUES
            (1, 'Программист C#', 'Знание C#, WinForms, SQL, ООП', 1, 'Высшее', 95000, 'Полный день'),
            (1, 'Тестировщик ПО', 'Ручное тестирование, составление тест-кейсов', 0, 'Среднее профессиональное', 65000, 'Удалённая работа'),
            (2, 'Системный аналитик', 'UML, SQL, разработка ТЗ по ГОСТ 34', 2, 'Высшее', 110000, 'Гибкий график'),
            (3, 'Администратор баз данных', 'SQLite, PostgreSQL, резервное копирование', 3, 'Высшее', 120000, 'Полный день');

            INSERT INTO Applicants (FullName, Age, ContactInfo) VALUES
            ('Иванов Иван Иванович', 24, '+7 (921) 111-22-33, ivanov@mail.ru'),
            ('Смирнова Анна Сергеевна', 21, '+7 (911) 222-33-44, smirnova@yandex.ru'),
            ('Кузнецов Дмитрий Алексеевич', 32, '+7 (905) 333-44-55, kuznetsov@gmail.com'),
            ('Соколова Елена Викторовна', 28, '+7 (981) 444-55-66, sokolova@mail.ru');

            INSERT INTO Resumes (ApplicantId, DesiredPosition, Education, Specialty, WorkExperience, Skills, DesiredSalary) VALUES
            (1, 'Программист C#', 'Высшее', 'Информационные системы и программирование', 2, 'C#, SQL, Git, Windows Forms', 90000),
            (2, 'Тестировщик ПО', 'Среднее профессиональное', 'Разработка программного обеспечения', 0, 'Тестирование белого и чёрного ящика, SQL', 60000),
            (3, 'Администратор баз данных', 'Высшее', 'Прикладная информатика', 4, 'SQL, оптимизация запросов, Linux', 115000),
            (4, 'Программист C#', 'Высшее', 'Программная инженерия', 1, 'C#, .NET, базы данных', 130000);
            ";
            cmd.ExecuteNonQuery();
        }

        // ==================== РАБОТОДАТЕЛИ ====================
        public static List<Employer> GetEmployers()
        {
            var list = new List<Employer>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, CompanyName, ContactInfo FROM Employers ORDER BY Id DESC;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Employer
                {
                    Id = r.GetInt32(0),
                    CompanyName = r.GetString(1),
                    ContactInfo = r.GetString(2)
                });
            }
            return list;
        }

        public static void AddEmployer(Employer emp)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Employers (CompanyName, ContactInfo) VALUES (@name, @contact);";
            cmd.Parameters.AddWithValue("@name", emp.CompanyName);
            cmd.Parameters.AddWithValue("@contact", emp.ContactInfo);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteEmployer(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using (var p = conn.CreateCommand()) { p.CommandText = "PRAGMA foreign_keys = ON;"; p.ExecuteNonQuery(); }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Employers WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== СОИСКАТЕЛИ ====================
        public static List<Applicant> GetApplicants()
        {
            var list = new List<Applicant>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, FullName, Age, ContactInfo FROM Applicants ORDER BY Id DESC;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Applicant
                {
                    Id = r.GetInt32(0),
                    FullName = r.GetString(1),
                    Age = r.GetInt32(2),
                    ContactInfo = r.GetString(3)
                });
            }
            return list;
        }

        public static void AddApplicant(Applicant app)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Applicants (FullName, Age, ContactInfo) VALUES (@fio, @age, @contact);";
            cmd.Parameters.AddWithValue("@fio", app.FullName);
            cmd.Parameters.AddWithValue("@age", app.Age);
            cmd.Parameters.AddWithValue("@contact", app.ContactInfo);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteApplicant(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using (var p = conn.CreateCommand()) { p.CommandText = "PRAGMA foreign_keys = ON;"; p.ExecuteNonQuery(); }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Applicants WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== ВАКАНСИИ (ПОИСК + CRUD) ====================
        public static List<Vacancy> SearchVacancies(string position = "", decimal minSalary = 0, string schedule = "")
        {
            var list = new List<Vacancy>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();

            string sql = @"
                SELECT v.Id, v.EmployerId, e.CompanyName, e.ContactInfo,
                       v.Position, v.Requirements, v.RequiredExperience, v.Education, v.Salary, v.Schedule
                FROM Vacancies v
                JOIN Employers e ON v.EmployerId = e.Id
                WHERE v.Salary >= @minSalary";

            cmd.Parameters.AddWithValue("@minSalary", (double)minSalary);

            if (!string.IsNullOrWhiteSpace(position))
            {
                sql += " AND LOWER(v.Position) LIKE @pos";
                cmd.Parameters.AddWithValue("@pos", "%" + position.Trim().ToLower() + "%");
            }
            if (!string.IsNullOrWhiteSpace(schedule) && schedule != "Все")
            {
                sql += " AND v.Schedule = @sched";
                cmd.Parameters.AddWithValue("@sched", schedule);
            }

            sql += " ORDER BY v.Id DESC;";
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Vacancy
                {
                    Id = r.GetInt32(0),
                    EmployerId = r.GetInt32(1),
                    CompanyName = r.GetString(2),
                    ContactInfo = r.GetString(3),
                    Position = r.GetString(4),
                    Requirements = r.IsDBNull(5) ? "" : r.GetString(5),
                    RequiredExperience = r.GetInt32(6),
                    Education = r.IsDBNull(7) ? "" : r.GetString(7),
                    Salary = (decimal)r.GetDouble(8),
                    Schedule = r.IsDBNull(9) ? "" : r.GetString(9)
                });
            }
            return list;
        }

        public static void AddVacancy(Vacancy v)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Vacancies (EmployerId, Position, Requirements, RequiredExperience, Education, Salary, Schedule)
                VALUES (@empId, @pos, @req, @exp, @edu, @sal, @sched);";
            cmd.Parameters.AddWithValue("@empId", v.EmployerId);
            cmd.Parameters.AddWithValue("@pos", v.Position);
            cmd.Parameters.AddWithValue("@req", v.Requirements);
            cmd.Parameters.AddWithValue("@exp", v.RequiredExperience);
            cmd.Parameters.AddWithValue("@edu", v.Education);
            cmd.Parameters.AddWithValue("@sal", (double)v.Salary);
            cmd.Parameters.AddWithValue("@sched", v.Schedule);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateVacancy(Vacancy v)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Vacancies
                SET EmployerId = @empId, Position = @pos, Requirements = @req,
                    RequiredExperience = @exp, Education = @edu, Salary = @sal, Schedule = @sched
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", v.Id);
            cmd.Parameters.AddWithValue("@empId", v.EmployerId);
            cmd.Parameters.AddWithValue("@pos", v.Position);
            cmd.Parameters.AddWithValue("@req", v.Requirements);
            cmd.Parameters.AddWithValue("@exp", v.RequiredExperience);
            cmd.Parameters.AddWithValue("@edu", v.Education);
            cmd.Parameters.AddWithValue("@sal", (double)v.Salary);
            cmd.Parameters.AddWithValue("@sched", v.Schedule);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteVacancy(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Vacancies WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== РЕЗЮМЕ (ПОИСК + CRUD + СОПОСТАВЛЕНИЕ) ====================
        public static List<Resume> SearchResumes(string position = "", string education = "", int minExp = 0, string skill = "")
        {
            var list = new List<Resume>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();

            string sql = @"
                SELECT r.Id, r.ApplicantId, a.FullName, a.Age, a.ContactInfo,
                       r.DesiredPosition, r.Education, r.Specialty, r.WorkExperience, r.Skills, r.DesiredSalary
                FROM Resumes r
                JOIN Applicants a ON r.ApplicantId = a.Id
                WHERE r.WorkExperience >= @minExp";

            cmd.Parameters.AddWithValue("@minExp", minExp);

            if (!string.IsNullOrWhiteSpace(position))
            {
                sql += " AND LOWER(r.DesiredPosition) LIKE @pos";
                cmd.Parameters.AddWithValue("@pos", "%" + position.Trim().ToLower() + "%");
            }
            if (!string.IsNullOrWhiteSpace(education) && education != "Все")
            {
                sql += " AND r.Education = @edu";
                cmd.Parameters.AddWithValue("@edu", education);
            }
            if (!string.IsNullOrWhiteSpace(skill))
            {
                sql += " AND LOWER(r.Skills) LIKE @skill";
                cmd.Parameters.AddWithValue("@skill", "%" + skill.Trim().ToLower() + "%");
            }

            sql += " ORDER BY r.Id DESC;";
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Resume
                {
                    Id = r.GetInt32(0),
                    ApplicantId = r.GetInt32(1),
                    FullName = r.GetString(2),
                    Age = r.GetInt32(3),
                    ContactInfo = r.GetString(4),
                    DesiredPosition = r.GetString(5),
                    Education = r.IsDBNull(6) ? "" : r.GetString(6),
                    Specialty = r.IsDBNull(7) ? "" : r.GetString(7),
                    WorkExperience = r.GetInt32(8),
                    Skills = r.IsDBNull(9) ? "" : r.GetString(9),
                    DesiredSalary = (decimal)r.GetDouble(10)
                });
            }
            return list;
        }

        // Автоматический подбор кандидатов под выбранную вакансию (Алгоритм 2 из ПР № 8)
        public static List<Resume> MatchCandidatesForVacancy(Vacancy vac)
        {
            var result = new List<Resume>();
            var allResumes = SearchResumes();
            foreach (var res in allResumes)
            {
                bool profMatch = res.DesiredPosition.Trim().Equals(vac.Position.Trim(), StringComparison.OrdinalIgnoreCase)
                                 || res.DesiredPosition.ToLower().Contains(vac.Position.ToLower());
                if (profMatch && res.WorkExperience >= vac.RequiredExperience && res.DesiredSalary <= vac.Salary)
                {
                    result.Add(res);
                }
            }
            return result;
        }

        public static void AddResume(Resume res)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Resumes (ApplicantId, DesiredPosition, Education, Specialty, WorkExperience, Skills, DesiredSalary)
                VALUES (@appId, @pos, @edu, @spec, @exp, @skills, @sal);";
            cmd.Parameters.AddWithValue("@appId", res.ApplicantId);
            cmd.Parameters.AddWithValue("@pos", res.DesiredPosition);
            cmd.Parameters.AddWithValue("@edu", res.Education);
            cmd.Parameters.AddWithValue("@spec", res.Specialty);
            cmd.Parameters.AddWithValue("@exp", res.WorkExperience);
            cmd.Parameters.AddWithValue("@skills", res.Skills);
            cmd.Parameters.AddWithValue("@sal", (double)res.DesiredSalary);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateResume(Resume res)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Resumes
                SET ApplicantId = @appId, DesiredPosition = @pos, Education = @edu,
                    Specialty = @spec, WorkExperience = @exp, Skills = @skills, DesiredSalary = @sal
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", res.Id);
            cmd.Parameters.AddWithValue("@appId", res.ApplicantId);
            cmd.Parameters.AddWithValue("@pos", res.DesiredPosition);
            cmd.Parameters.AddWithValue("@edu", res.Education);
            cmd.Parameters.AddWithValue("@spec", res.Specialty);
            cmd.Parameters.AddWithValue("@exp", res.WorkExperience);
            cmd.Parameters.AddWithValue("@skills", res.Skills);
            cmd.Parameters.AddWithValue("@sal", (double)res.DesiredSalary);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteResume(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Resumes WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}