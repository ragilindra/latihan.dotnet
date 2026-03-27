namespace LatihanDotnet.DTOs;

public class QueryToExcelRequest
{
    public string NamaFile { get; set; } = string.Empty;
    public string? SheetName { get; set; }
    public string Query { get; set; } = string.Empty;
}
