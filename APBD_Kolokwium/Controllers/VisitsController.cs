using APBD_Kolokwium.Exceptions;
using APBD_Kolokwium.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Kolokwium.Controllers;

[ApiController]
[Route("api/visits")]
public class VisitsController : ControllerBase
{
    private readonly IDbService _dbService;

    public VisitsController(IDbService dbService)
    {
        _dbService = dbService;
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetVisit([FromRoute] int id)
    {
        try
        {
            var visit = await _dbService.GetById(id);
            return Ok(visit);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}