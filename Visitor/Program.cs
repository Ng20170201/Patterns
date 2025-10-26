using System;
using System.Collections.Generic;

// Visitor interfejs
interface IVisitor
{
    void Visit(Circle circle);
    void Visit(Rectangle rectangle);
}

// Element interfejs
interface IShape
{
    void Accept(IVisitor visitor);
}

// Concrete Elements
class Circle : IShape
{
    public double Radius { get; set; }
    public Circle(double radius) { Radius = radius; }

    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}

class Rectangle : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}

// Concrete Visitor - crta oblike
class DrawVisitor : IVisitor
{
    public void Visit(Circle circle)
    {
        Console.WriteLine($"Drawing a circle with radius {circle.Radius}");
    }

    public void Visit(Rectangle rectangle)
    {
        Console.WriteLine($"Drawing a rectangle {rectangle.Width} x {rectangle.Height}");
    }
}

// Concrete Visitor - računa površinu
class AreaVisitor : IVisitor
{
    public void Visit(Circle circle)
    {
        double area = Math.PI * circle.Radius * circle.Radius;
        Console.WriteLine($"Area of circle: {area}");
    }

    public void Visit(Rectangle rectangle)
    {
        double area = rectangle.Width * rectangle.Height;
        Console.WriteLine($"Area of rectangle: {area}");
    }
}

// Klijent
class Program
{
    static void Main()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Circle(5),
            new Rectangle(4, 6)
        };

        IVisitor drawVisitor = new DrawVisitor();
        IVisitor areaVisitor = new AreaVisitor();

        foreach (var shape in shapes)
        {
            shape.Accept(drawVisitor);
            shape.Accept(areaVisitor);
        }
    }
}