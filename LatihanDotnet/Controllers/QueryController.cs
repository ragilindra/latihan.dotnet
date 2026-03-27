using LatihanDotnet.BusinessServices;
using LatihanDotnet.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LatihanDotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueryController : ControllerBase
{
    private readonly QueryBusinessService _businessService;

    public QueryController(QueryBusinessService businessService)
    {
        _businessService = businessService;
    }

    [HttpPost("to-excel")]
    public async Task<IActionResult> QueryToExcel([FromBody] QueryToExcelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NamaFile))
            return BadRequest(new { error = "NamaFile harus diisi" });

        if (string.IsNullOrWhiteSpace(request.Query))
            return BadRequest(new { error = "Query harus diisi" });

        var response = await _businessService.QueryToExcelAsync(request);

        return Ok(response);
    }
}
