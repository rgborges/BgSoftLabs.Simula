using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BgSoftLabs.Simula.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IFakerService _fakerService;

    public UsersController(IFakerService fakerService)
    {
        _fakerService = fakerService;
    }

    /// <summary>
    /// Generates fake user entities.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(GenerateResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Generate([FromBody] GenerateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _fakerService.GenerateUsers(request);
        return Ok(result);
    }
}
