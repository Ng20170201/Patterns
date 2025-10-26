// 1. Mediator interfejs
public interface IMediator
{
    void Send(string message, Colleague colleague);
}

// 2. Apstraktna klasa Colleague
public abstract class Colleague
{
    protected IMediator mediator;

    public Colleague(IMediator mediator)
    {
        this.mediator = mediator;
    }
}

// 3. Konkretne kolege
public class ConcreteColleague1 : Colleague
{
    public ConcreteColleague1(IMediator mediator) : base(mediator) { }

    public void Send(string message)
    {
        mediator.Send(message, this);
    }

    public void Notify(string message)
    {
        Console.WriteLine("Colleague1 received: " + message);
    }
}

public class ConcreteColleague2 : Colleague
{
    public ConcreteColleague2(IMediator mediator) : base(mediator) { }

    public void Send(string message)
    {
        mediator.Send(message, this);
    }

    public void Notify(string message)
    {
        Console.WriteLine("Colleague2 received: " + message);
    }
}

// 4. Konkretni mediator
public class ConcreteMediator : IMediator
{
    public ConcreteColleague1 Colleague1 { get; set; }
    public ConcreteColleague2 Colleague2 { get; set; }

    public void Send(string message, Colleague colleague)
    {
        if (colleague == Colleague1)
            Colleague2.Notify(message);
        else
            Colleague1.Notify(message);
    }
}

// 5. Korišćenje
class Program
{
    static void Main()
    {
        var mediator = new ConcreteMediator();

        var c1 = new ConcreteColleague1(mediator);
        var c2 = new ConcreteColleague2(mediator);

        mediator.Colleague1 = c1;
        mediator.Colleague2 = c2;

        c1.Send("Hello from Colleague1");
        c2.Send("Hi from Colleague2");
    }
}