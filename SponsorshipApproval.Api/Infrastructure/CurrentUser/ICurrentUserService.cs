using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Infrastructure.CurrentUser;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string FullName { get; }
    string Email { get; }
    string Department { get; }
    AppRole Role { get; }
    bool IsAuthenticated { get; }
}
