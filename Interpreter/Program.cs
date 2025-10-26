using System;
using System.Collections.Generic;

// 1. Context
public class Context
{
    public string Expression { get; set; }
    public int Output { get; set; }
}

// 2. AbstractExpression
public interface IExpression
{
    void Interpret(Context context);
}

// 3. TerminalExpression (broj)
public class NumberExpression : IExpression
{
    private int _number;

    public NumberExpression(int number)
    {
        _number = number;
    }

    public void Interpret(Context context)
    {
        context.Output = _number;
    }
}

// 4. NonTerminalExpression (sabiranje)
public class AddExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          
    public AddExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public void Interpret(Context context)
    {
        _left.Interpret(context);
        int leftValue = context.Output;
        _right.Interpret(context);
        int rightValue = context.Output;
        context.Output = leftValue + rightValue;
    }
}

// 5. NonTerminalExpression (oduzimanje)
public class SubtractExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;

    public SubtractExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public void Interpret(Context context)
    {
        _left.Interpret(context);
        int leftValue = context.Output;
        _right.Interpret(context);
        int rightValue = context.Output;
        context.Output = leftValue - rightValue;
    }
}

// 6. Client
public class Program
{
    public static void Main()
    {
        Context context = new Context();

        // izražavamo (5 + 3) - 2
        IExpression expression = new SubtractExpression(
            new AddExpression(
                new NumberExpression(5),
                new NumberExpression(3)
            ),
            new NumberExpression(2)
        );

        expression.Interpret(context);
        Console.WriteLine($"Rezultat: {context.Output}");
    }
}