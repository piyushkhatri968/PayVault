using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayVault.Application.Dtos.Accounts;
using PayVault.Application.Interfaces;

namespace PayVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateAccountRequestDto request)
    {
        var userId = GetUserId();
        var result = await _accountService.CreateAsync(userId, request);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAccounts()
    {
        var userId = GetUserId();
        var result = await _accountService.GetMyAccounts(userId);
        return Ok(result);
    }
    
    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }

}