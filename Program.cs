using Praktuchna_9_Stepoviy;
using Praktuchna_9_Stepoviy.Models;
using Praktuchna_9_Stepoviy.UI;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

var group = new StudentGroup("КН-21", "Комп'ютерні науки", course: 2);

SeedDemo(group);

var menu = new MenuHandler(group);
menu.Run();

static void SeedDemo(StudentGroup group)
{
    var students = new[]
    {
        CreateStudent("Іванченко Олександр Петрович", "12345678", new DateTime(2003, 5, 15),  "ivan@e.com",   94.5),
        CreateStudent("Петренко Марія Василівна",     "23456789", new DateTime(2002, 11, 20), "maria@e.com",  78.0),
        CreateStudent("Коваленко Дмитро Андрійович",  "34567890", new DateTime(2004, 3, 7),   "dmytro@e.com", 55.0),
        CreateStudent("Шевченко Анна Ігорівна",        "45678901", new DateTime(2003, 8, 25),  "anna@e.com",   91.0),
        CreateStudent("Бондаренко Сергій Олегович",   "56789012", new DateTime(2001, 12, 10), "serhii@e.com", 45.0),
    };

    foreach (var s in students)
        group.AddStudent(s);

    // Додаємо предмети першому студенту
    students[0].GradeJournal.AddGrade("Математика",    96);
    students[0].GradeJournal.AddGrade("Програмування", 93);
    students[0].GradeJournal.AddGrade("Фізика",        94);
    students[1].GradeJournal.AddGrade("Математика",    80);
    students[1].GradeJournal.AddGrade("Програмування", 76);
}

static Student CreateStudent(string name, string rb, DateTime dob, string email, double grade)
{
    var s = new Student(name, rb, dob, email, new DateTime(2022, 9, 1));
    s.UpdateAverageGrade(grade);
    return s;
}
