using Microsoft.AspNetCore.Mvc;
using CalendarSyncAPI.Models.DTOs;
using CalendarSyncAPI.Services;

namespace CalendarSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _organizationService;
    private readonly ILogger<OrganizationsController> _logger;

    public OrganizationsController(IOrganizationService organizationService, ILogger<OrganizationsController> logger)
    {
        _organizationService = organizationService;
        _logger = logger;
    }

    /// <summary>Get all organizations.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrganizationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var list = await _organizationService.GetAllAsync(cancellationToken);
        return Ok(list);
    }

    /// <summary>Get organization by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var org = await _organizationService.GetByIdAsync(id, cancellationToken);
        if (org == null)
            return NotFound();
        return Ok(org);
    }

    /// <summary>Create a new organization.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrganizationDto>> Create([FromBody] CreateOrganizationRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request?.Name))
            return BadRequest(new { message = "Organization name is required." });

        var created = await _organizationService.CreateAsync(request, cancellationToken);
        _logger.LogInformation("Organization created: {Id} - {Name}", created.Id, created.Name);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update an organization.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrganizationDto>> Update(Guid id, [FromBody] UpdateOrganizationRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest();

        var updated = await _organizationService.UpdateAsync(id, request, cancellationToken);
        if (updated == null)
            return NotFound();
        _logger.LogInformation("Organization updated: {Id}", id);
        return Ok(updated);
    }

    /// <summary>Delete an organization.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _organizationService.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();
        _logger.LogInformation("Organization deleted: {Id}", id);
        return NoContent();
    }
}
