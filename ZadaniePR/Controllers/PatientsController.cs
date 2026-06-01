using Microsoft.AspNetCore.Mvc;
using ZadaniePR.DTOs;
using ZadaniePR.Exceptions;
using ZadaniePR.Services;

namespace ZadaniePR.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PatientsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var wyniki = await _dbService.GetPatientsAsync(search);
        return Ok(wyniki);
    }

    [HttpPost("{id}/bedassignments")]
    public async Task<IActionResult> AssignBed(string id, [FromBody] AddBedAssignmentRequestDTO request)
    {
        try
        {
            await _dbService.AssignBedAsync(id, request);
            return Ok("Udało się pomyślnie przypisać łóżko dla pacjenta.");
        }
        catch (BrakZasobuException ex)
        {
            return NotFound(ex.Message);
        }
    }
}