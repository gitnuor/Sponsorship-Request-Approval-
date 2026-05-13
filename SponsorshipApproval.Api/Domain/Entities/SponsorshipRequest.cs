using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Domain.Entities;

public class SponsorshipRequest
{
    public Guid Id { get; set; }
    public string RequestTitle { get; set; } = string.Empty;
    public string RequestorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int SponsorshipTypeId { get; set; }
    public SponsorshipType? SponsorshipType { get; set; }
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
    public RequestStatus Status { get; set; } = RequestStatus.Draft;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public Guid RequestorId { get; set; }
    public User? Requestor { get; set; }
    public Guid ManagerId { get; set; }
    public User? Manager { get; set; }
    public Guid? ReviewedByFinanceAdminId { get; set; }
    public User? ReviewedByFinanceAdmin { get; set; }
    public ICollection<WorkflowHistory> WorkflowHistory { get; set; } = new List<WorkflowHistory>();
}
