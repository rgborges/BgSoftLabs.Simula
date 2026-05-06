using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BgSoftLabs.Simula.API.Controllers;

[ApiController]
[Route("[controller]")]
public class BooksController : ControllerBase
{
    private readonly IFakerService _fakerService;

    public BooksController(IFakerService fakerService)
    {
        _fakerService = fakerService;
    }

    /// <summary>
    /// Generates fake book entities.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(GenerateResponse<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Generate([FromBody] GenerateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _fakerService.GenerateBooks(request);
        return Ok(result);
    }
}
