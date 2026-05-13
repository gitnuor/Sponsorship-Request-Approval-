using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SponsorshipApproval.Api.Contracts.Requests;
using SponsorshipApproval.Api.Data;
using SponsorshipApproval.Api.Domain.Entities;
using SponsorshipApproval.Api.Domain.Enums;
using SponsorshipApproval.Api.Infrastructure.CurrentUser;

namespace SponsorshipApproval.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController(ApplicationDbContext dbContext, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var query = ApplyRoleVisibility(dbContext.SponsorshipRequests.AsNoTracking());
        var requests = await query.ToListAsync();

        return Ok(new DashboardSummaryDto
        {
            DraftCount = requests.Count(x => x.Status == RequestStatus.Draft),
            PendingManagerApprovalCount = requests.Count(x => x.Status == RequestStatus.PendingManagerApproval),
            PendingFinanceReviewCount = requests.Count(x => x.Status == RequestStatus.PendingFinanceReview),
            ApprovedCount = requests.Count(x => x.Status == RequestStatus.Approved),
            RejectedCount = requests.Count(x => x.Status == RequestStatus.Rejected),
            CancelledCount = requests.Count(x => x.Status == RequestStatus.Cancelled)
        });
    }

    private IQueryable<SponsorshipRequest> ApplyRoleVisibility(IQueryable<SponsorshipRequest> query)
    {
        return currentUser.Role switch
        {
            AppRole.Requestor => query.Where(x => x.RequestorId == currentUser.UserId),
            AppRole.Manager => query.Where(x => x.ManagerId == currentUser.UserId),
            AppRole.FinanceAdmin => query.Where(x => x.Status != RequestStatus.Draft),
            AppRole.SystemAdmin => query,
            _ => query.Where(_ => false)
        };
    }
}
