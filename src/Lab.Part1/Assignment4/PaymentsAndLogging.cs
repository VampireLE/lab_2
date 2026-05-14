namespace Lab.Part1.Assignment4;

public interface IPayable
{
    void Pay(decimal amount);
}

public sealed class CreditCard : IPayable
{
    public string Holder { get; }

    public CreditCard(string holder) => Holder = holder;

    public void Pay(decimal amount) =>
        Console.WriteLine($"Оплата картой ({Holder}): {amount:C}");
}

public sealed class Cash : IPayable
{
    public void Pay(decimal amount) =>
        Console.WriteLine($"Оплата наличными: {amount:C}");
}

public static class PaymentProcessor
{
    public static void ProcessPayment(IPayable method, decimal amount) =>
        method.Pay(amount);
}

public interface ILogger
{
    void Log(string message);
}

public sealed class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[LOG] {message}");
}

public sealed class FileLogger : ILogger
{
    private readonly string _path;

    public FileLogger(string path) => _path = path;

    public void Log(string message)
    {
        File.AppendAllText(_path, $"{DateTime.Now:O} {message}{Environment.NewLine}");
    }
}

public static class WorkRunner
{
    public static void DoWork(ILogger logger)
    {
        logger.Log("Начало работы.");
        logger.Log("Промежуточный шаг выполнен.");
        logger.Log("Работа завершена.");
    }
}
