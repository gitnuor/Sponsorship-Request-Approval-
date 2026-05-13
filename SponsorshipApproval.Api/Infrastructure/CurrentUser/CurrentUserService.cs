using System.Security.Claims;
using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Infrastructure.CurrentUser;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid UserId => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
    public string FullName => User?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
    public string Email => User?.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
    public string Department => User?.FindFirstValue("department") ?? string.Empty;
    public AppRole Role => Enum.TryParse<AppRole>(User?.FindFirstValue(ClaimTypes.Role), out var role) ? role : AppRole.Requestor;
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
}
