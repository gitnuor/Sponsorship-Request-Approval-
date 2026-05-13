using System.ComponentModel.DataAnnotations;

namespace SponsorshipApproval.Api.Contracts.Requests;

public class UpsertSponsorshipRequestDto
{
    [Required]
    [MaxLength(200)]
    public string RequestTitle { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string RequestorName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int SponsorshipTypeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string EventOrOrganisationName { get; set; } = string.Empty;

    [Required]
    public DateTime EventDate { get; set; }

    [Range(typeof(decimal), "1", "1000000000")]
    public decimal RequestedAmount { get; set; }

    [Required]
    public string PurposeJustification { get; set; } = string.Empty;

    public string? SupportingDocumentName { get; set; }
    public string? SupportingDocumentPath { get; set; }
    public string? ExpectedBusinessBenefit { get; set; }
    public string? RequestorRemarks { get; set; }
}
