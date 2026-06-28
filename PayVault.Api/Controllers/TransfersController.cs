using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayVault.Application.Dtos.Transfers;
using PayVault.Application.Interfaces;

namespace PayVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class TransfersController : ControllerBase
{
    private readonly ITransferService _transferService;
    public TransfersController(ITransferService transferService)
    {
        _transferService = transferService;
    }

    [HttpPost]
    public async Task<IActionResult> TransferAsync(TransferRequestDto request)
    {
        var userId = GetUserId();
        var result = await _transferService.TransferAsync(userId, request);
        return Ok(result);
    }

    [HttpGet("{options}")]
    public async Task<IActionResult> GetOptions()
    {
        var userId = GetUserId();
        var result = await _transferService.TransferOptions(userId);
        return Ok(result);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }
}