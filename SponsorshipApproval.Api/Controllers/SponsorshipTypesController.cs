using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SponsorshipApproval.Api.Contracts.SponsorshipTypes;
using SponsorshipApproval.Api.Data;
using SponsorshipApproval.Api.Domain.Entities;
using SponsorshipApproval.Api.Domain.Enums;
using SponsorshipApproval.Api.Infrastructure.CurrentUser;

namespace SponsorshipApproval.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SponsorshipTypesController(ApplicationDbContext dbContext, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SponsorshipTypeDto>>> GetAll([FromQuery] bool includeInactive = false)
    {
        var query = dbContext.SponsorshipTypes.AsNoTracking();

        if (currentUser.Role != AppRole.SystemAdmin || !includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new SponsorshipTypeDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    [Authorize(Policy = "SystemAdminOnly")]
    public async Task<ActionResult<SponsorshipTypeDto>> Create(UpsertSponsorshipTypeDto request)
    {
        var entity = new SponsorshipType
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsActive = request.IsActive
        };

        dbContext.SponsorshipTypes.Add(entity);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, new SponsorshipTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsActive = entity.IsActive
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "SystemAdminOnly")]
    public async Task<ActionResult<SponsorshipTypeDto>> Update(int id, UpsertSponsorshipTypeDto request)
    {
        var entity = await dbContext.SponsorshipTypes.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Name = request.Name.Trim();
        entity.Description = request.Description?.Trim();
        entity.IsActive = request.IsActive;

        await dbContext.SaveChangesAsync();

        return Ok(new SponsorshipTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsActive = entity.IsActive
        });
    }
}
