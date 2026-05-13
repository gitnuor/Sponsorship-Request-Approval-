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
public class SponsorshipRequestsController(ApplicationDbContext dbContext, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RequestSummaryDto>>> GetRequests([FromQuery] string scope = "mine")
    {
        var query = dbContext.SponsorshipRequests
            .AsNoTracking()
            .Include(x => x.SponsorshipType)
            .Include(x => x.Requestor)
            .Include(x => x.Manager)
            .OrderByDescending(x => x.UpdatedAtUtc)
            .AsQueryable();

        query = ApplyScope(query, scope);

        var items = await query.ToListAsync();
        return Ok(items.Select(MapSummary));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> GetById(Guid id)
    {
        var request = await LoadRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        if (!CanAccess(request))
        {
            return Forbid();
        }

        return Ok(MapResponse(request));
    }

    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<IEnumerable<WorkflowHistoryDto>>> GetHistory(Guid id)
    {
        var request = await LoadRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        if (!CanAccess(request))
        {
            return Forbid();
        }

        return Ok(MapHistory(request));
    }

    [HttpPost]
    [Authorize(Policy = "RequestorOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> Create(UpsertSponsorshipRequestDto request)
    {
        var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == currentUser.UserId);
        if (user is null || user.ManagerId is null)
        {
            return BadRequest(new { message = "Requestor profile does not have a manager assigned." });
        }

        var sponsorshipType = await dbContext.SponsorshipTypes.FirstOrDefaultAsync(x => x.Id == request.SponsorshipTypeId && x.IsActive);
        if (sponsorshipType is null)
        {
            return BadRequest(new { message = "Selected sponsorship type is not available." });
        }

        var entity = new SponsorshipRequest
        {
            Id = Guid.NewGuid(),
            RequestTitle = request.RequestTitle.Trim(),
            RequestorName = request.RequestorName.Trim(),
            Department = request.Department.Trim(),
            SponsorshipTypeId = request.SponsorshipTypeId,
            EventOrOrganisationName = request.EventOrOrganisationName.Trim(),
            EventDate = request.EventDate.Date,
            RequestedAmount = request.RequestedAmount,
            PurposeJustification = request.PurposeJustification.Trim(),
            SupportingDocumentName = request.SupportingDocumentName,
            SupportingDocumentPath = request.SupportingDocumentPath,
            ExpectedBusinessBenefit = request.ExpectedBusinessBenefit?.Trim(),
            RequestorRemarks = request.RequestorRemarks?.Trim(),
            RequestorId = user.Id,
            ManagerId = user.ManagerId.Value
        };

        dbContext.SponsorshipRequests.Add(entity);
        dbContext.WorkflowHistories.Add(CreateHistory(entity, WorkflowActionType.Created, RequestStatus.Draft, RequestStatus.Draft, currentUser.UserId, "Draft created."));
        await dbContext.SaveChangesAsync();

        var created = await LoadRequest(entity.Id);
        return CreatedAtAction(nameof(GetById), new { id = entity!.Id }, MapResponse(created!));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequestorOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> Update(Guid id, UpsertSponsorshipRequestDto request)
    {
        var entity = await dbContext.SponsorshipRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (entity.RequestorId != currentUser.UserId)
        {
            return Forbid();
        }

        if (entity.Status != RequestStatus.Draft)
        {
            return BadRequest(new { message = "Only draft requests can be edited." });
        }

        var sponsorshipType = await dbContext.SponsorshipTypes.FirstOrDefaultAsync(x => x.Id == request.SponsorshipTypeId && x.IsActive);
        if (sponsorshipType is null)
        {
            return BadRequest(new { message = "Selected sponsorship type is not available." });
        }

        entity.RequestTitle = request.RequestTitle.Trim();
        entity.RequestorName = request.RequestorName.Trim();
        entity.Department = request.Department.Trim();
        entity.SponsorshipTypeId = request.SponsorshipTypeId;
        entity.EventOrOrganisationName = request.EventOrOrganisationName.Trim();
        entity.EventDate = request.EventDate.Date;
        entity.RequestedAmount = request.RequestedAmount;
        entity.PurposeJustification = request.PurposeJustification.Trim();
        entity.SupportingDocumentName = request.SupportingDocumentName;
        entity.SupportingDocumentPath = request.SupportingDocumentPath;
        entity.ExpectedBusinessBenefit = request.ExpectedBusinessBenefit?.Trim();
        entity.RequestorRemarks = request.RequestorRemarks?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        dbContext.WorkflowHistories.Add(CreateHistory(entity, WorkflowActionType.Updated, RequestStatus.Draft, RequestStatus.Draft, currentUser.UserId, "Draft updated."));
        await dbContext.SaveChangesAsync();

        var updated = await LoadRequest(id);
        return Ok(MapResponse(updated!));
    }

    [HttpPost("{id:guid}/submit")]
    [Authorize(Policy = "RequestorOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> Submit(Guid id, RequestCommandDto request)
    {
        var entity = await dbContext.SponsorshipRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (entity.RequestorId != currentUser.UserId)
        {
            return Forbid();
        }

        if (entity.Status != RequestStatus.Draft)
        {
            return BadRequest(new { message = "Only draft requests can be submitted." });
        }

        entity.Status = RequestStatus.PendingManagerApproval;
        entity.SubmittedAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Remarks))
        {
            entity.RequestorRemarks = request.Remarks.Trim();
        }

        dbContext.WorkflowHistories.Add(CreateHistory(
            entity,
            WorkflowActionType.Submitted,
            RequestStatus.Draft,
            RequestStatus.PendingManagerApproval,
            currentUser.UserId,
            request.Remarks ?? "Submitted for manager approval."));

        await dbContext.SaveChangesAsync();

        var submitted = await LoadRequest(id);
        return Ok(MapResponse(submitted!));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = "RequestorOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> Cancel(Guid id, RequestCommandDto request)
    {
        var entity = await dbContext.SponsorshipRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (entity.RequestorId != currentUser.UserId)
        {
            return Forbid();
        }

        if (entity.Status is not (RequestStatus.Draft or RequestStatus.PendingManagerApproval))
        {
            return BadRequest(new { message = "Only draft or manager-pending requests can be cancelled." });
        }

        var previousStatus = entity.Status;
        entity.Status = RequestStatus.Cancelled;
        entity.CancelledAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Remarks))
        {
            entity.RequestorRemarks = request.Remarks.Trim();
        }

        dbContext.WorkflowHistories.Add(CreateHistory(
            entity,
            WorkflowActionType.Cancelled,
            previousStatus,
            RequestStatus.Cancelled,
            currentUser.UserId,
            request.Remarks ?? "Cancelled by requestor."));

        await dbContext.SaveChangesAsync();

        var cancelled = await LoadRequest(id);
        return Ok(MapResponse(cancelled!));
    }

    [HttpPost("{id:guid}/manager-review")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> ManagerReview(Guid id, WorkflowDecisionDto request)
    {
        var entity = await dbContext.SponsorshipRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (entity.ManagerId != currentUser.UserId)
        {
            return Forbid();
        }

        if (entity.Status != RequestStatus.PendingManagerApproval)
        {
            return BadRequest(new { message = "This request is not pending manager approval." });
        }

        entity.ManagerRemarks = request.Remarks?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        if (request.Approved)
        {
            entity.Status = RequestStatus.PendingFinanceReview;
            dbContext.WorkflowHistories.Add(CreateHistory(
                entity,
                WorkflowActionType.ManagerApproved,
                RequestStatus.PendingManagerApproval,
                RequestStatus.PendingFinanceReview,
                currentUser.UserId,
                request.Remarks ?? "Approved by manager."));
        }
        else
        {
            entity.Status = RequestStatus.Rejected;
            dbContext.WorkflowHistories.Add(CreateHistory(
                entity,
                WorkflowActionType.ManagerRejected,
                RequestStatus.PendingManagerApproval,
                RequestStatus.Rejected,
                currentUser.UserId,
                request.Remarks ?? "Rejected by manager."));
        }

        await dbContext.SaveChangesAsync();

        var reviewed = await LoadRequest(id);
        return Ok(MapResponse(reviewed!));
    }

    [HttpPost("{id:guid}/finance-review")]
    [Authorize(Policy = "FinanceAdminOnly")]
    public async Task<ActionResult<SponsorshipRequestResponseDto>> FinanceReview(Guid id, WorkflowDecisionDto request)
    {
        var entity = await dbContext.SponsorshipRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (entity.Status != RequestStatus.PendingFinanceReview)
        {
            return BadRequest(new { message = "This request is not pending finance review." });
        }

        entity.ReviewedByFinanceAdminId = currentUser.UserId;
        entity.FinanceRemarks = request.Remarks?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        if (request.Approved)
        {
            entity.Status = RequestStatus.Approved;
            entity.ApprovedAtUtc = DateTime.UtcNow;
            dbContext.WorkflowHistories.Add(CreateHistory(
                entity,
                WorkflowActionType.FinanceApproved,
                RequestStatus.PendingFinanceReview,
                RequestStatus.Approved,
                currentUser.UserId,
                request.Remarks ?? "Approved by finance admin."));
        }
        else
        {
            entity.Status = RequestStatus.Rejected;
            dbContext.WorkflowHistories.Add(CreateHistory(
                entity,
                WorkflowActionType.FinanceRejected,
                RequestStatus.PendingFinanceReview,
                RequestStatus.Rejected,
                currentUser.UserId,
                request.Remarks ?? "Rejected by finance admin."));
        }

        await dbContext.SaveChangesAsync();

        var reviewed = await LoadRequest(id);
        return Ok(MapResponse(reviewed!));
    }

    private IQueryable<SponsorshipRequest> ApplyScope(IQueryable<SponsorshipRequest> query, string scope)
    {
        return scope.ToLowerInvariant() switch
        {
            "mine" when currentUser.Role == AppRole.Requestor =>
                query.Where(x => x.RequestorId == currentUser.UserId),
            "pending-manager" when currentUser.Role == AppRole.Manager =>
                query.Where(x => x.ManagerId == currentUser.UserId && x.Status == RequestStatus.PendingManagerApproval),
            "pending-finance" when currentUser.Role == AppRole.FinanceAdmin =>
                query.Where(x => x.Status == RequestStatus.PendingFinanceReview),
            "all" when currentUser.Role == AppRole.SystemAdmin =>
                query,
            "all" when currentUser.Role == AppRole.Manager =>
                query.Where(x => x.ManagerId == currentUser.UserId),
            "all" when currentUser.Role == AppRole.FinanceAdmin =>
                query.Where(x => x.Status != RequestStatus.Draft),
            _ when currentUser.Role == AppRole.Requestor =>
                query.Where(x => x.RequestorId == currentUser.UserId),
            _ when currentUser.Role == AppRole.Manager =>
                query.Where(x => x.ManagerId == currentUser.UserId),
            _ when currentUser.Role == AppRole.FinanceAdmin =>
                query.Where(x => x.Status != RequestStatus.Draft),
            _ when currentUser.Role == AppRole.SystemAdmin =>
                query,
            _ => query.Where(_ => false)
        };
    }

    private bool CanAccess(SponsorshipRequest request)
    {
        return currentUser.Role switch
        {
            AppRole.Requestor => request.RequestorId == currentUser.UserId,
            AppRole.Manager => request.ManagerId == currentUser.UserId,
            AppRole.FinanceAdmin => request.Status != RequestStatus.Draft,
            AppRole.SystemAdmin => true,
            _ => false
        };
    }

    private async Task<SponsorshipRequest?> LoadRequest(Guid id)
    {
        return await dbContext.SponsorshipRequests
            .AsNoTracking()
            .Include(x => x.SponsorshipType)
            .Include(x => x.Requestor)
            .Include(x => x.Manager)
            .Include(x => x.ReviewedByFinanceAdmin)
            .Include(x => x.WorkflowHistory.OrderByDescending(h => h.OccurredAtUtc))
                .ThenInclude(x => x.Actor)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    private SponsorshipRequestResponseDto MapResponse(SponsorshipRequest request)
    {
        return new SponsorshipRequestResponseDto
        {
            Id = request.Id,
            RequestTitle = request.RequestTitle,
            RequestorName = request.RequestorName,
            RequestorEmail = request.Requestor?.Email ?? string.Empty,
            Department = request.Department,
            SponsorshipTypeId = request.SponsorshipTypeId,
            SponsorshipTypeName = request.SponsorshipType?.Name ?? string.Empty,
            EventOrOrganisationName = request.EventOrOrganisationName,
            EventDate = request.EventDate,
            RequestedAmount = request.RequestedAmount,
            PurposeJustification = request.PurposeJustification,
            SupportingDocumentName = request.SupportingDocumentName,
            SupportingDocumentPath = request.SupportingDocumentPath,
            ExpectedBusinessBenefit = request.ExpectedBusinessBenefit,
            RequestorRemarks = request.RequestorRemarks,
            ManagerRemarks = request.ManagerRemarks,
            FinanceRemarks = request.FinanceRemarks,
            Status = request.Status,
            ManagerName = request.Manager?.FullName ?? string.Empty,
            FinanceReviewerName = request.ReviewedByFinanceAdmin?.FullName,
            CreatedAtUtc = request.CreatedAtUtc,
            UpdatedAtUtc = request.UpdatedAtUtc,
            SubmittedAtUtc = request.SubmittedAtUtc,
            ApprovedAtUtc = request.ApprovedAtUtc,
            CancelledAtUtc = request.CancelledAtUtc,
            AvailableActions = GetAvailableActions(request),
            History = MapHistory(request)
        };
    }

    private RequestSummaryDto MapSummary(SponsorshipRequest request)
    {
        return new RequestSummaryDto
        {
            Id = request.Id,
            RequestTitle = request.RequestTitle,
            RequestorName = request.RequestorName,
            Department = request.Department,
            SponsorshipTypeName = request.SponsorshipType?.Name ?? string.Empty,
            RequestedAmount = request.RequestedAmount,
            EventDate = request.EventDate,
            Status = request.Status,
            UpdatedAtUtc = request.UpdatedAtUtc,
            AvailableActions = GetAvailableActions(request)
        };
    }

    private List<WorkflowHistoryDto> MapHistory(SponsorshipRequest request)
    {
        return request.WorkflowHistory
            .OrderByDescending(x => x.OccurredAtUtc)
            .Select(x => new WorkflowHistoryDto
            {
                Id = x.Id,
                Action = x.Action,
                FromStatus = x.FromStatus,
                ToStatus = x.ToStatus,
                ActorName = x.Actor?.FullName ?? string.Empty,
                ActorRole = x.Actor?.Role.ToString() ?? string.Empty,
                Remarks = x.Remarks,
                OccurredAtUtc = x.OccurredAtUtc
            })
            .ToList();
    }

    private List<string> GetAvailableActions(SponsorshipRequest request)
    {
        var actions = new List<string>();

        if (currentUser.Role == AppRole.Requestor && request.RequestorId == currentUser.UserId)
        {
            if (request.Status == RequestStatus.Draft)
            {
                actions.Add("edit");
                actions.Add("submit");
                actions.Add("cancel");
            }

            if (request.Status == RequestStatus.PendingManagerApproval)
            {
                actions.Add("cancel");
            }
        }

        if (currentUser.Role == AppRole.Manager &&
            request.ManagerId == currentUser.UserId &&
            request.Status == RequestStatus.PendingManagerApproval)
        {
            actions.Add("approve");
            actions.Add("reject");
        }

        if (currentUser.Role == AppRole.FinanceAdmin &&
            request.Status == RequestStatus.PendingFinanceReview)
        {
            actions.Add("approve");
            actions.Add("reject");
        }

        return actions;
    }

    private static WorkflowHistory CreateHistory(
        SponsorshipRequest request,
        WorkflowActionType action,
        RequestStatus fromStatus,
        RequestStatus toStatus,
        Guid actorId,
        string remarks)
    {
        return new WorkflowHistory
        {
            Id = Guid.NewGuid(),
            SponsorshipRequestId = request.Id,
            Action = action,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            ActorId = actorId,
            Remarks = remarks,
            OccurredAtUtc = DateTime.UtcNow
        };
    }
}
