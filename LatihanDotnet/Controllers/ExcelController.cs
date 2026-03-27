using LatihanDotnet.BusinessServices;
using LatihanDotnet.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LatihanDotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExcelController : ControllerBase
{
    private readonly ExcelBusinessService _businessService;

    public ExcelController(ExcelBusinessService businessService)
    {
        _businessService = businessService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateExcel([FromBody] CreateExcelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(new { error = "NamaFile harus diisi" });

        if (request.Headers.Count == 0)
            return BadRequest(new { error = "Headers harus diisi minimal 1" });

        var response = await _businessService.CreateExcelAsync(request);

        return Ok(response);
    }
}
