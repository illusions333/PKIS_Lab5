using System.Collections.Immutable;
using System.Diagnostics;
using System.Text;

namespace PKIS_Lab5;

/// <summary>
/// Порівняння часу пошуку елемента (Contains / ContainsKey) у трьох групах колекцій:
/// Standard (List, Dictionary), Immutable (ImmutableList, ImmutableDictionary)
/// та Sorted (SortedList, SortedDictionary). Ключем виступає Edition (базовий
/// підоб'єкт Magazine) та його рядкове представлення, значенням — сам Magazine.
/// </summary>
public class TestCollectionsComparison
{
    private const int ColWidth = 16;

    private readonly int _count;

    // ---------- Standard ----------
    private readonly List<Edition> _stdListEdition;
    private readonly List<string> _stdListString;
    private readonly Dictionary<Edition, Magazine> _stdDictEdition;
    private readonly Dictionary<string, Magazine> _stdDictString;

    // ---------- Immutable ----------
    private readonly ImmutableList<Edition> _immListEdition;
    private readonly ImmutableList<string> _immListString;
    private readonly ImmutableDictionary<Edition, Magazine> _immDictEdition;
    private readonly ImmutableDictionary<string, Magazine> _immDictString;

    // ---------- Sorted ----------
    private readonly SortedList<Edition, Magazine> _sortedListEdition;
    private readonly SortedList<string, Magazine> _sortedListString;
    private readonly SortedDictionary<Edition, Magazine> _sortedDictEdition;
    private readonly SortedDictionary<string, Magazine> _sortedDictString;

    public TestCollectionsComparison(int count)
    {
        _count = count;

        var tmpStdListEdition = new List<Edition>(count);
        var tmpStdListString = new List<string>(count);
        var tmpStdDictEdition = new Dictionary<Edition, Magazine>(count);
        var tmpStdDictString = new Dictionary<string, Magazine>(count);
        var tmpSortedListEdition = new SortedList<Edition, Magazine>(count);
        var tmpSortedListString = new SortedList<string, Magazine>(count);
        var tmpSortedDictEdition = new SortedDictionary<Edition, Magazine>();
        var tmpSortedDictString = new SortedDictionary<string, Magazine>();

        for (int i = 0; i < count; i++)
        {
            Magazine magazine = TestCollections.GenerateMagazine(i);
            Edition edition = magazine.EditionInfo;
            string key = edition.ToString();

            tmpStdListEdition.Add(edition);
            tmpStdListString.Add(key);
            tmpStdDictEdition.Add(edition, magazine);
            tmpStdDictString.Add(key, magazine);
            tmpSortedListEdition.Add(edition, magazine);
            tmpSortedListString.Add(key, magazine);
            tmpSortedDictEdition.Add(edition, magazine);
            tmpSortedDictString.Add(key, magazine);
        }

        _stdListEdition = tmpStdListEdition;
        _stdListString = tmpStdListString;
        _stdDictEdition = tmpStdDictEdition;
        _stdDictString = tmpStdDictString;

        _immListEdition = ImmutableList.CreateRange(tmpStdListEdition);
        _immListString = ImmutableList.CreateRange(tmpStdListString);
        _immDictEdition = tmpStdDictEdition.ToImmutableDictionary();
        _immDictString = tmpStdDictString.ToImmutableDictionary();

        _sortedListEdition = tmpSortedListEdition;
        _sortedListString = tmpSortedListString;
        _sortedDictEdition = tmpSortedDictEdition;
        _sortedDictString = tmpSortedDictString;
    }

