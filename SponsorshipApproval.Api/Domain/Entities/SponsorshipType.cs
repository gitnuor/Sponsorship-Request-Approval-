namespace SponsorshipApproval.Api.Domain.Entities;

public class SponsorshipType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<SponsorshipRequest> Requests { get; set; } = new List<SponsorshipRequest>();
}
