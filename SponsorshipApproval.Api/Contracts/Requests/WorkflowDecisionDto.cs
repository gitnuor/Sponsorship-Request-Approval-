using System.ComponentModel.DataAnnotations;

namespace SponsorshipApproval.Api.Contracts.Requests;

public class WorkflowDecisionDto
{
    public bool Approved { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }
}
