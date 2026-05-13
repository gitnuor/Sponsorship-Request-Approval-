using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Contracts.Requests;

public class RequestSummaryDto
{
    public Guid Id { get; set; }
    public string RequestTitle { get; set; } = string.Empty;
    public string RequestorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string SponsorshipTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public DateTime EventDate { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public List<string> AvailableActions { get; set; } = [];
}
