namespace PKIS_Lab5;

public class Edition : IComparable, IComparer<Edition>
{
    protected string _editionName;
    protected DateTime _releaseDate;
    protected int _circulation;

    public Edition(string name, DateTime releaseDate, int circulation)
    {
        _editionName = name;
        _releaseDate = releaseDate;
        Circulation = circulation;
    }

    public Edition()
    {
        _editionName = "Без назви";
        _releaseDate = DateTime.Today;
        _circulation = 0;
    }

    public string EditionName
    {
        get => _editionName;
        init => _editionName = value;
    }

    public DateTime ReleaseDate
    {
        get => _releaseDate;
        init => _releaseDate = value;
    }

    public int Circulation
    {
        get => _circulation;
        init
        {
            if (value < 0)
                throw new ArgumentException("Тираж не може бути від'ємним. Допустимі значення: >= 0.");
            _circulation = value;
        }
    }

    public virtual object DeepCopy() =>
        new Edition(_editionName, _releaseDate, _circulation);

    public override bool Equals(object obj)
    {
        if (obj is Edition other)
            return _editionName == other._editionName &&
                   _releaseDate == other._releaseDate &&
                   _circulation == other._circulation;
        return false;
    }

    public static bool operator ==(Edition a, Edition b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Edition a, Edition b) => !(a == b);

    public override int GetHashCode() =>
        HashCode.Combine(_editionName, _releaseDate, _circulation);

    public override string ToString() =>
        $"Видання: \"{_editionName}\", Дата: {_releaseDate:dd.MM.yyyy}, Тираж: {_circulation}";

    // ---------- IComparable: порівняння за назвою видання ----------
    public int CompareTo(object obj)
    {
        if (obj is null) return 1;
        if (obj is not Edition other)
            throw new ArgumentException("Об'єкт для порівняння повинен бути типу Edition.", nameof(obj));
        return string.Compare(_editionName, other._editionName, StringComparison.Ordinal);
    }

    // ---------- IComparer<Edition>: порівняння за датою виходу видання ----------
    public int Compare(Edition x, Edition y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return DateTime.Compare(x._releaseDate, y._releaseDate);
    }
}
