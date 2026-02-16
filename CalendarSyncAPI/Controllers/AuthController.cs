using Microsoft.AspNetCore.Mvc;

namespace CalendarSyncAPI.Controllers;

/// <summary>
/// Placeholder for JWT authentication and tenant context.
/// Phase 1: Implement JWT issuance and validation; tenant isolation middleware will use this.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    /// <summary>Placeholder login endpoint. Implement JWT issuance in Phase 1.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public IActionResult Login()
    {
        return StatusCode(501, new { message = "Authentication will be implemented in Phase 1." });
    }
}
