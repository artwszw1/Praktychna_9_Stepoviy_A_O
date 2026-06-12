using System.Text;

namespace Praktuchna_9_Stepoviy.UI;

using Praktuchna_9_Stepoviy.Models;


public class MenuHandler
{
    private readonly StudentGroup _group;

    public MenuHandler(StudentGroup group) => _group = group;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ПР №9 — Колекції та узагальнені типи | Степовий А. О.     ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  1.  Додати студента                                       ║");
            Console.WriteLine("║  2.  Видалити студента                                     ║");
            Console.WriteLine("║  3.  Знайти студента                                       ║");
            Console.WriteLine("║  4.  Список усіх студентів                                 ║");
            Console.WriteLine("║  5.  Список за рейтингом (SortedDictionary)                ║");
            Console.WriteLine("║  6.  Відмінники (Repository.Where)                         ║");
            Console.WriteLine("║  7.  Невстигаючі (Repository.Where)                        ║");
            Console.WriteLine("║  8.  Статистика групи                                      ║");
            Console.WriteLine("║  9.  Демо: GenericStack<string> (LIFO)                     ║");
            Console.WriteLine("║ 10.  Демо: PriorityQueue<Student>                          ║");
            Console.WriteLine("║ 11.  Демо: Dictionary / SortedList / HashSet               ║");
            Console.WriteLine("║ 12.  Демо: Варіант 10 — GroupRanking (SortedDict+LinkedList)║");
            Console.WriteLine("║  0.  Вихід                                                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.Write("Ваш вибір: ");
            var input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (input)
                {
                    case "1":  AddStudentMenu(); break;
                    case "2":  RemoveStudentMenu(); break;
                    case "3":  FindStudentMenu(); break;
                    case "4":  ListAll(); break;
                    case "5":  Console.WriteLine(_group.Ranking.FormatRanking()); break;
                    case "6":  ListSubset("Відмінники", _group.GetExcellent()); break;
                    case "7":  ListSubset("Невстигаючі", _group.GetFailing()); break;
                    case "8":  Console.WriteLine(_group.GetStatistics()); break;
                    case "9":  StackDemo(); break;
                    case "10": PriorityQueueDemo(); break;
                    case "11": CollectionsDemo(); break;
                    case "12": RankingDemo(); break;
                    case "0":  Console.WriteLine("До побачення!"); return;
                    default:   Console.WriteLine("Невідома команда."); break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ПОМИЛКА] {ex.Message}");
                Console.ResetColor();
            }

