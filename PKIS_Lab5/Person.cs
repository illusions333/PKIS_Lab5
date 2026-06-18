namespace PKIS_Lab5;

public class Person
{
    private string _firstName;
    private string _lastName;
    private DateTime _birthDate;

    public Person(string firstName, string lastName, DateTime birthDate)
    {
        _firstName = firstName;
        _lastName = lastName;
        _birthDate = birthDate;
    }

    public Person()
    {
        _firstName = "Невідомо";
        _lastName = "Невідомо";
        _birthDate = DateTime.Today;
    }

    public string FirstName
    {
        get => _firstName;
        init => _firstName = value;
    }

    public string LastName
    {
        get => _lastName;
        init => _lastName = value;
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        init => _birthDate = value;
    }

    public int BirthYear
    {
        get => _birthDate.Year;
        set => _birthDate = new DateTime(value, _birthDate.Month, _birthDate.Day);
    }

    public override bool Equals(object obj)
    {
        if (obj is Person other)
            return _firstName == other._firstName &&
                   _lastName == other._lastName &&
                   _birthDate == other._birthDate;
        return false;
    }

    public static bool operator ==(Person a, Person b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Person a, Person b) => !(a == b);

    public override int GetHashCode() =>
        HashCode.Combine(_firstName, _lastName, _birthDate);

    public virtual object DeepCopy() =>
        new Person(_firstName, _lastName, _birthDate);

    public override string ToString() =>
        $"Ім'я: {_firstName}, Прізвище: {_lastName}, Дата народження: {_birthDate:dd.MM.yyyy}";

    public virtual string ToShortString() =>
        $"{_lastName} {_firstName}";
}
