namespace Lab.Part1.Assignment1;

public interface IMovable
{
    void Move(int x, int y);
}

public sealed class Point : IMovable
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int x, int y)
    {
        X += x;
        Y += y;
    }

    public override string ToString() => $"({X}, {Y})";
}

public interface IDrawable
{
    void Draw();
}

public sealed class Circle : IDrawable
{
    public double Radius { get; }

    public Circle(double radius) => Radius = radius;

    public void Draw() => Console.WriteLine($"Circle: r = {Radius}");
}

public sealed class Rectangle : IDrawable
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void Draw() => Console.WriteLine($"Rectangle: {Width} x {Height}");
}

public static class FigureDrawer
{
    public static void DrawAll(IEnumerable<IDrawable> figures)
    {
        foreach (var figure in figures)
            figure.Draw();
    }
}
