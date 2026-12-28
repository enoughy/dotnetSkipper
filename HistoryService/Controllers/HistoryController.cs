namespace HistoryService.Controllers;

using HistoryService.HistoryAppService;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("history")]
public class HistoryController : ControllerBase
{
    private readonly HistoryAppService _service;

    public HistoryController(HistoryAppService service)
    {
        _service = service;
    }

    [HttpGet("/get/{day:int}/{teacherId:int}")]
    public async Task<IActionResult> GetHistory(
        int day,
        int teacherId,
        CancellationToken cancellationToken
    )
    {
        var result = await _service.GetRecordAsync(day, teacherId, cancellationToken);

        if (result == null)
        {
            return Accepted();
        }

        return Ok(result);
    }
}
