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

    public async Task<LocalStorageResponse> CreateToLocalAsync(CreateNoteRequest request)
    {
        var filePath = await _dataAccess.SaveNoteToFileAsync(request.NamaFile, request.Isi);

        return new LocalStorageResponse
        {
            Message = "File berhasil dibuat",
            FilePath = filePath
        };
    }

    public Task<Base64Response> CreateToBase64Async(CreateNoteRequest request)
    {
        var fileName = request.NamaFile.EndsWith(".txt") ? request.NamaFile : $"{request.NamaFile}.txt";
        var bytes = System.Text.Encoding.UTF8.GetBytes(request.Isi);

        return Task.FromResult(new Base64Response
        {
            Message = "Base64 berhasil di-generate",
            FileName = fileName,
            Base64 = Convert.ToBase64String(bytes)
        });
    }
}
