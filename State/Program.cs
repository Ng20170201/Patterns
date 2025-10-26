using System;

// State interfejs
interface IATMState
{
    void InsertCard();
    void EjectCard();
    void EnterPin(int pin);
}

// Context
class ATMMachine
{
    public IATMState NoCardState { get; private set; }
    public IATMState HasCardState { get; private set; }
    public IATMState CorrectPinState { get; private set; }

    public IATMState CurrentState { get; set; }

    public ATMMachine()
    {
        NoCardState = new NoCardState(this);
        HasCardState = new HasCardState(this);
        CorrectPinState = new CorrectPinState(this);

        CurrentState = NoCardState; // početno stanje
    }

    // delegiranje poziva trenutnom stanju
    public void InsertCard() => CurrentState.InsertCard();
    public void EjectCard() => CurrentState.EjectCard();
    public void EnterPin(int pin) => CurrentState.EnterPin(pin);
}

// Concrete states
class NoCardState : IATMState
{
    private ATMMachine _atm;
    public NoCardState(ATMMachine atm) => _atm = atm;

    public void InsertCard()
    {
        Console.WriteLine("Card inserted.");
        _atm.CurrentState = _atm.HasCardState;
    }

    public void EjectCard() => Console.WriteLine("No card to eject.");
    public void EnterPin(int pin) => Console.WriteLine("Insert card first.");
}

class HasCardState : IATMState
{
    private ATMMachine _atm;
    public HasCardState(ATMMachine atm) => _atm = atm;

    public void InsertCard() => Console.WriteLine("Card already inserted.");
    public void EjectCard()
    {
        Console.WriteLine("Card ejected.");
        _atm.CurrentState = _atm.NoCardState;
    }

    public void EnterPin(int pin)
    {
        if (pin == 1234)
        {
            Console.WriteLine("Correct PIN entered.");
            _atm.CurrentState = _atm.CorrectPinState;
        }
        else
        {
            Console.WriteLine("Incorrect PIN.");
        }
    }
}

class CorrectPinState : IATMState
{
    private ATMMachine _atm;
    public CorrectPinState(ATMMachine atm) => _atm = atm;

    public void InsertCard() => Console.WriteLine("Already have a card.");
    public void EjectCard()
    {
        Console.WriteLine("Card ejected.");
        _atm.CurrentState = _atm.NoCardState;
    }

    public void EnterPin(int pin) => Console.WriteLine("PIN already entered.");
}

// Test
class Program
{
    static void Main()
    {
        var atm = new ATMMachine();

        atm.InsertCard(); // Card inserted
        atm.EnterPin(1234); // Correct PIN entered
        atm.EjectCard(); // Card ejected
    }
}
