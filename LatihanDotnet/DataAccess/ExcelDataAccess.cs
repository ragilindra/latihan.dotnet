using OfficeOpenXml;

namespace LatihanDotnet.DataAccess;

public class ExcelDataAccess
{
    private readonly string _outputPath;

    public ExcelDataAccess(IWebHostEnvironment env)
    {
        _outputPath = Path.Combine(env.ContentRootPath, "Output");
        Directory.CreateDirectory(_outputPath);
    }

    public async Task<string> SaveExcelAsync(string namaFile, string sheetName, List<string> headers, List<List<string>> rows)
    {
        var fileName = namaFile.EndsWith(".xlsx") ? namaFile : $"{namaFile}.xlsx";
        var filePath = Path.Combine(_outputPath, fileName);

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add(sheetName);

        for (int i = 0; i < headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        }

        for (int row = 0; row < rows.Count; row++)
        {
            for (int col = 0; col < rows[row].Count; col++)
            {
                worksheet.Cells[row + 2, col + 1].Value = rows[row][col];
            }
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        await package.SaveAsAsync(new FileInfo(filePath));

        return filePath;
    }
}
