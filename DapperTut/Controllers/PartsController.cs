using DapperTut.Dtos;
using DapperTut.Services;
using Microsoft.AspNetCore.Mvc;

namespace DapperTut.Controllers;

[ApiController]
[Route("api/parts")]
public class PartsController : ControllerBase
{
    private readonly IPartsService _partsService;

    public PartsController(IPartsService partsService)
    {
        _partsService = partsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllParts(CancellationToken cancellationToken)
    {
        var allParts = await _partsService.GetAllParts(cancellationToken);
        return Ok(allParts);
    }

    [HttpGet("{idPart:guid}")]
    public async Task<IActionResult> GetSpecifiedPart(Guid idPart, CancellationToken cancellationToken)
    {
        var part = await _partsService.GetSpecifiedPart(idPart, cancellationToken);
        return Ok(part);
    }

    [HttpGet("with-warehouses")]
    public async Task<IActionResult> GetPartsWithWarehouses(CancellationToken cancellationToken)
    {
        var allParts = await _partsService.GetPartsWithWarehouses(cancellationToken);
        return Ok(allParts);
    }

    [HttpPost]
    public async Task<IActionResult> AddPart([FromBody] AddPartDto addPartDto, CancellationToken cancellationToken)
    {
        var guid = await _partsService.AddPart(addPartDto, cancellationToken);
        return Ok(guid);
    }

    [HttpGet("{n:int}")]
    public async Task<IActionResult> GetNParts(int n, CancellationToken cancellationToken)
    {
        var nParts = await _partsService.GetNParts(n, new CancellationTokenSource(5000).Token);
        return Ok(nParts);
    }
    
}