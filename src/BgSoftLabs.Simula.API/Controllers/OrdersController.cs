using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BgSoftLabs.Simula.API.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IFakerService _fakerService;

    public OrdersController(IFakerService fakerService)
    {
        _fakerService = fakerService;
    }

    /// <summary>
    /// Generates fake order entities.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(GenerateResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Generate([FromBody] GenerateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _fakerService.GenerateOrders(request);
        return Ok(result);
    }
}
