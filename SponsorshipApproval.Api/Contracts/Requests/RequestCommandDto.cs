using System.ComponentModel.DataAnnotations;

namespace SponsorshipApproval.Api.Contracts.Requests;

public class RequestCommandDto
{
    [MaxLength(500)]
    public string? Remarks { get; set; }
}
