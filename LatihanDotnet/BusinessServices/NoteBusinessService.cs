using LatihanDotnet.DataAccess;
using LatihanDotnet.DTOs;

namespace LatihanDotnet.BusinessServices;

public class NoteBusinessService
{
    private readonly NoteDataAccess _dataAccess;

    public NoteBusinessService(NoteDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public async Task<ApiResponse<LocalStorageData>> CreateToLocalAsync(CreateNoteRequest request)
    {
        var filePath = await _dataAccess.SaveNoteToFileAsync(request.NamaFile, request.Isi);

        return ApiResponse<LocalStorageData>.Success(
            new LocalStorageData { FilePath = filePath },
            "File berhasil dibuat");
    }

    public Task<ApiResponse<Base64Data>> CreateToBase64Async(CreateNoteRequest request)
    {
        var fileName = request.NamaFile.EndsWith(".txt") ? request.NamaFile : $"{request.NamaFile}.txt";
        var bytes = System.Text.Encoding.UTF8.GetBytes(request.Isi);

        return Task.FromResult(ApiResponse<Base64Data>.Success(
            new Base64Data { FileName = fileName, Base64 = Convert.ToBase64String(bytes) },
            "Base64 berhasil di-generate"));
    }
}
