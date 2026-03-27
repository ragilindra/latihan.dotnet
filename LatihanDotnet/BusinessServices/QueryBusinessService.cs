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

    public async Task<CreateExcelResponse> QueryToExcelAsync(QueryToExcelRequest request)
    {
        List<dynamic> data;

        try
        {
            data = (await _queryDataAccess.ExecuteQueryAsync(request.Query)).ToList();
        }
        catch (Exception ex)
        {
            return new CreateExcelResponse { Message = $"Query error: {ex.Message}", FilePath = "" };
        }

        var fileName = request.NamaFile.EndsWith(".xlsx") ? request.NamaFile : $"{request.NamaFile}.xlsx";
        var filePath = Path.Combine(_outputPath, fileName);

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add(
            string.IsNullOrWhiteSpace(request.SheetName) ? "Sheet1" : request.SheetName);

        if (data.Count == 0)
        {
            worksheet.Cells[1, 1].Value = "Tidak ada data";
            await package.SaveAsAsync(new FileInfo(filePath));

            return new CreateExcelResponse
            {
                Message = "File dibuat tapi tidak ada data dari query",
                FilePath = filePath
            };
        }

        // Get headers from first row
        var firstRow = (IDictionary<string, object>)data[0];
        var headers = firstRow.Keys.ToList();

        for (int i = 0; i < headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        }

        // Fill rows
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
        await package.SaveAsAsync(new FileInfo(filePath));

        return new CreateExcelResponse
        {
            Message = $"Excel berhasil dibuat dengan {data.Count} baris data",
            FilePath = filePath
        };
    }

}
