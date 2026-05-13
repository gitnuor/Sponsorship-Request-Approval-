using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SponsorshipApproval.Api.Contracts.Auth;
using SponsorshipApproval.Api.Data;
using SponsorshipApproval.Api.Infrastructure.Auth;

namespace SponsorshipApproval.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ApplicationDbContext dbContext, IJwtTokenService jwtTokenService, IOptions<JwtSettings> jwtOptions) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == request.Email && x.Password == request.Password);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var settings = jwtOptions.Value;

        return Ok(new LoginResponseDto
        {
            Token = jwtTokenService.GenerateToken(user),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
            User = new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Department = user.Department,
                Role = user.Role
            }
        });
    }
}
