using System;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void TurnOn() => Console.WriteLine("Light is ON");
    public void TurnOff() => Console.WriteLine("Light is OFF");
}

public class TurnOnLightCommand : ICommand
{
    private readonly Light _light;

    public TurnOnLightCommand(Light light)
    {
        _light = light;
    }

    public void Execute() => _light.TurnOn();
    public void Undo() => _light.TurnOff();
}
public class TurnOffLightCommand : ICommand
{
    private readonly Light _light;

    public TurnOffLightCommand(Light light)
    {
        _light = light;
    }

    public void Execute() => _light.TurnOff();
    public void Undo() => _light.TurnOn();
}
public class RemoteControl
{
    private ICommand _command;

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        _command.Execute();
    }

    public void PressUndo()
    {
        _command.Undo();
    }
}

class Program
{
    static void Main(string[] args)
    {
        var light = new Light();

        var turnOn = new TurnOnLightCommand(light);
        var turnOff = new TurnOffLightCommand(light);

        var remote = new RemoteControl();

        remote.SetCommand(turnOn);
        remote.PressButton();  // Light is ON

        remote.PressUndo();    // Light is OFF

        remote.SetCommand(turnOff);
        remote.PressButton();  // Light is OFF
    }
}
