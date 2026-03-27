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

    public async Task<CreateNoteResponse> CreateNoteAsync(CreateNoteRequest request)
    {
        var filePath = await _dataAccess.SaveNoteToFileAsync(request.NamaFile, request.Isi);

        return new CreateNoteResponse
        {
            Message = "File berhasil dibuat",
            FilePath = filePath
        };
    }
}
