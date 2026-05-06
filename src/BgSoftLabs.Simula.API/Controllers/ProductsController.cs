using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BgSoftLabs.Simula.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IFakerService _fakerService;

    public ProductsController(IFakerService fakerService)
    {
        _fakerService = fakerService;
    }

    /// <summary>
    /// Generates fake product entities.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(GenerateResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Generate([FromBody] GenerateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _fakerService.GenerateProducts(request);
        return Ok(result);
    }
}
