# Звіт з практичної роботи №9
**Тема:** Колекції та узагальнені типи (Generics) в C#  
**Виконав:** Степовий А. О.  
**Варіант:** 10 — Рейтинг групи (GroupRanking) через SortedDictionary та LinkedList  
**Посилання на репозиторій:** https://github.com/artwszw1/Praktychna_9_Stepoviy_A_O

---

## Відповіді на завдання звіту

### 1. Що таке узагальнені типи (Generics) у C#? Які переваги вони дають?

**Узагальнені типи (Generics)** — це механізм мови C#, що дозволяє створювати класи, методи, інтерфейси та делегати, параметризовані типом даних. Параметр типу (`T`, `TKey`, `TValue` тощо) визначається при використанні, а не при оголошенні.

**Переваги:**
- **Типова безпека (Type Safety)**: помилки типів виявляються на етапі компіляції, а не у runtime.
- **Відсутність boxing/unboxing**: для значних типів (`int`, `double`, `struct`) не відбувається упаковка у `object`, що значно підвищує продуктивність.
- **Повторне використання коду**: один клас `Repository<T>` замінює окремі `StudentRepository`, `CourseRepository` тощо.
- **Читабельність**: код `Repository<Student>` очевидніший, ніж `ArrayList`.

---

### 2. Порівняйте основні колекції, які ви використали

| Колекція | Структура | Доступ O | Вставка O | Сортування | Застосування |
|---|---|---|---|---|---|
| `List<T>` | Масив, що розширюється | O(1) | O(1)* | Ні (ручне) | Основний репозиторій |
| `Dictionary<K,V>` | Хеш-таблиця | O(1) | O(1) | Ні | Бал по залікові |
| `SortedDictionary<K,V>` | Червоно-чорне дерево | O(log n) | O(log n) | **Так (auto)** | GroupRanking (варіант 10) |
| `SortedList<K,V>` | Масив пар | O(log n) | O(n) | **Так (auto)** | Відсортований перегляд |
| `HashSet<T>` | Хеш-таблиця | O(1) | O(1) | Ні | Унікальні предмети |
| `LinkedList<T>` | Двозв'язний список | O(n) | O(1) | Ні | Список з однаковим балом |
| `Queue<T>` | Масив (кільцевий) | O(1) | O(1) | Ні | Черга до деканату |
| `Stack<T>` | Масив | O(1) | O(1) | Ні | Undo-журнал |
| `PriorityQueue<T,P>` | Купа (heap) | O(log n) | O(log n) | **За пріоритетом** | Черга завдань |

---

### 3. Що таке IEnumerable<T> та IEnumerator<T>? Як ви їх реалізували?

- **`IEnumerable<T>`** — інтерфейс з методом `GetEnumerator()`. Дозволяє об'єкту використовуватись у `foreach`.
- **`IEnumerator<T>`** — власне ітератор з методами `MoveNext()`, `Reset()` та властивістю `Current`.

У класі `Repository<T>` реалізовано `IEnumerable<T>` делегуванням до `List<T>`:
```csharp
public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
```

Це дозволяє:
```csharp
var repo = new Repository<Student>(s => s.RecordBookNumber);
foreach (var student in repo)  // працює завдяки IEnumerable<T>
    Console.WriteLine(student);
```

---

### 4. Поясніть власну реалізацію GenericStack<T>

Власний стек реалізовано на базі масиву `T[]` з авторозширенням (×2 при переповненні):

```csharp
public void Push(T item)
{
    if (_top == _data.Length - 1)           // масив заповнений
    {
        var newData = new T[_data.Length * 2];
        Array.Copy(_data, newData, _data.Length);
        _data = newData;                     // розширюємо масив
    }
    _data[++_top] = item;
}

public T Pop()
{
    if (IsEmpty) throw new InvalidOperationException("Стек порожній.");
    var item = _data[_top];
    _data[_top--] = default!;               // GC не тримає посилання
    return item;
}
```

**Складність операцій:** Push — O(1) амортизована, Pop — O(1), Peek — O(1).

---

### 5. Поясніть реалізацію узагальненого репозиторію Repository<T>

