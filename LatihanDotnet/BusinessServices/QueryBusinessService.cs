using LatihanDotnet.DataAccess;
using LatihanDotnet.DTOs;
using OfficeOpenXml;

namespace LatihanDotnet.BusinessServices;

public class QueryBusinessService
{
    private readonly QueryDataAccess _queryDataAccess;
    private readonly string _outputPath;

    public QueryBusinessService(QueryDataAccess queryDataAccess, IWebHostEnvironment env)
    {
        _queryDataAccess = queryDataAccess;
        _outputPath = Path.Combine(env.ContentRootPath, "Output");
        Directory.CreateDirectory(_outputPath);
    }

    public async Task<ApiResponse<LocalStorageData>> QueryToLocalAsync(QueryToExcelRequest request)
    {
        List<dynamic> data;

        try
        {
            data = (await _queryDataAccess.ExecuteQueryAsync(request.Query)).ToList();
        }
        catch (Exception ex)
        {
            return ApiResponse<LocalStorageData>.InternalError($"Query error: {ex.Message}");
        }

        var fileName = request.NamaFile.EndsWith(".xlsx") ? request.NamaFile : $"{request.NamaFile}.xlsx";
        var filePath = Path.Combine(_outputPath, fileName);

        using var package = new ExcelPackage();
        var worksheet = CreateWorksheet(package, request.SheetName);
        FillWorksheet(worksheet, data);
        await package.SaveAsAsync(new FileInfo(filePath));

        var message = data.Count > 0
            ? $"Excel berhasil dibuat dengan {data.Count} baris data"
            : "File dibuat tapi tidak ada data dari query";

        return ApiResponse<LocalStorageData>.Success(
            new LocalStorageData { FilePath = filePath }, message);
    }

    public async Task<ApiResponse<Base64Data>> QueryToBase64Async(QueryToExcelRequest request)
    {
        List<dynamic> data;

        try
        {
            data = (await _queryDataAccess.ExecuteQueryAsync(request.Query)).ToList();
        }
        catch (Exception ex)
        {
            return ApiResponse<Base64Data>.InternalError($"Query error: {ex.Message}");
        }

        var fileName = request.NamaFile.EndsWith(".xlsx") ? request.NamaFile : $"{request.NamaFile}.xlsx";

        using var package = new ExcelPackage();
        var worksheet = CreateWorksheet(package, request.SheetName);
        FillWorksheet(worksheet, data);

        var message = data.Count > 0
            ? $"Base64 berhasil di-generate dengan {data.Count} baris data"
            : "Base64 di-generate tapi tidak ada data dari query";

        return ApiResponse<Base64Data>.Success(
            new Base64Data { FileName = fileName, Base64 = Convert.ToBase64String(package.GetAsByteArray()) },
            message);
    }

    private static ExcelWorksheet CreateWorksheet(ExcelPackage package, string? sheetName)
    {
        return package.Workbook.Worksheets.Add(
            string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName);
    }

    private static void FillWorksheet(ExcelWorksheet worksheet, List<dynamic> data)
    {
        if (data.Count == 0)
        {
            worksheet.Cells[1, 1].Value = "Tidak ada data";
            return;
        }

        var firstRow = (IDictionary<string, object>)data[0];
        var headers = firstRow.Keys.ToList();

        for (int i = 0; i < headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        }

        for (int row = 0; row < data.Count; row++)
        {
            var rowData = (IDictionary<string, object>)data[row];
            int col = 0;
            foreach (var value in rowData.Values)
            {
                worksheet.Cells[row + 2, col + 1].Value = value?.ToString() ?? "";
                col++;
            }
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
    }
}
