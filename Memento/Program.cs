// 1. Memento
public class Memento
{
    public string State { get; }

    public Memento(string state)
    {
        State = state;
    }
}

// 2. Originator
public class Originator
{
    public string State { get; set; }

    public Memento SaveState()
    {
        return new Memento(State);
    }

    public void RestoreState(Memento memento)
    {
        State = memento.State;
    }
}

// 3. Caretaker
public class Caretaker
{
    private readonly List<Memento> _mementos = new List<Memento>();

    public void AddMemento(Memento memento)
    {
        _mementos.Add(memento);
    }

    public Memento GetMemento(int index)
    {
        return _mementos[index];
    }
}

// 4. Korišćenje
class Program
{
    static void Main()
    {
        var originator = new Originator();
        var caretaker = new Caretaker();

        originator.State = "State1";
        caretaker.AddMemento(originator.SaveState());

        originator.State = "State2";
        caretaker.AddMemento(originator.SaveState());

        originator.State = "State3";

        Console.WriteLine("Current State: " + originator.State);

        originator.RestoreState(caretaker.GetMemento(0));
        Console.WriteLine("Restored to: " + originator.State);

        originator.RestoreState(caretaker.GetMemento(1));
        Console.WriteLine("Restored to: " + originator.State);
    }
}
