namespace SponsorshipApproval.Api.Contracts.Files;

public class FileUploadResponseDto
{
    public string FileName { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string PublicUrl { get; set; } = string.Empty;
}
