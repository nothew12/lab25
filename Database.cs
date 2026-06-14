using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Lab25
{
  
    public static class Database
    {
        public static string DbPath { get; private set; } = "";

        
        public static void Init(string folder)
        {
            DbPath = Path.Combine(folder, "dekanat.db");
            bool isNew = !File.Exists(DbPath);

            using var con = Open();
            using var cmd = con.CreateCommand();

            cmd.CommandText = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS departments (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    name        TEXT    NOT NULL UNIQUE,
    head        TEXT    NOT NULL,
    capacity    INTEGER NOT NULL DEFAULT 30
);

CREATE TABLE IF NOT EXISTS students (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    full_name   TEXT    NOT NULL,
    group_name  TEXT    NOT NULL,
    course      INTEGER NOT NULL DEFAULT 1,
    dept_id     INTEGER NOT NULL REFERENCES departments(id) ON DELETE CASCADE,
    email       TEXT,
    phone       TEXT
);

CREATE TABLE IF NOT EXISTS grades (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    student_id  INTEGER NOT NULL REFERENCES students(id) ON DELETE CASCADE,
    subject     TEXT    NOT NULL,
    grade       INTEGER NOT NULL CHECK(grade BETWEEN 1 AND 100),
    exam_date   TEXT    NOT NULL
);
";
            cmd.ExecuteNonQuery();

            if (isNew) Seed(con);
        }

        private static void Seed(SqliteConnection con)
        {
            Exec(con, @"
INSERT INTO departments(name,head,capacity) VALUES
  ('Комп''ютерні науки','Ковальчук О.М.',40),
  ('Програмна інженерія','Петренко В.І.',35),
  ('Математика','Бондаренко Т.Р.',30);

INSERT INTO students(full_name,group_name,course,dept_id,email,phone) VALUES
  ('Іваненко Андрій Сергійович', 'КН-21', 2, 1, 'ivanenko@uni.edu', '050-111-2233'),
  ('Мельник Олена Вікторівна',   'КН-21', 2, 1, 'melnyk@uni.edu',   '067-222-3344'),
  ('Гриценко Максим Олегович',   'КН-22', 1, 1, 'gryts@uni.edu',    '073-333-4455'),
  ('Сидоренко Юлія Іванівна',    'ПІ-21', 2, 2, 'sydor@uni.edu',    '063-444-5566'),
  ('Кравченко Роман Петрович',   'ПІ-22', 1, 2, 'krav@uni.edu',     '097-555-6677'),
  ('Бойко Наталія Дмитрівна',    'МТ-21', 2, 3, 'boyko@uni.edu',    '050-666-7788'),
  ('Лисенко Дмитро Анатолійович','КН-21', 2, 1, 'lysen@uni.edu',    '067-777-8899'),
  ('Ткаченко Ірина Олексіївна',  'ПІ-21', 2, 2, 'tkach@uni.edu',    '073-888-9900');

INSERT INTO grades(student_id,subject,grade,exam_date) VALUES
  (1,'Алгоритми та структури даних', 87,'2024-01-15'),
  (1,'Бази даних',                   92,'2024-01-20'),
  (1,'Операційні системи',           75,'2024-01-25'),
  (2,'Алгоритми та структури даних', 95,'2024-01-15'),
  (2,'Бази даних',                   88,'2024-01-20'),
  (3,'Вища математика',              70,'2024-01-18'),
  (3,'Програмування',                83,'2024-01-22'),
  (4,'Програмна інженерія',          91,'2024-01-16'),
  (4,'Бази даних',                   79,'2024-01-21'),
  (5,'Програмна інженерія',          65,'2024-01-16'),
  (6,'Математичний аналіз',          88,'2024-01-17'),
  (7,'Алгоритми та структури даних', 55,'2024-01-15'),
  (7,'Бази даних',                   62,'2024-01-20'),
  (8,'Програмна інженерія',          97,'2024-01-16'),
  (8,'Бази даних',                   84,'2024-01-21');
");
        }

        
        public static SqliteConnection Open()
        {
            var con = new SqliteConnection($"Data Source={DbPath}");
            con.Open();
            using var pragma = con.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return con;
        }

        private static void Exec(SqliteConnection con, string sql)
        {
            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
