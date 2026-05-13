using SponsorshipApproval.Api.Domain.Entities;

namespace SponsorshipApproval.Api.Infrastructure.Auth;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
