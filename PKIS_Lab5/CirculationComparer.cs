namespace PKIS_Lab5;

public class CirculationComparer : IComparer<Edition>
{
    public int Compare(Edition x, Edition y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return x.Circulation.CompareTo(y.Circulation);
    }
}
