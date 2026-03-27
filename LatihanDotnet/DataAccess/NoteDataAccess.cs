namespace LatihanDotnet.DataAccess;

public class NoteDataAccess
{
    private readonly string _outputPath;

    public NoteDataAccess(IWebHostEnvironment env)
    {
        _outputPath = Path.Combine(env.ContentRootPath, "Output");
        Directory.CreateDirectory(_outputPath);
    }

    public async Task<string> SaveNoteToFileAsync(string namaFile, string isi)
    {
        var fileName = namaFile.EndsWith(".txt") ? namaFile : $"{namaFile}.txt";
        var filePath = Path.Combine(_outputPath, fileName);

        await File.WriteAllTextAsync(filePath, isi);

        return filePath;
    }
}