```csharp
public class Repository<T> : IRepository<T>, IEnumerable<T> where T : class
{
    private readonly List<T> _items = new();
    private readonly Func<T, string> _keySelector;   // функція вилучення ключа

    public Repository(Func<T, string> keySelector)
    {
        _keySelector = keySelector;
    }

    public void Add(T item)
    {
        var key = _keySelector(item);
        if (_items.Any(x => _keySelector(x) == key))
            throw new InvalidOperationException($"Ключ '{key}' вже існує.");
        _items.Add(item);
    }
    ...
}
```

Використання для студентів:
```csharp
var repo = new Repository<Student>(s => s.RecordBookNumber);
```

Обмеження типу `where T : class` гарантує, що `T` — посилальний тип, що дозволяє повертати `null` при невдалому пошуку.

---

### 6. Поясніть варіант 10 — GroupRanking

**GroupRanking<T>** реалізує рейтинг групи з автоматичним сортуванням через комбінацію:
- `SortedDictionary<double, LinkedList<T>>` — ключ=бал (сортується автоматично), значення = список студентів з однаковим балом
- Компаратор зворотного порядку: `Comparer<double>.Create((a,b) => b.CompareTo(a))` — від більшого до меншого

```csharp
var _ranking = new SortedDictionary<double, LinkedList<T>>(
    Comparer<double>.Create((a, b) => b.CompareTo(a)));  // DESC

public void AddOrUpdate(T student)
{
    // 1. Видаляємо старий запис (якщо бал змінився)
    // 2. Додаємо до відповідного LinkedList за балом
    var grade = student.AverageGrade;
    if (!_ranking.TryGetValue(grade, out var list))
        _ranking[grade] = list = new LinkedList<T>();
    list.AddLast(student);
}
```

При `GetRanking()` перебір `SortedDictionary` повертає студентів від найбільшого до найменшого балу.

---

### 7. Для чого потрібні обмеження (constraints) типу?

| Constraint | Значення |
|---|---|
| `where T : class` | T — посилальний тип (дозволяє null) |
| `where T : struct` | T — значний тип (заборонено null) |
| `where T : new()` | T має конструктор без параметрів |
| `where T : ISomeInterface` | T реалізує інтерфейс |
| `where T : BaseClass` | T успадковує від BaseClass |

У проекті:
- `Repository<T> where T : class` — щоб `FindByKey` міг повернути `null`
- `GroupRanking<T> where T : Student` — щоб мати доступ до `AverageGrade`

---

### 8. Що нового ви дізналися під час виконання роботи?

- Освоїв проектування узагальнених класів та інтерфейсів (`IRepository<T>`, `Repository<T>`).
- Реалізував власний `GenericStack<T>` з авторозширенням масиву.
- Реалізував `PriorityQueue<T>` на основі min-heap (двійкова купа).
- Навчився комбінувати `SortedDictionary` та `LinkedList` для рейтингових систем (варіант 10).
- Закріпив різницю між `List`, `Dictionary`, `SortedDictionary`, `HashSet`, `Queue`, `Stack` та їх складності.
- Реалізував `IEnumerable<T>` для власного класу для підтримки `foreach`.

---

## Git-історія та коміти

```
*   Merge branch 'develop' into main (tag v9.0)
|\
| *   Merge branch 'feature/variant-10' into develop
| |\
| | * feat: Implement GroupRanking with SortedDictionary<double, LinkedList<T>> (Variant 10)
| |/
| *   Merge branch 'feature/menu-collections' into develop
| |\
| | * feat: Integrate all collections demos into console menu
| |/
| *   Merge branch 'feature/priority-queue' into develop
| |\
| | * feat: Implement generic PriorityQueue<T> with min-heap
| |/
| *   Merge branch 'feature/generic-stack' into develop
| |\
| | * feat: Implement generic GenericStack<T> with auto-resize
| |/
| *   Merge branch 'feature/repository' into develop
| |\
| | * feat: Implement generic Repository<T> with IRepository<T> and IEnumerable<T>
| |/
| * feat: Add base Student, GradeJournal and StudentGroup classes
|/
* Initial commit: Set up project structure
```
