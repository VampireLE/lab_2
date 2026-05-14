namespace Lab.Part1.Assignment3;

public interface IDevice
{
    void Print();
    void Scan();
    void Fax(string number);
}

public sealed class LegacyPrinter : IDevice
{
    public void Print() => Console.WriteLine("[LegacyPrinter] Печать документа.");

    public void Scan() { }

    public void Fax(string number) { }
}

public sealed class LegacyScanner : IDevice
{
    public void Print() { }

    public void Scan() => Console.WriteLine("[LegacyScanner] Сканирование.");

    public void Fax(string number) { }
}

public interface IPrinter
{
    void Print();
}

public interface IScanner
{
    void Scan();
}

public interface IFax
{
    void Fax(string number);
}

public sealed class Printer : IPrinter
{
    public void Print() => Console.WriteLine("[Printer] Печать.");
}

public sealed class Scanner : IScanner
{
    public void Scan() => Console.WriteLine("[Scanner] Сканирование.");
}

public sealed class MultifunctionDevice : IPrinter, IScanner, IFax
{
    public void Print() => Console.WriteLine("[МФУ] Печать.");

    public void Scan() => Console.WriteLine("[МФУ] Сканирование.");

    public void Fax(string number) => Console.WriteLine($"[МФУ] Факс на номер {number}.");
}
