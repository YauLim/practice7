using System;

public abstract class ReportGenerator
{
    public void GenerateReport()
    {
        Log("Начало генерации.");
        CollectData();
        GenerateHeader();
        FormatData();
        GenerateFooter();

        if (ShouldFinalize())
        {
            FinalizeAction();
        }
        
        Log("Генерация завершена.");
    }

    protected void Log(string message)
    {
        Console.WriteLine($"[LOG]: {message}");
    }

    private void CollectData() => Console.WriteLine("Сбор данных...");

    protected abstract void GenerateHeader();
    protected abstract void FormatData();
    protected abstract void GenerateFooter();
    
    protected virtual bool ShouldFinalize() => true;
    protected virtual void FinalizeAction() {}
}

public class PdfReport : ReportGenerator
{
    protected override void GenerateHeader() => Console.WriteLine("Заголовок: PDF с лого.");
    protected override void FormatData() => Console.WriteLine("Формат: PDF таблица.");
    protected override void GenerateFooter() => Console.WriteLine("Подвал: PDF с нумерацией.");
}

public class ExcelReport : ReportGenerator
{
    protected override void GenerateHeader() => Console.WriteLine("Заголовок: Excel колонки.");
    protected override void FormatData() => Console.WriteLine("Формат: Excel ячейки.");
    protected override void GenerateFooter() => Console.WriteLine("Подвал: Excel с итогами.");

    protected override bool ShouldFinalize()
    {
        while (true)
        {
            Console.Write("Сохранить отчет? (y/n): ");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "y") return true;
            if (answer == "n") return false;
            Console.WriteLine("Неверный ввод. Введите 'y' или 'n'.");
        }
    }

    protected override void FinalizeAction() => Console.WriteLine("Действие: Сохранение в .xlsx...");
}

public class HtmlReport : ReportGenerator
{
    protected override void GenerateHeader() => Console.WriteLine("Заголовок: HTML <header>.");
    protected override void FormatData() => Console.WriteLine("Формат: HTML <table>.");
    protected override void GenerateFooter() => Console.WriteLine("Подвал: HTML <footer>.");
}

public class CsvReport : ReportGenerator
{
    protected override void GenerateHeader() => Console.WriteLine("Заголовок: CSV (имена колонок).");
    protected override void FormatData() => Console.WriteLine("Формат: CSV (значения).");
    protected override void GenerateFooter() => Console.WriteLine("Подвал: нет.");
}

public class EmailableHtmlReport : HtmlReport
{
    protected override void FinalizeAction() => Console.WriteLine("Действие: Отправка по Email...");
}

public class ReportGenerationDemo
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- PDF Отчет ---");
        new PdfReport().GenerateReport();

        Console.WriteLine("\n--- Excel Отчет ---");
        new ExcelReport().GenerateReport();
        
        Console.WriteLine("\n--- HTML Отчет ---");
        new HtmlReport().GenerateReport();
        
        Console.WriteLine("\n--- CSV Отчет ---");
        new CsvReport().GenerateReport();

        Console.WriteLine("\n--- HTML Отчет с отправкой по Email ---");
        new EmailableHtmlReport().GenerateReport();
    }
}