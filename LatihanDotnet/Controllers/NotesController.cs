using LatihanDotnet.BusinessServices;
using LatihanDotnet.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LatihanDotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly NoteBusinessService _businessService;

    public NotesController(NoteBusinessService businessService)
    {
        _businessService = businessService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(new { error = "NamaFile harus diisi" });

        var response = await _businessService.CreateNoteAsync(request);

        return Ok(response);
    }
}
