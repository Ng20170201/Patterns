// 1. Strategy interface
public interface ITaxStrategy
{
    double CalculateTax(double amount);
}

// 2. Concrete strategies
public class StandardTaxStrategy : ITaxStrategy
{
    public double CalculateTax(double amount)
    {
        return amount * 0.2; // 20% poreza
    }
}

public class ReducedTaxStrategy : ITaxStrategy
{
    public double CalculateTax(double amount)
    {
        return amount * 0.1; // 10% poreza
    }
}

// 3. Context
public class TaxCalculator
{
    private ITaxStrategy _taxStrategy;

    // Setter za promenu strategije u runtime-u
    public void SetStrategy(ITaxStrategy taxStrategy)
    {
        _taxStrategy = taxStrategy;
    }

    public double Calculate(double amount)
    {
        if (_taxStrategy == null) throw new InvalidOperationException("Strategy not set.");
        return _taxStrategy.CalculateTax(amount);
    }
}

// 4. Korišćenje
class Program
{
    static void Main()
    {
        var calculator = new TaxCalculator();

        calculator.SetStrategy(new StandardTaxStrategy());
        Console.WriteLine(calculator.Calculate(1000)); // 200

        calculator.SetStrategy(new ReducedTaxStrategy());
        Console.WriteLine(calculator.Calculate(1000)); // 100
    }
}
