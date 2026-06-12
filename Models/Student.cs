using System.Text.RegularExpressions;

namespace Praktuchna_9_Stepoviy.Models;

// ═══════════════════════════════════════════════════════
// БАЗОВІ КЛАСИ (спрощена ієрархія з ПР5)
// ═══════════════════════════════════════════════════════

public class Student
{
    private string _fullName = null!;
    private double _averageGrade;

    public string FullName
    {
        get => _fullName;
        set
        {
            var t = value?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(t) || t.Length < 5)
                throw new ArgumentException("Некоректне ПІБ.");
            _fullName = t;
        }
    }

    public string RecordBookNumber { get; init; }
    public DateTime DateOfBirth { get; init; }
    public string PersonalEmail { get; init; }
    public DateTime EnrollmentDate { get; init; }
    public string Notes { get; set; } = "";

    public double AverageGrade
    {
        get => _averageGrade;
        private set
        {
            if (value < 0 || value > 100) throw new ArgumentOutOfRangeException(nameof(value), "Оцінка поза діапазоном 0–100.");
            _averageGrade = value;
        }
    }

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - DateOfBirth.Year;
            if (DateOfBirth > today.AddYears(-age)) age--;
            return age;
        }
    }

    public GradeJournal GradeJournal { get; } = new();

    public Student(string fullName, string recordBookNumber, DateTime dob, string email, DateTime enroll)
    {
        if (!Regex.IsMatch(recordBookNumber ?? "", @"^\d{8}$"))
            throw new ArgumentException($"Некоректний номер залікової: '{recordBookNumber}'.");
        FullName = fullName;
        RecordBookNumber = recordBookNumber!;
        DateOfBirth = dob;
        PersonalEmail = email;
        EnrollmentDate = enroll;
    }

    public void UpdateAverageGrade(double grade) => AverageGrade = grade;

    public override string ToString() =>
        $"{FullName,-30} #{RecordBookNumber}  Бал: {AverageGrade:F1}";
}

public class GradeJournal
{
    private readonly Dictionary<string, double> _grades = new();
    public void AddGrade(string subject, double grade)
    {
        if (grade < 0 || grade > 100) throw new ArgumentOutOfRangeException(nameof(grade));
        _grades[subject.Trim()] = grade;
    }
    public double RecalculateAverage() => _grades.Count == 0 ? 0 : _grades.Values.Average();
    public IReadOnlyDictionary<string, double> GetAll() => _grades;
    public int Count => _grades.Count;
}
