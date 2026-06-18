using System.Text;

namespace PKIS_Lab5;

/// <summary>
/// Накопичує інформацію про зміни в одній або декількох колекціях MagazineCollection,
/// підписуючись на події MagazineAdded та MagazineReplaced.
/// </summary>
public class Listener
{
    private readonly List<ListEntry> _changes = new();

    public IReadOnlyList<ListEntry> Changes => _changes;

    /// <summary>
    /// Спільний обробник подій MagazineAdded і MagazineReplaced — обидві події мають
    /// однакову сигнатуру (MagazineListHandler), тому на них можна підписати один метод.
    /// </summary>
    public void OnCollectionChanged(object source, MagazineListHandlerEventArgs args)
    {
        _changes.Add(new ListEntry(args.CollectionName, args.ChangeInfo, args.ElementIndex));
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Listener — зафіксовано {_changes.Count} подію(й):");
        foreach (var entry in _changes)
            sb.AppendLine(entry.ToString());
        return sb.ToString();
    }
}
