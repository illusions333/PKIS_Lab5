using System.Collections;

namespace PKIS_Lab5;

public class MagazineEnumerator : IEnumerator
{
    private List<Article> _articles;
    private List<Person> _editors;
    private int _index = -1;
    private List<Article> _filtered;

    public MagazineEnumerator(List<Article> articles, List<Person> editors)
    {
        _articles = articles;
        _editors = editors;
        _filtered = new List<Article>();
        foreach (Article a in _articles)
        {
            bool isEditor = false;
            foreach (Person e in _editors)
                if (a.Author == e) { isEditor = true; break; }
            if (!isEditor)
                _filtered.Add(a);
        }
    }

    public object Current => _filtered[_index];

    public bool MoveNext()
    {
        _index++;
        return _index < _filtered.Count;
    }

    public void Reset() => _index = -1;
}
