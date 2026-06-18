using System.Linq;

namespace PKIS_Lab5;

public class MagazineCollection
{
    private List<Magazine> _magazines;

    public string CollectionName { get; init; }

    public event MagazineListHandler? MagazineAdded;
    public event MagazineListHandler? MagazineReplaced;

    public MagazineCollection(string collectionName = "MagazineCollection")
    {
        CollectionName = collectionName;
        _magazines = new List<Magazine>();
    }

    /// <summary>
    /// Конструктор, що одразу наповнює колекцію переданими журналами (через AddMagazines,
    /// тож подія MagazineAdded генерується і для цих елементів). Корисний для того, щоб у
    /// тому ж вираженні створення об'єкта одразу скористатись індексатором this[int] з init,
    /// — адже init-аксесор можна викликати лише в блоці інціалізації об'єкта одразу після
    /// виклику конструктора, а на цей момент у списку мають вже бути елементи з потрібним
    /// індексом.
    /// </summary>
    public MagazineCollection(string collectionName, params Magazine[] initialMagazines)
        : this(collectionName)
    {
        AddMagazines(initialMagazines);
    }

    public List<Magazine> Magazines => _magazines;

    /// <summary>
    /// Індексатор для доступу до елемента списку List&lt;Magazine&gt; за номером.
    /// Присвоєння (init) генерує подію MagazineReplaced. Через обмеження мови C# init-аксесор
    /// можна викликати лише в блоці інціалізації об'єкта, одразу після "new MagazineCollection(...)".
    /// </summary>
    public Magazine this[int index]
    {
        get => _magazines[index];
        init
        {
            _magazines[index] = value;
            OnMagazineReplaced(index);
        }
    }

    /// <summary>Замінює елемент з номером j на magazine. Якщо такого елемента немає — повертає false.</summary>
    public bool Replace(int j, Magazine magazine)
    {
        if (j < 0 || j >= _magazines.Count)
            return false;

        _magazines[j] = magazine;
        OnMagazineReplaced(j);
        return true;
    }

    /// <summary>Видаляє елемент з вказаним номером. Подію не генерує (не передбачено варіантом завдання).</summary>
    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _magazines.Count)
            return false;

        _magazines.RemoveAt(index);
        return true;
    }

    protected virtual void OnMagazineAdded(int index)
    {
        MagazineAdded?.Invoke(this, new MagazineListHandlerEventArgs(
            CollectionName,
            "До колекції додано елемент",
            index));
    }

    protected virtual void OnMagazineReplaced(int index)
    {
        MagazineReplaced?.Invoke(this, new MagazineListHandlerEventArgs(
            CollectionName,
            "У колекції замінено елемент",
            index));
    }

    public void AddDefaults()
    {
        Person p1 = new Person("Іван", "Петренко", new DateTime(1985, 5, 20));
        Person p2 = new Person("Оксана", "Коваль", new DateTime(1990, 8, 15));
        Person p3 = new Person("Микола", "Шевченко", new DateTime(1978, 1, 10));
        Person p4 = new Person("Ганна", "Мороз", new DateTime(1995, 3, 22));

        Magazine m1 = new Magazine("Наука і життя", Frequency.Monthly, new DateTime(2024, 3, 1), 5000);
        m1.AddEditors(p1, p2);
        m1.AddArticles(
            new Article(p1, "Квантові обчислення", 9.5),
            new Article(p2, "Штучний інтелект", 8.7));

        Magazine m2 = new Magazine("Технології сьогодні", Frequency.Weekly, new DateTime(2024, 6, 10), 12000);
        m2.AddEditors(p3);
        m2.AddArticles(
            new Article(p3, "Майбутнє енергетики", 7.2),
            new Article(p4, "Квантова фізика та майбутнє", 6.5));

        Magazine m3 = new Magazine("Річний огляд науки", Frequency.Yearly, new DateTime(2023, 12, 20), 2000);
        m3.AddEditors(p4, p1);
        m3.AddArticles(
            new Article(p2, "Огляд досягнень року", 8.0),
            new Article(p4, "Тенденції розвитку", 9.0));

        foreach (var m in new[] { m1, m2, m3 })
        {
            _magazines.Add(m);
            OnMagazineAdded(_magazines.Count - 1);
        }
    }
    
    public void AddMagazines(params Magazine[] newMagazines)
    {
        if (newMagazines == null) return;

        foreach (var m in newMagazines)
        {
            _magazines.Add(m);
            OnMagazineAdded(_magazines.Count - 1);
        }
    }
    
    public override string ToString()
    {
        if (_magazines.Count == 0)
            return $"{CollectionName} порожня.";

        string result = $"=== {CollectionName} (елементів: {_magazines.Count}) ===\n";
        int i = 1;
        foreach (Magazine m in _magazines)
        {
            result += $"--- Журнал {i} ---\n";
            result += m.ToString();
            i++;
        }
        return result;
    }

   
    public virtual string ToShortString()
    {
        if (_magazines.Count == 0)
            return $"{CollectionName} порожня.";

        string result = $"=== {CollectionName} (коротко, елементів: {_magazines.Count}) ===\n";
        int i = 1;
        foreach (Magazine m in _magazines)
        {
            result += $"{i}. \"{m.EditionName}\", Періодичність: {m.Frequency}, " +
                      $"Дата: {m.ReleaseDate:dd.MM.yyyy}, Тираж: {m.Circulation}, " +
                      $"Середній рейтинг статей: {m.Rating:F2}, " +
                      $"Редакторів: {m.EditorsList.Count}, Статей: {m.ArticlesList.Count}\n";
            i++;
        }
        return result;
    }
    
    public void SortByName() => _magazines.Sort();
    
    public void SortByDate() => _magazines.Sort(new Edition());
    
    public void SortByCirculation() => _magazines.Sort(new CirculationComparer());
    
    public double MaxAverageRating
    {
        get
        {
            const double defaultValue = -1.0;
            if (_magazines.Count == 0) return defaultValue;
            return _magazines.Max(m => m.Rating);
        }
    }
    
    public IEnumerable<Magazine> MonthlyMagazines =>
        _magazines.Where(m => m.Frequency == Frequency.Monthly);
    
    public List<Magazine> RatingGroup(double value)
    {
        return _magazines
            .GroupBy(m => m.Rating >= value)
            .Where(g => g.Key)
            .SelectMany(g => g)
            .ToList();
    }
    
    public IEnumerable<IGrouping<double, Magazine>> GroupByRating() =>
        _magazines.GroupBy(m => Math.Round(m.Rating, 0));
}
