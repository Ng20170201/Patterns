public interface IObserver
{
    void Update(string message);
}

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

public class NewsAgency : ISubject
{
    private List<IObserver> _observers = new List<IObserver>();
    private string _news;

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_news);
        }
    }

    public void AddNews(string news)
    {
        _news = news;
        Notify(); // obavesti sve observere
    }
}
public class NewsReader : IObserver
{
    private string _name;

    public NewsReader(string name)
    {
        _name = name;
    }

    public void Update(string message)
    {
        Console.WriteLine($"{_name} received news: {message}");
    }
}

public class NewsAgency2
{
    public event Action<string> NewsPublished;

    public void AddNews(string news)
    {
        NewsPublished?.Invoke(news);
    }
}

class Program
{
    static void Main()
    {
        var agency = new NewsAgency();

        var reader1 = new NewsReader("Alice");
        var reader2 = new NewsReader("Bob");

        agency.Attach(reader1);
        agency.Attach(reader2);

        agency.AddNews("New C# version released!");
        // Alice i Bob će biti obavešteni


        var agency2 = new NewsAgency2();

        agency2.NewsPublished += message => Console.WriteLine("Alice got: " + message);
        agency2.NewsPublished += message => Console.WriteLine("Bob got: " + message);

        agency2.AddNews("C# 12 features!");
    }
}