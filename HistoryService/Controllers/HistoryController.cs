namespace HistoryService.Controllers;

using Microsoft.AspNetCore.Mvc;
using HistoryService.Dto;
using HistoryService.HistoryAppService;

[ApiController]
[Route("history")]
public class HistoryController : ControllerBase
{
    private HistoryAppService _service;

    public HistoryController(HistoryAppService service)
    {
        _service = service;
    }

    [HttpGet("/get/{day:int}/{teacherId:int}")]
    public HistoryDTO getHistory(int day, int teacherId)
    {
        return _service.getRecord(day, teacherId);
    }

    [HttpPost("/post")]
    public void addRecord([FromBody] HistoryDTO request)
    {
        _service.SaveRecord(request);
    }

}
