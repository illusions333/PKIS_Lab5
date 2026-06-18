namespace PKIS_Lab5;

public class Article : IRateAndCopy
{
    public Person Author { get; set; }
    public string Title { get; set; }
    public double Rating { get; set; }

    public Article(Person author, string title, double rating)
    {
        Author = author;
        Title = title;
        Rating = rating;
    }

    public Article()
    {
        Author = new Person();
        Title = "Без назви";
        Rating = 0.0;
    }

    public virtual object DeepCopy() =>
        new Article((Person)Author.DeepCopy(), Title, Rating);

    public override string ToString() =>
        $"Стаття: \"{Title}\", Автор: {Author.ToShortString()}, Рейтинг: {Rating:F2}";
}
