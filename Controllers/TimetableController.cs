using Microsoft.AspNetCore.Mvc;
using SmartTimetableApi.Services;

namespace SmartTimetableApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimetableController : ControllerBase
{
    private readonly ITimetableService _timetableService;

    public TimetableController(ITimetableService timetableService)
    {
        _timetableService = timetableService;
    }

    [HttpGet("generate")]
    public IActionResult Generate()
    {
        var result = _timetableService.GenerateTimetable();
        return Ok(result);
    }
}