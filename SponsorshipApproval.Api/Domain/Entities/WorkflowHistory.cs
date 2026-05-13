using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Domain.Entities;

public class WorkflowHistory
{
    public Guid Id { get; set; }
    public Guid SponsorshipRequestId { get; set; }
    public SponsorshipRequest? SponsorshipRequest { get; set; }
    public WorkflowActionType Action { get; set; }
    public RequestStatus FromStatus { get; set; }
    public RequestStatus ToStatus { get; set; }
    public Guid ActorId { get; set; }
    public User? Actor { get; set; }
    public string? Remarks { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
