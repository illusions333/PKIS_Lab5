namespace PKIS_Lab5;

public class Program
{
    static void Main(string[] args)
    {
        PrintSection("Lab 5. Події колекції MagazineCollection та клас Listener");

        Person seedEditor = new Person("Тарас", "Гнатюк", new DateTime(1980, 6, 1));

        Magazine seed1 = new Magazine("Журнал-заготовка 1", Frequency.Monthly, new DateTime(2024, 1, 1), 1000);
        seed1.AddEditors(seedEditor);
        seed1.AddArticles(new Article(seedEditor, "Стаття-заготовка 1", 5.0));

        Magazine seed2 = new Magazine("Журнал-заготовка 2", Frequency.Weekly, new DateTime(2024, 2, 1), 2000);
        seed2.AddEditors(seedEditor);
        seed2.AddArticles(new Article(seedEditor, "Стаття-заготовка 2", 6.0));

        Magazine replacementViaIndexer = new Magazine("Заміна для col1[0] (через індексатор)", Frequency.Yearly, new DateTime(2025, 1, 1), 3000);
        replacementViaIndexer.AddEditors(seedEditor);
        replacementViaIndexer.AddArticles(new Article(seedEditor, "Нова стаття", 7.5));

        Console.WriteLine("Демонструємо 1-й спосіб заміни елемента — індексатор this[int] з init.");
        Console.WriteLine("Він може бути викликаний лише в блоці інціалізації об'єкта одразу після");
        Console.WriteLine("\"new MagazineCollection(...)\", тобто ДО того, як можна підписати слухачів.");
        Console.WriteLine("Подія MagazineReplaced тут згенерується, але поки що без жодного підписника.\n");

        MagazineCollection col1 = new MagazineCollection("Перша колекція", seed1, seed2)
        {
            [0] = replacementViaIndexer
        };

        MagazineCollection col2 = new MagazineCollection("Друга колекція");

        Listener listener1 = new Listener();
        col1.MagazineAdded += listener1.OnCollectionChanged;
        col1.MagazineReplaced += listener1.OnCollectionChanged;

        Listener listener2 = new Listener();
        col1.MagazineAdded += listener2.OnCollectionChanged;
        col1.MagazineReplaced += listener2.OnCollectionChanged;
        col2.MagazineAdded += listener2.OnCollectionChanged;
        col2.MagazineReplaced += listener2.OnCollectionChanged;

        Console.WriteLine("Слухачі підписані. Тепер всі подальші зміни будуть зафіксовані.\n");

        Console.WriteLine("Додаємо елементи за замовчуванням до col2 (AddDefaults) ...");
        col2.AddDefaults();

        Console.WriteLine("Додаємо новий журнал до col1 (AddMagazines) ...");
        Magazine extra1 = new Magazine("Додатковий журнал", Frequency.Monthly, new DateTime(2025, 3, 1), 4000);
        extra1.AddEditors(seedEditor);
        extra1.AddArticles(new Article(seedEditor, "Додаткова стаття", 8.0));
        col1.AddMagazines(extra1);

        Console.WriteLine("Демонструємо 2-й спосіб заміни елемента — метод Replace(int j, Magazine magazine).");
        Console.WriteLine("Замінюємо елемент №1 у col1 ...");
        Magazine replacementViaMethod1 = new Magazine("Заміна для col1[1] (через Replace)", Frequency.Monthly, new DateTime(2025, 4, 1), 5000);
        replacementViaMethod1.AddEditors(seedEditor);
        replacementViaMethod1.AddArticles(new Article(seedEditor, "Ще одна нова стаття", 7.0));
        col1.Replace(1, replacementViaMethod1);

        Console.WriteLine("Замінюємо елемент №0 у col2 (Replace) ...");
        Magazine replacementViaMethod2 = new Magazine("Заміна для col2[0] (через Replace)", Frequency.Yearly, new DateTime(2025, 5, 1), 6000);
        replacementViaMethod2.AddEditors(seedEditor);
        replacementViaMethod2.AddArticles(new Article(seedEditor, "Третя нова стаття", 6.5));
        col2.Replace(0, replacementViaMethod2);

        Console.WriteLine("Видаляємо елемент №0 з col1 (RemoveAt — подію не генерує за умовою варіанта) ...");
        col1.RemoveAt(0);

        Console.WriteLine("Видаляємо елемент №2 з col2 (RemoveAt) ...\n");
        col2.RemoveAt(2);

        PrintSection("Listener 1 (підписаний лише на col1)");
        Console.WriteLine(listener1.ToString());

        PrintSection("Listener 2 (підписаний на col1 та col2)");
        Console.WriteLine(listener2.ToString());

        Console.WriteLine("Стан col1 після всіх змін:");
        Console.WriteLine(col1.ToShortString());

        Console.WriteLine("Стан col2 після всіх змін:");
        Console.WriteLine(col2.ToShortString());

        PrintSection("Lab 3. Демонстрація Edition, MagazineCollection, LINQ");

        Console.WriteLine("=== Демонстрація Edition: IComparable, IComparer<Edition>, CirculationComparer ===");
        Edition e1 = new Edition("Бета-журнал", new DateTime(2024, 5, 1), 3000);
        Edition e2 = new Edition("Альфа-журнал", new DateTime(2024, 1, 1), 7000);

        Console.WriteLine($"CompareTo за назвою (\"{e1.EditionName}\" vs \"{e2.EditionName}\"): {e1.CompareTo(e2)}");
        Console.WriteLine($"Compare за датою (Edition реалізує IComparer<Edition>): {e1.Compare(e1, e2)}");
        CirculationComparer circComparer = new CirculationComparer();
        Console.WriteLine($"Compare за тиражем (допоміжний клас CirculationComparer): {circComparer.Compare(e1, e2)}");
        Console.WriteLine();
        

        Console.WriteLine("=== Створення колекції журналів (MagazineCollection) ===");
        MagazineCollection collection = new MagazineCollection();
        collection.AddDefaults();

        Person editor1 = new Person("Олена", "Бондар", new DateTime(1988, 4, 12));
        Article art1 = new Article(editor1, "Нові горизонти космонавтики", 9.8);
        Magazine extraMagazine = new Magazine("Космічні дослідження", Frequency.Weekly, new DateTime(2025, 1, 15), 8000);
        extraMagazine.AddEditors(editor1);
        extraMagazine.AddArticles(art1);
        collection.AddMagazines(extraMagazine);

        Console.WriteLine(collection.ToString());

        Console.WriteLine("=== Те саме у скороченому вигляді (ToShortString) ===");
        Console.WriteLine(collection.ToShortString());

        Console.WriteLine("=== Сортування за назвою видання (IComparable з Edition) ===");
        collection.SortByName();
        Console.WriteLine(collection.ToShortString());

        Console.WriteLine("=== Сортування за датою виходу (IComparer<Edition> з Edition) ===");
        collection.SortByDate();
        Console.WriteLine(collection.ToShortString());

        Console.WriteLine("=== Сортування за тиражем (CirculationComparer) ===");
        collection.SortByCirculation();
        Console.WriteLine(collection.ToShortString());

        Console.WriteLine("=== Максимальне значення середнього рейтингу статей (Max) ===");
        Console.WriteLine($"Максимальний середній рейтинг: {collection.MaxAverageRating:F2}");
        Console.WriteLine();

        Console.WriteLine("=== Фільтрація: журнали з періодичністю Frequency.Monthly (Where) ===");
        foreach (Magazine m in collection.MonthlyMagazines)
            Console.WriteLine("  " + m.ToShortString());
        Console.WriteLine();

        Console.WriteLine("=== RatingGroup: журнали з середнім рейтингом >= 8.0 (GroupBy + ToList) ===");
        foreach (Magazine m in collection.RatingGroup(8.0))
            Console.WriteLine("  " + m.ToShortString());
        Console.WriteLine();

        Console.WriteLine("=== Групування журналів за значенням середнього рейтингу статей (GroupBy) ===");
        foreach (var group in collection.GroupByRating())
        {
            Console.WriteLine($"Група (середній рейтинг ≈ {group.Key:F0}):");
            foreach (Magazine m in group)
                Console.WriteLine("  " + m.ToShortString());
        }
        Console.WriteLine();
        
        Console.WriteLine("=== TestCollections: вимірювання часу пошуку елементів (Standard) ===");
        int count = ReadPositiveInt("Введіть кількість елементів колекцій (ціле число > 0): ");
        TestCollections testCollections = new TestCollections(count);
        testCollections.MeasureSearchTime();

        // ---------- Lab 4: Standard vs Immutable vs Sorted ----------
        PrintSection("Lab 4. Standard vs Immutable vs Sorted — порівняння часу пошуку");

        int cmpCount = ReadPositiveInt("Введіть кількість елементів для порівняльного тесту (рекомендовано 1000–10000): ");

        TestCollectionsComparison.ShowBuildCost(cmpCount);

        Console.WriteLine($"\nСтворення TestCollectionsComparison ({cmpCount} елементів)...");
        TestCollectionsComparison comparison = new TestCollectionsComparison(cmpCount);

        PrintSection("Таблиця часу пошуку (тіки)");
        comparison.RunComparison();
    }

    static void PrintSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('═', 60));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('═', 60));
    }

    static int ReadPositiveInt(string prompt)
    {
        int result;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out result) && result > 0)
                return result;
            Console.WriteLine("Помилка введення! Будь ласка, введіть ціле число більше нуля.");
        }
    }
}
