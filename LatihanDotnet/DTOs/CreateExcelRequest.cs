namespace LatihanDotnet.DTOs;

public class CreateExcelRequest
{
    public string NamaFile { get; set; } = string.Empty;
    public string SheetName { get; set; } = "Sheet1";
    public List<string> Headers { get; set; } = [];
    public List<List<string>> Rows { get; set; } = [];
}
