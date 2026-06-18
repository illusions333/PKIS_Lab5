using System.Diagnostics;

namespace PKIS_Lab5;

public class TestCollections
{
    private List<Edition> _editionsList;
    private List<string> _stringsList;
    private Dictionary<Edition, Magazine> _editionDictionary;
    private Dictionary<string, Magazine> _stringDictionary;

    public TestCollections(int count)
    {
        _editionsList = new List<Edition>();
        _stringsList = new List<string>();
        _editionDictionary = new Dictionary<Edition, Magazine>();
        _stringDictionary = new Dictionary<string, Magazine>();

        for (int i = 0; i < count; i++)
        {
            Magazine magazine = GenerateMagazine(i);
            Edition edition = magazine.EditionInfo; // TKey, що відповідає базовому підоб'єкту TValue
            string key = edition.ToString();

            _editionsList.Add(edition);
            _stringsList.Add(key);
            _editionDictionary[edition] = magazine;
            _stringDictionary[key] = magazine;
        }
    }

    /// <summary>
    /// Статичний метод для автоматичної генерації елементів колекцій.
    /// Відповідність між значенням i та базовим підоб'єктом Edition взаємно-однозначна:
    /// однаковому i завжди відповідає рівний (Equals) об'єкт Edition, різним i — різні об'єкти.
    /// </summary>
    public static Magazine GenerateMagazine(int i)
    {
        string name = $"Журнал №{i}";
        DateTime date = new DateTime(2000, 1, 1).AddDays(i);
        int circulation = 100 + i * 50;
        Frequency freq = (Frequency)(((i % 3) + 3) % 3);

        Magazine magazine = new Magazine(name, freq, date, circulation);

        Person author = new Person($"Автор{i}", $"Прізвище{i}", new DateTime(1980, 1, 1));
        magazine.AddEditors(author);
        magazine.AddArticles(new Article(author, $"Стаття №{i}", (i % 10) + 1));

        return magazine;
    }

    /// <summary>
    /// Вимірює час пошуку першого, центрального, останнього та відсутнього елементів
    /// у List&lt;Edition&gt;, List&lt;string&gt;, Dictionary&lt;Edition,Magazine&gt; та Dictionary&lt;string,Magazine&gt;.
    /// </summary>
    public void MeasureSearchTime()
    {
        int n = _editionsList.Count;
        if (n == 0)
        {
            Console.WriteLine("Колекції порожні, вимірювання неможливе.");
            return;
        }

        MeasureForIndex("першого", 0);
        MeasureForIndex("центрального", n / 2);
        MeasureForIndex("останнього", n - 1);

        // елемент, якого гарантовано немає в колекціях (індекс -1 поза діапазоном 0..n-1)
        Magazine missingMagazine = GenerateMagazine(-1);
        Edition missingEdition = missingMagazine.EditionInfo;
        string missingKey = missingEdition.ToString();
        MeasureSearch("відсутнього в колекціях", missingEdition, missingKey, missingMagazine);
    }

    private void MeasureForIndex(string label, int index)
    {
        Edition edition = _editionsList[index];
        string key = _stringsList[index];
        Magazine magazine = _editionDictionary[edition];
        MeasureSearch(label, edition, key, magazine);
    }

    private void MeasureSearch(string label, Edition edition, string key, Magazine magazine)
    {
        Console.WriteLine($"--- Пошук {label} елемента ---");

        Stopwatch sw = new Stopwatch();

        sw.Restart();
        bool foundInEditionsList = _editionsList.Contains(edition);
        sw.Stop();
        Console.WriteLine($"  List<Edition>.Contains({label}): знайдено={foundInEditionsList}, " +
                          $"час={sw.Elapsed.TotalMilliseconds:F6} мс ({sw.ElapsedTicks} тіків)");

        sw.Restart();
        bool foundInStringsList = _stringsList.Contains(key);
        sw.Stop();
        Console.WriteLine($"  List<string>.Contains({label}): знайдено={foundInStringsList}, " +
                          $"час={sw.Elapsed.TotalMilliseconds:F6} мс ({sw.ElapsedTicks} тіків)");

        sw.Restart();
        bool foundKeyInEditionDict = _editionDictionary.ContainsKey(edition);
        sw.Stop();
        Console.WriteLine($"  Dictionary<Edition,Magazine>.ContainsKey({label}): знайдено={foundKeyInEditionDict}, " +
                          $"час={sw.Elapsed.TotalMilliseconds:F6} мс ({sw.ElapsedTicks} тіків)");

        sw.Restart();
        bool foundKeyInStringDict = _stringDictionary.ContainsKey(key);
        sw.Stop();
        Console.WriteLine($"  Dictionary<string,Magazine>.ContainsKey({label}): знайдено={foundKeyInStringDict}, " +
                          $"час={sw.Elapsed.TotalMilliseconds:F6} мс ({sw.ElapsedTicks} тіків)");

        sw.Restart();
        bool foundValueInEditionDict = _editionDictionary.ContainsValue(magazine);
        sw.Stop();
        Console.WriteLine($"  Dictionary<Edition,Magazine>.ContainsValue({label}): знайдено={foundValueInEditionDict}, " +
                          $"час={sw.Elapsed.TotalMilliseconds:F6} мс ({sw.ElapsedTicks} тіків)");

        Console.WriteLine();
    }
}
