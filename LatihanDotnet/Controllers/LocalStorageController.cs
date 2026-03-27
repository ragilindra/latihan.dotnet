using LatihanDotnet.BusinessServices;
using LatihanDotnet.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LatihanDotnet.Controllers;

[ApiController]
[Route("api/local-storage")]
public class LocalStorageController : ControllerBase
{
    private readonly NoteBusinessService _noteService;
    private readonly ExcelBusinessService _excelService;
    private readonly QueryBusinessService _queryService;

    public LocalStorageController(
        NoteBusinessService noteService,
        ExcelBusinessService excelService,
        QueryBusinessService queryService)
    {
        _noteService = noteService;
        _excelService = excelService;
        _queryService = queryService;
    }

    [HttpPost("note")]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(ApiResponse.BadRequest("NamaFile harus diisi"));

        return Ok(await _noteService.CreateToLocalAsync(request));
    }

    [HttpPost("excel")]
    public async Task<IActionResult> CreateExcel([FromBody] CreateExcelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(ApiResponse.BadRequest("NamaFile harus diisi"));

        if (request.Headers.Count == 0)
            return BadRequest(ApiResponse.BadRequest("Headers harus diisi minimal 1"));

        return Ok(await _excelService.CreateToLocalAsync(request));
    }

    [HttpPost("query-to-excel")]
    public async Task<IActionResult> QueryToExcel([FromBody] QueryToExcelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(ApiResponse.BadRequest("NamaFile harus diisi"));

        if (string.IsNullOrWhiteSpace(request.Query))
            return BadRequest(ApiResponse.BadRequest("Query harus diisi"));

        var response = await _queryService.QueryToLocalAsync(request);
        return StatusCode(response.StatusCode, response);
    }
}
