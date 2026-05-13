using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SponsorshipApproval.Api.Contracts.Files;

namespace SponsorshipApproval.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class FilesController(IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(5_000_000)]
    public async Task<ActionResult<FileUploadResponseDto>> Upload(IFormFile file)
    {
        if (file.Length == 0)
        {
            return BadRequest(new { message = "File is empty." });
        }

        var uploadsRoot = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(uploadsRoot);

        var sanitizedFileName = Path.GetFileName(file.FileName);
        var storedFileName = $"{Guid.NewGuid()}_{sanitizedFileName}";
        var fullPath = Path.Combine(uploadsRoot, storedFileName);

        await using var stream = System.IO.File.Create(fullPath);
        await file.CopyToAsync(stream);

        var relativePath = $"/uploads/{storedFileName}";

        return Ok(new FileUploadResponseDto
        {
            FileName = sanitizedFileName,
            RelativePath = relativePath,
            PublicUrl = $"{Request.Scheme}://{Request.Host}{relativePath}"
        });
    }
}
