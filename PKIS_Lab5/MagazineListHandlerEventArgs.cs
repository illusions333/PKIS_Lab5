namespace PKIS_Lab5;

public delegate void MagazineListHandler(object source, MagazineListHandlerEventArgs args);

public class MagazineListHandlerEventArgs : EventArgs
{
    public string CollectionName { get; init; }
    public string ChangeInfo { get; init; }
    public int ElementIndex { get; init; }

    public MagazineListHandlerEventArgs(string collectionName, string changeInfo, int elementIndex)
    {
        CollectionName = collectionName;
        ChangeInfo = changeInfo;
        ElementIndex = elementIndex;
    }

    public MagazineListHandlerEventArgs() : this("Невідома колекція", "Невідома зміна", -1) { }

    public override string ToString() =>
        $"Колекція: \"{CollectionName}\" | Зміна: {ChangeInfo} | Номер елемента: {ElementIndex}";
}
