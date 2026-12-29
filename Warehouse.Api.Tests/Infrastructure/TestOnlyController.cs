using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Api.Common;

namespace Warehouse.Api.Tests.Infrastructure;

[ApiController]
[Route("test-only")]
public class TestOnlyController : ControllerBase
{
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("admin")]
    public IActionResult AdminOnly() => Ok();

    [Authorize]
    [HttpGet("signed-in")]
    public IActionResult SignedIn() => Ok();
}
