namespace PKIS_Lab5;

public interface IRateAndCopy
{
    double Rating { get; }
    object DeepCopy();
}
