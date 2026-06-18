using System.Collections;

namespace PKIS_Lab5;

public class Magazine : Edition, IRateAndCopy, IEnumerable
{
    private Frequency _frequency;
    private List<Person> _editors;   
    private List<Article> _articles;

    public Magazine(string name, Frequency frequency, DateTime releaseDate, int circulation)
        : base(name, releaseDate, circulation)
    {
        _frequency = frequency;
        _editors = new List<Person>();
        _articles = new List<Article>();
    }

    public Magazine() : base()
    {
        _frequency = Frequency.Monthly;
        _editors = new List<Person>();
        _articles = new List<Article>();
    }

    public Frequency Frequency
    {
        get => _frequency;
        init => _frequency = value;
    }

    public List<Article> ArticlesList
    {
        get => _articles;
        init => _articles = value;
    }

    public List<Person> EditorsList
    {
        get => _editors;
        init => _editors = value;
    }

    public Edition EditionInfo
    {
        get => new Edition(_editionName, _releaseDate, _circulation);
        init
        {
            _editionName = value.EditionName;
            _releaseDate = value.ReleaseDate;
            _circulation = value.Circulation;
        }
    }

    public double Rating
    {
        get
        {
            if (_articles.Count == 0) return 0.0;
            double sum = 0;
            foreach (Article a in _articles)
                sum += a.Rating;
            return sum / _articles.Count;
        }
    }

    public bool this[Frequency freq] => _frequency == freq;

    public void AddArticles(params Article[] newArticles)
    {
        foreach (var a in newArticles)
            _articles.Add(a);
    }

    public void AddEditors(params Person[] newEditors)
    {
        foreach (var e in newEditors)
            _editors.Add(e);
    }

    public object DeepCopy()
    {
        Magazine copy = new Magazine(_editionName, _frequency, _releaseDate, _circulation);
        foreach (Article a in _articles)
            copy._articles.Add((Article)a.DeepCopy());
        foreach (Person e in _editors)
            copy._editors.Add((Person)e.DeepCopy());
        return copy;
    }

    public override string ToString()
    {
        string result = $"Журнал: \"{_editionName}\", Періодичність: {_frequency}, " +
                        $"Дата: {_releaseDate:dd.MM.yyyy}, Тираж: {_circulation}\n";
        result += "Редактори:\n";
        foreach (Person e in _editors)
            result += "  " + e.ToShortString() + "\n";
        result += "Статті:\n";
        foreach (Article a in _articles)
            result += "  " + a.ToString() + "\n";
        return result;
    }

    public virtual string ToShortString() =>
        $"Журнал: \"{_editionName}\", Періодичність: {_frequency}, " +
        $"Дата: {_releaseDate:dd.MM.yyyy}, Тираж: {_circulation}, " +
        $"Середній рейтинг: {Rating:F2}";

    public IEnumerator GetEnumerator() =>
        new MagazineEnumerator(_articles, _editors);

    public IEnumerable<Article> ArticlesAboveRating(double minRating)
    {
        foreach (Article a in _articles)
            if (a.Rating > minRating)
                yield return a;
    }

    public IEnumerable<Article> ArticlesWithKeyword(string keyword)
    {
        foreach (Article a in _articles)
            if (a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                yield return a;
    }

    public IEnumerable<Article> ArticlesByEditors()
    {
        foreach (Article a in _articles)
            foreach (Person e in _editors)
                if (a.Author == e) { yield return a; break; }
    }

    public IEnumerable<Person> EditorsWithoutArticles()
    {
        foreach (Person e in _editors)
        {
            bool hasArticle = false;
            foreach (Article a in _articles)
                if (a.Author == e) { hasArticle = true; break; }
            if (!hasArticle)
                yield return e;
        }
    }
}
