using System;
using System.IO;
// ==== DRY ====
public enum MessageType { Error, Warning, Info }
public class MyLogger
{
    public void Write(string text, MessageType type)
    {
        Console.WriteLine($"[{type}] {text}");
    }
}
public static class AppSettings
{
    public static string DbConn { get; } = "Server=local;Db=test;User=admin;Pwd=123;";
}
public class DbService
{
    public void Open()
    {
        Console.WriteLine("Открыто соединение: " + AppSettings.DbConn);
    }
}
public class LogService
{
    public void Save(string text)
    {
        Console.WriteLine($"Сохраняю лог: {text}, строка: {AppSettings.DbConn}");
    }
}
// ==== KISS ====
public class SimpleProcessor
{
    public void ShowPositive(int[] arr)
    {
        if (arr == null || arr.Length == 0) return;
        foreach (var x in arr)
            if (x > 0) Console.WriteLine(x);
    }
    public int SafeDivide(int a, int b)
    {
        return b == 0 ? 0 : a / b;
    }
}
// ==== YAGNI ====
public class Person
{
    public string FullName { get; set; }
    public string Mail { get; set; }
}
public class TextFileReader
{
    public string Read(string path)
    {
        return File.ReadAllText(path);
    }
}
public class PdfReport
{
    public void Create()
    {
        Console.WriteLine("PDF отчет сформирован");
    }
}
// ==== Тест ====
class Program
{
    static void Main(string[] args)
    {
        var logger = new MyLogger();
        logger.Write("Что-то пошло не так", MessageType.Error);

        var db = new DbService();
        db.Open();

        var sp = new SimpleProcessor();
        sp.ShowPositive(new int[] { -2, 0, 3, 5 });
        Console.WriteLine("Деление: " + sp.SafeDivide(10, 2));

        var user = new Person { FullName = "Иван Иванов", Mail = "ivan@mail.com" };
        Console.WriteLine($"Пользователь: {user.FullName}, {user.Mail}");

        var report = new PdfReport();
        report.Create();
    }
}