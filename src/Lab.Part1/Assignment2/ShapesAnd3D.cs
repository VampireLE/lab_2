namespace Lab.Part1.Assignment2;

public interface IShape
{
    double GetArea();
    double GetPerimeter();
}

public sealed class Circle : IShape
{
    public double Radius { get; }

    public Circle(double radius) => Radius = radius;

    public double GetArea() => Math.PI * Radius * Radius;

    public double GetPerimeter() => 2 * Math.PI * Radius;
}

public sealed class Rectangle : IShape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public double GetArea() => Width * Height;

    public double GetPerimeter() => 2 * (Width + Height);
}

public static class ShapeInfo
{
    public static void PrintShapeInfo(IShape shape)
    {
        Console.WriteLine($"Площадь: {shape.GetArea():F2}, периметр: {shape.GetPerimeter():F2}");
    }
}

public interface I3DShape : IShape
{
    double GetVolume();
}

public sealed class Cube : I3DShape
{
    public double Edge { get; }

    public Cube(double edge) => Edge = edge;

    public double GetVolume() => Edge * Edge * Edge;

    public double GetArea() => 6 * Edge * Edge;

    public double GetPerimeter() => 12 * Edge;
}
