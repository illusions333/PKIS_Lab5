namespace PKIS_Lab5;

public class ListEntry
{
    public string CollectionName { get; init; }
    public string EventInfo { get; init; }
    public int ElementIndex { get; init; }

    public ListEntry(string collectionName, string eventInfo, int elementIndex)
    {
        CollectionName = collectionName;
        EventInfo = eventInfo;
        ElementIndex = elementIndex;
    }

    public override string ToString() =>
        $"  Колекція: \"{CollectionName}\" | {EventInfo} | номер елемента: {ElementIndex}";
}