            Console.Write("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }

    private void AddStudentMenu()
    {
        Console.WriteLine("─── Додати студента ───");
        Console.Write("ПІБ: ");
        var name = Console.ReadLine()!;
        Console.Write("Залікова (8 цифр): ");
        var rb = Console.ReadLine()!;
        Console.Write("Дата нар. (рррр-мм-дд): ");
        var dobStr = Console.ReadLine()!;
        Console.Write("Email: ");
        var email = Console.ReadLine()!;
        Console.Write("Середній бал (0–100): ");
        double.TryParse(Console.ReadLine(), out var grade);

        if (!DateTime.TryParse(dobStr, out var dob)) throw new ArgumentException($"Некоректна дата: {dobStr}");
        var s = new Student(name, rb, dob, email, new DateTime(2022, 9, 1));
        s.UpdateAverageGrade(grade);
        _group.AddStudent(s);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Додано: {s}");
        Console.ResetColor();
    }

    private void RemoveStudentMenu()
    {
        Console.Write("Номер залікової для видалення: ");
        var rb = Console.ReadLine()!;
        bool ok = _group.RemoveStudent(rb);
        Console.WriteLine(ok ? $"✓ Студента #{rb} видалено." : $"✗ Студента #{rb} не знайдено.");
    }

    private void FindStudentMenu()
    {
        Console.Write("Номер залікової: ");
        var rb = Console.ReadLine()!;
        var s = _group.FindStudent(rb);
        if (s is null) Console.WriteLine("✗ Не знайдено.");
        else { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine(s); Console.ResetColor(); }
    }

    private void ListAll()
    {
        var students = _group.GetAll();
        if (students.Count == 0) { Console.WriteLine("Група порожня."); return; }
        Console.WriteLine($"{"№",-4} {"ПІБ",-30} {"Залікова",-10} {"Бал",-6}");
        Console.WriteLine(new string('─', 54));
        int i = 1;
        foreach (var s in students)
            Console.WriteLine($"{i++,-4} {s.FullName,-30} {s.RecordBookNumber,-10} {s.AverageGrade,-6:F1}");
    }

    private void ListSubset(string title, IReadOnlyList<Student> students)
    {
        Console.WriteLine($"─── {title} ({students.Count}) ───");
        if (students.Count == 0) { Console.WriteLine("(порожньо)"); return; }
        foreach (var s in students) Console.WriteLine($"  {s}");
    }

    private void StackDemo()
    {
        Console.WriteLine("─── Демо: GenericStack<string> ───");
        var stack = new GenericStack<string>(4);
        string[] names = { "Іванченко О.", "Петренко М.", "Коваленко Д.", "Шевченко А.", "Бондаренко С." };
        Console.WriteLine("Push операції (LIFO — останній увійшов, перший вийшов):");
        foreach (var n in names)
        {
            stack.Push(n);
            Console.WriteLine($"  Push({n}) → Count={stack.Count}");
        }
        Console.WriteLine($"\nPeek: {stack.Peek()}");
        Console.WriteLine("\nPop операції:");
        while (!stack.IsEmpty)
            Console.WriteLine($"  Pop() → {stack.Pop()}");
        Console.WriteLine($"Після очищення Count={stack.Count}");
    }

    private void PriorityQueueDemo()
    {
        Console.WriteLine("─── Демо: PriorityQueue<Student> (мін-купа) ───");
        Console.WriteLine("Черга пріоритетів: менший пріоритет = обслуговується першим\n");
        var pq = new PriorityQueue<string>();
        var items = new[] {
            ("Видача стипендії Петренко М.", 3),
            ("Термінова сесійна заборгованість Коваленко Д.", 1),
            ("Консультація Іванченко О.", 5),
            ("Відрахування Бондаренко С.", 2),
            ("Переведення Шевченко А.", 4),
        };
        foreach (var (task, priority) in items)
        {
            pq.Enqueue(task, priority);
            Console.WriteLine($"  Enqueue(P{priority}): {task}");
        }
        Console.WriteLine($"\nОбробка у порядку пріоритетів (Count={pq.Count}):");
        while (!pq.IsEmpty)
            Console.WriteLine($"  Dequeue → {pq.Dequeue()}");
    }

    private void CollectionsDemo()
    {
        Console.WriteLine("─── Демо: Dictionary / SortedList / HashSet / Queue / Stack ───\n");
        var students = _group.GetAll();
        if (students.Count == 0) { Console.WriteLine("(додайте студентів для демонстрації)"); return; }

        // Dictionary<string, double> — бал по залікові
        Console.WriteLine("📚 Dictionary<string, double> — бал по номеру залікової:");
        var dict = new Dictionary<string, double>();
        foreach (var s in students) dict[s.RecordBookNumber] = s.AverageGrade;
        foreach (var kv in dict) Console.WriteLine($"  [{kv.Key}] = {kv.Value:F1}");

        // SortedList — автоматично відсортований
        Console.WriteLine("\n📊 SortedList<double, string> — відсортований за балом:");
        var sorted = new SortedList<double, string>();
        double offset = 0;
        foreach (var s in students) { sorted[s.AverageGrade + offset] = s.FullName; offset += 0.0001; }
        foreach (var kv in sorted) Console.WriteLine($"  {kv.Key:F1} → {kv.Value}");

        // HashSet — унікальні предмети всіх студентів
        Console.WriteLine("\n📝 HashSet<string> — унікальні предмети у журналах:");
        var subjects = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in students)
            foreach (var kv in s.GradeJournal.GetAll())
                subjects.Add(kv.Key);
        Console.WriteLine($"  Предметів: {subjects.Count} → [{string.Join(", ", subjects)}]");

        // Queue — черга на запис до деканату
        Console.WriteLine("\n🏛 Queue<string> — черга до деканату:");
        var queue = new Queue<string>();
        foreach (var s in students) queue.Enqueue(s.FullName);
        while (queue.Count > 0) Console.WriteLine($"  Dequeue → {queue.Dequeue()}");

        // Stack — скасування операцій
        Console.WriteLine("\n↩ Stack<string> — журнал дій (Undo-стек):");
        var undoStack = new Stack<string>();
        undoStack.Push("Додано Іванченко О.");
        undoStack.Push("Змінено бал Петренко М.");
        undoStack.Push("Видалено Коваленко Д.");
        while (undoStack.Count > 0) Console.WriteLine($"  Undo: {undoStack.Pop()}");
    }

    private void RankingDemo()
    {
        Console.WriteLine("─── Демо: Варіант 10 — GroupRanking ───");
        Console.WriteLine("Демонструє SortedDictionary<double, LinkedList<Student>>");
        Console.WriteLine("для побудови рейтингу групи з автоматичним сортуванням.\n");
        Console.WriteLine(_group.Ranking.FormatRanking());

        Console.WriteLine("Топ-студент групи:");
        var top = _group.Ranking.GetTopStudent();
        if (top is not null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  🏆 {top.FullName} | Бал: {top.AverageGrade:F1}");
            Console.ResetColor();
        }
        else Console.WriteLine("  (група порожня)");
    }
}