    public void RunComparison()
    {
        Console.WriteLine("Кількість елементів: " + _count);
        Console.WriteLine();

        string[] labels = { "Перший", "Середній", "Останній", "Відсутній" };
        int[] indices = { 0, _count / 2, _count - 1, -1 };

        var header = new StringBuilder();
        header.Append("Колекція".PadRight(46));
        foreach (string lbl in labels)
            header.Append(lbl.PadLeft(ColWidth));
        Console.WriteLine(header.ToString());
        Console.WriteLine(new string('─', 46 + ColWidth * labels.Length));

        // Standard
        PrintRow("List<Edition>.Contains", indices, i => { var (e, _) = Resolve(i); return Measure(() => _stdListEdition.Contains(e)); });
        PrintRow("List<string>.Contains", indices, i => { var (_, k) = Resolve(i); return Measure(() => _stdListString.Contains(k)); });
        PrintRow("Dict<Edition,Mag>.ContainsKey", indices, i => { var (e, _) = Resolve(i); return Measure(() => _stdDictEdition.ContainsKey(e)); });
        PrintRow("Dict<string,Mag>.ContainsKey", indices, i => { var (_, k) = Resolve(i); return Measure(() => _stdDictString.ContainsKey(k)); });
        Console.WriteLine(new string('·', 46 + ColWidth * labels.Length));

        // Immutable
        PrintRow("ImmutableList<Edition>.Contains", indices, i => { var (e, _) = Resolve(i); return Measure(() => _immListEdition.Contains(e)); });
        PrintRow("ImmutableList<string>.Contains", indices, i => { var (_, k) = Resolve(i); return Measure(() => _immListString.Contains(k)); });
        PrintRow("ImmutableDict<Edition,Mag>.ContainsKey", indices, i => { var (e, _) = Resolve(i); return Measure(() => _immDictEdition.ContainsKey(e)); });
        PrintRow("ImmutableDict<string,Mag>.ContainsKey", indices, i => { var (_, k) = Resolve(i); return Measure(() => _immDictString.ContainsKey(k)); });
        Console.WriteLine(new string('·', 46 + ColWidth * labels.Length));

        // Sorted
        PrintRow("SortedList<Edition,Mag>.ContainsKey", indices, i => { var (e, _) = Resolve(i); return Measure(() => _sortedListEdition.ContainsKey(e)); });
        PrintRow("SortedList<string,Mag>.ContainsKey", indices, i => { var (_, k) = Resolve(i); return Measure(() => _sortedListString.ContainsKey(k)); });
        PrintRow("SortedDict<Edition,Mag>.ContainsKey", indices, i => { var (e, _) = Resolve(i); return Measure(() => _sortedDictEdition.ContainsKey(e)); });
        PrintRow("SortedDict<string,Mag>.ContainsKey", indices, i => { var (_, k) = Resolve(i); return Measure(() => _sortedDictString.ContainsKey(k)); });
        Console.WriteLine(new string('─', 46 + ColWidth * labels.Length));

        PrintLegend();
    }

    /// <summary>idx &lt; 0 означає "елемент, якого гарантовано немає в колекціях".</summary>
    private (Edition e, string k) Resolve(int idx)
    {
        if (idx < 0)
        {
            Magazine missing = TestCollections.GenerateMagazine(-1);
            Edition missingEdition = missing.EditionInfo;
            return (missingEdition, missingEdition.ToString());
        }

        Edition e = _stdListEdition[idx];
        return (e, e.ToString());
    }

    private void PrintRow(string label, int[] indices, Func<int, string> measure)
    {
        var sb = new StringBuilder();
        sb.Append(label.PadRight(46));
        foreach (int idx in indices)
            sb.Append(measure(idx).PadLeft(ColWidth));
        Console.WriteLine(sb.ToString());
    }

    private static string Measure(Func<bool> action)
    {
        action();
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        return sw.ElapsedTicks + " tck";
    }

    private static void PrintLegend()
    {
        Console.WriteLine();
        Console.WriteLine("Легенда:");
        Console.WriteLine(" Standard  — List: O(n), Dictionary: O(1) середнє (хеш-таблиця)");
        Console.WriteLine(" Immutable — ImmutableList: O(n), ImmutableDictionary: O(log n) (AVL-дерево)");
        Console.WriteLine(" Sorted    — SortedList: O(log n) бінарний пошук, SortedDictionary: O(log n) (червоно-чорне дерево)");
    }

    public static void ShowBuildCost(int count)
    {
        Console.WriteLine();
        Console.WriteLine(new string('─', 58));
        Console.WriteLine("  Час побудови колекцій для N = " + count);
        Console.WriteLine(new string('─', 58));

        var sw = new Stopwatch();

        sw.Restart();
        var sl = new List<Edition>(count);
        var sd = new Dictionary<Edition, Magazine>(count);
        var sds = new Dictionary<string, Magazine>(count);
        for (int i = 0; i < count; i++)
        {
            var magazine = TestCollections.GenerateMagazine(i);
            var e = magazine.EditionInfo;
            sl.Add(e);
            sd.Add(e, magazine);
            sds.Add(e.ToString(), magazine);
        }
        sw.Stop();
        Console.WriteLine("  [STD] List + 2×Dictionary            : " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        var _ = ImmutableList.CreateRange(sl);
        var _2 = sd.ToImmutableDictionary();
        var _3 = sds.ToImmutableDictionary();
        sw.Stop();
        Console.WriteLine("  [IMM] ImmutableList + 2×ImmutableDict : " + sw.ElapsedMilliseconds + " мс  (з готових STD)");

        sw.Restart();
        var sortL = new SortedList<Edition, Magazine>(count);
        var sortD = new SortedDictionary<Edition, Magazine>();
        for (int i = 0; i < count; i++)
        {
            var magazine = TestCollections.GenerateMagazine(i);
            var e = magazine.EditionInfo;
            sortL.Add(e, magazine);
            sortD.Add(e, magazine);
        }
        sw.Stop();
        Console.WriteLine("  [SRT] SortedList + SortedDictionary   : " + sw.ElapsedMilliseconds + " мс");

        Console.WriteLine(new string('─', 58));
    }
}
