using LatihanDotnet.DataAccess;
using LatihanDotnet.DTOs;
using OfficeOpenXml;

namespace LatihanDotnet.BusinessServices;

public class ExcelBusinessService
{
    private readonly ExcelDataAccess _dataAccess;

    public ExcelBusinessService(ExcelDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public async Task<LocalStorageResponse> CreateToLocalAsync(CreateExcelRequest request)
    {
        var filePath = await _dataAccess.SaveExcelAsync(
            request.NamaFile, request.SheetName, request.Headers, request.Rows);

        return new LocalStorageResponse
        {
            Message = "Excel berhasil dibuat",
            FilePath = filePath
        };
    }

    public Task<Base64Response> CreateToBase64Async(CreateExcelRequest request)
    {
        var fileName = request.NamaFile.EndsWith(".xlsx") ? request.NamaFile : $"{request.NamaFile}.xlsx";
        var sheetName = string.IsNullOrWhiteSpace(request.SheetName) ? "Sheet1" : request.SheetName;

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add(sheetName);

        for (int i = 0; i < request.Headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = request.Headers[i];
            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        }

        for (int row = 0; row < request.Rows.Count; row++)
        {
            for (int col = 0; col < request.Rows[row].Count; col++)
            {
                worksheet.Cells[row + 2, col + 1].Value = request.Rows[row][col];
            }
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        return Task.FromResult(new Base64Response
        {
            Message = "Base64 berhasil di-generate",
            FileName = fileName,
            Base64 = Convert.ToBase64String(package.GetAsByteArray())
        });
    }
}
