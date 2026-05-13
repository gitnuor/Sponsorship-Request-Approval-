using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public AppRole Role { get; set; }
    public Guid? ManagerId { get; set; }
    public User? Manager { get; set; }
    public ICollection<User> DirectReports { get; set; } = new List<User>();
    public ICollection<SponsorshipRequest> SubmittedRequests { get; set; } = new List<SponsorshipRequest>();
}
