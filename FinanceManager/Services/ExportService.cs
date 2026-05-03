using System.Globalization;
using ClosedXML.Excel;
using CsvHelper;
using FinanceManager.Models;

namespace FinanceManager.Services;

public class ExportService
{
    public byte[] ToCsv(IEnumerable<FinancialTransaction> transactions)
    {
        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream, leaveOpen: true);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.WriteField("Дата");
        csv.WriteField("Тип");
        csv.WriteField("Сумма");
        csv.WriteField("Счёт");
        csv.WriteField("Категория");
        csv.WriteField("Описание");
        csv.NextRecord();

        foreach (var transaction in transactions)
        {
            csv.WriteField(transaction.Date.ToString("yyyy-MM-dd"));
            csv.WriteField(transaction.Type == TransactionType.Income ? "Доход" : "Расход");
            csv.WriteField(transaction.Amount);
            csv.WriteField(transaction.Account?.Name ?? string.Empty);
            csv.WriteField(transaction.Category?.Name ?? string.Empty);
            csv.WriteField(transaction.Description ?? string.Empty);
            csv.NextRecord();
        }

        writer.Flush();
        return memoryStream.ToArray();
    }

    public byte[] ToExcel(IEnumerable<FinancialTransaction> transactions)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Операции");

        var headers = new[] { "Дата", "Тип", "Сумма", "Счёт", "Категория", "Описание" };
        for (var index = 0; index < headers.Length; index++)
        {
            worksheet.Cell(1, index + 1).Value = headers[index];
            worksheet.Cell(1, index + 1).Style.Font.Bold = true;
        }

        var row = 2;
        foreach (var transaction in transactions)
        {
            worksheet.Cell(row, 1).Value = transaction.Date.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 2).Value = transaction.Type == TransactionType.Income ? "Доход" : "Расход";
            worksheet.Cell(row, 3).Value = transaction.Amount;
            worksheet.Cell(row, 4).Value = transaction.Account?.Name ?? string.Empty;
            worksheet.Cell(row, 5).Value = transaction.Category?.Name ?? string.Empty;
            worksheet.Cell(row, 6).Value = transaction.Description ?? string.Empty;
            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var memoryStream = new MemoryStream();
        workbook.SaveAs(memoryStream);
        return memoryStream.ToArray();
    }
}
