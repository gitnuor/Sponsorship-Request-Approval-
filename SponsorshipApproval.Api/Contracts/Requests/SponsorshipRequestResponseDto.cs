using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Contracts.Requests;

public class SponsorshipRequestResponseDto
{
    public Guid Id { get; set; }
    public string RequestTitle { get; set; } = string.Empty;
    public string RequestorName { get; set; } = string.Empty;
    public string RequestorEmail { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int SponsorshipTypeId { get; set; }
    public string SponsorshipTypeName { get; set; } = string.Empty;
    public string EventOrOrganisationName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public decimal RequestedAmount { get; set; }
    public string PurposeJustification { get; set; } = string.Empty;
    public string? SupportingDocumentName { get; set; }
    public string? SupportingDocumentPath { get; set; }
    public string? ExpectedBusinessBenefit { get; set; }
    public string? RequestorRemarks { get; set; }
    public string? ManagerRemarks { get; set; }
    public string? FinanceRemarks { get; set; }
    public RequestStatus Status { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public string? FinanceReviewerName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public List<string> AvailableActions { get; set; } = [];
    public List<WorkflowHistoryDto> History { get; set; } = [];
}

public class WorkflowHistoryDto
{
    public Guid Id { get; set; }
    public WorkflowActionType Action { get; set; }
    public RequestStatus FromStatus { get; set; }
    public RequestStatus ToStatus { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTime OccurredAtUtc { get; set; }
}
