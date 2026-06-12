using System.Text;

namespace Praktuchna_9_Stepoviy.Models;

// ═══════════════════════════════════════════════════════
// РОЗШИРЕНА ГРУПА СТУДЕНТІВ на основі Repository<Student>
// ═══════════════════════════════════════════════════════

/// <summary>
/// Варіант 10: GroupRanking — узагальнений рейтинг студентів.
/// Зберігає відсортований рейтинг через SortedDictionary та LinkedList.
/// </summary>
public class GroupRanking<T> where T : Student
{
    // SortedDictionary: ключ = рейтинговий бал (desc через ReverseComparer), значення = студент
    private readonly SortedDictionary<double, LinkedList<T>> _ranking =
        new(Comparer<double>.Create((a, b) => b.CompareTo(a)));

    public int TotalStudents => _ranking.Values.Sum(l => l.Count);

    public void AddOrUpdate(T student)
    {
        // Видалити старий запис якщо є
        foreach (var kv in _ranking)
        {
            var node = kv.Value.FirstOrDefault(s => s.RecordBookNumber == student.RecordBookNumber);
            if (node is not null)
            {
                kv.Value.Remove(node);
                if (kv.Value.Count == 0) { _ranking.Remove(kv.Key); }
                break;
            }
        }
        var grade = student.AverageGrade;
        if (!_ranking.TryGetValue(grade, out var list))
        {
            list = new LinkedList<T>();
            _ranking[grade] = list;
        }
        list.AddLast(student);
    }

    public IEnumerable<(int Place, T Student)> GetRanking()
    {
        int place = 1;
        foreach (var kv in _ranking)
        {
            foreach (var s in kv.Value)
            {
                yield return (place, s);
                place++;
            }
        }
    }

    public T? GetTopStudent() => _ranking.FirstOrDefault().Value?.First?.Value;

    public string FormatRanking()
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔══ Рейтинг групи ══════════════════════════════════════╗");
        sb.AppendLine($"  {"Місце",-6} {"ПІБ",-30} {"Залікова",-10} {"Бал",5}");
        sb.AppendLine("  " + new string('─', 55));
        foreach (var (place, s) in GetRanking())
            sb.AppendLine($"  {place,-6} {s.FullName,-30} {s.RecordBookNumber,-10} {s.AverageGrade,5:F1}");
        sb.AppendLine("╚═══════════════════════════════════════════════════════╝");
        return sb.ToString();
    }
}

/// <summary>
/// Група студентів на базі узагальненого Repository&lt;Student&gt;.
/// </summary>
public class StudentGroup
{
    private readonly Repository<Student> _repo;
    public readonly GroupRanking<Student> Ranking = new();

    public string GroupName { get; }
    public string Specialty { get; }
    public int Course { get; }
    public int Count => _repo.Count;

    public StudentGroup(string groupName, string specialty, int course)
    {
        GroupName = groupName;
        Specialty = specialty;
        Course = course;
        _repo = new Repository<Student>(s => s.RecordBookNumber);
    }

    public void AddStudent(Student student)
    {
        _repo.Add(student);
        Ranking.AddOrUpdate(student);
    }

    public bool RemoveStudent(string rb) => _repo.Remove(rb);

    public Student? FindStudent(string rb) => _repo.FindByKey(rb);

    public IReadOnlyList<Student> GetAll() => _repo.GetAll();

    public IReadOnlyList<Student> GetByGradeDescending() =>
        _repo.OrderByDescending(s => s.AverageGrade);

    public IReadOnlyList<Student> GetExcellent() =>
        _repo.Where(s => s.AverageGrade >= 90).GetAll();

    public IReadOnlyList<Student> GetFailing() =>
        _repo.Where(s => s.AverageGrade < 50).GetAll();

    public string GetStatistics()
    {
        if (Count == 0) return "Група порожня.";
        var all = _repo.GetAll();
        var sb = new StringBuilder();
        sb.AppendLine($"══ Група: {GroupName} ({Specialty}, {Course} курс) ══");
        sb.AppendLine($"Студентів: {Count}");
        sb.AppendLine($"Середній бал: {all.Average(s => s.AverageGrade):F2}");
        sb.AppendLine($"Відмінники (≥90): {all.Count(s => s.AverageGrade >= 90)}");
        sb.AppendLine($"Невстигаючі (<50): {all.Count(s => s.AverageGrade < 50)}");
        sb.AppendLine($"Найкращий: {Ranking.GetTopStudent()?.FullName ?? "—"}");
        return sb.ToString();
    }
}
