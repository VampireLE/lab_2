using A1 = Lab.Part1.Assignment1;
using Lab.Part1.Assignment2;
using Lab.Part1.Assignment3;
using Lab.Part1.Assignment4;
using static Lab.Part1.Assignment2.ShapeInfo;
using static Lab.Part1.Assignment4.PaymentProcessor;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Часть 1. Лабораторная: интерфейсы ===\n");

Console.WriteLine("--- Задание 1 ---");
var point = new A1.Point(1, 2);
Console.WriteLine($"Точка до сдвига: {point}");
point.Move(3, -1);
Console.WriteLine($"Точка после Move(3, -1): {point}");

var figures = new List<A1.IDrawable>
{
    new A1.Circle(2.5),
    new A1.Rectangle(4, 5),
};
Console.WriteLine("Рисуем список IDrawable:");
A1.FigureDrawer.DrawAll(figures);

Console.WriteLine("\n--- Задание 2 ---");
PrintShapeInfo(new Circle(3));
PrintShapeInfo(new Rectangle(2, 6));
var cube = new Cube(2);
PrintShapeInfo(cube);
Console.WriteLine($"Объём куба: {cube.GetVolume():F2}");

Console.WriteLine("\n--- Задание 3 (ISP) ---");
IDevice legacyPrinter = new LegacyPrinter();
legacyPrinter.Print();
IDevice legacyScanner = new LegacyScanner();
legacyScanner.Scan();

var mfu = new MultifunctionDevice();
mfu.Print();
mfu.Scan();
mfu.Fax("+7-900-000-00-00");

Console.WriteLine("\n--- Задание 4 ---");
ProcessPayment(new CreditCard("Иванов И.И."), 1500.50m);
ProcessPayment(new Cash(), 200m);

var logPath = Path.Combine(Path.GetTempPath(), "lab_part1_log.txt");
try
{
    File.Delete(logPath);
}
catch
{
    /* ignore */
}

WorkRunner.DoWork(new ConsoleLogger());
WorkRunner.DoWork(new FileLogger(logPath));
Console.WriteLine($"Файловый лог записан: {logPath}");
if (File.Exists(logPath))
    Console.WriteLine(File.ReadAllText(logPath));
