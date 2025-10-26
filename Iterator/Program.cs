// Iterator interfejs
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

// Kolekcija (Aggregate) interfejs
public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

// Konkretna kolekcija
public class BookCollection : IAggregate<string>
{
    private List<string> _books = new List<string>();

    public void AddBook(string book)
    {
        _books.Add(book);
    }

    public IIterator<string> CreateIterator()
    {
        return new BookIterator(this);
    }

    public List<string> GetBooks() => _books;
}

// Konkretan iterator
public class BookIterator : IIterator<string>
{
    private BookCollection _collection;
    private int _current = 0;

    public BookIterator(BookCollection collection)
    {
        _collection = collection;
    }

    public bool HasNext()
    {
        return _current < _collection.GetBooks().Count;
    }

    public string Next()
    {
        return _collection.GetBooks()[_current++];
    }
}

// Korišćenje
class Program
{
    static void Main()
    {
        BookCollection collection = new BookCollection();
        collection.AddBook("Clean Code");
        collection.AddBook("Design Patterns");
        collection.AddBook("The Pragmatic Programmer");

        var iterator = collection.CreateIterator();

        while (iterator.HasNext())
        {
            Console.WriteLine(iterator.Next());
        }
    }
}