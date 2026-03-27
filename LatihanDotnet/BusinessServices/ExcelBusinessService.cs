using LatihanDotnet.DataAccess;
using LatihanDotnet.DTOs;

namespace LatihanDotnet.BusinessServices;

public class ExcelBusinessService
{
    private readonly ExcelDataAccess _dataAccess;

    public ExcelBusinessService(ExcelDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public async Task<CreateExcelResponse> CreateExcelAsync(CreateExcelRequest request)
    {
        var filePath = await _dataAccess.SaveExcelAsync(
            request.NamaFile, request.SheetName, request.Headers, request.Rows);

        return new CreateExcelResponse
        {
            Message = "Excel berhasil dibuat",
            FilePath = filePath
        };
    }
}
