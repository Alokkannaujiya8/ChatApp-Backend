using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FilesController(IWebHostEnvironment environment) : ControllerBase
{
    private static readonly string[] AllowedImageTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];
    private const long MaxFileSize = 10 * 1024 * 1024;

    [HttpPost("upload")]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<ActionResult<FileUploadResponse>> Upload(IFormFile file)
    {
        if (file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest("Maximum file size is 10 MB.");
        }

        var uploadsPath = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(file.FileName);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadsPath, storedName);

        await using var stream = System.IO.File.Create(fullPath);
        await file.CopyToAsync(stream);

        var type = AllowedImageTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase) ? "image" : "file";
        return Ok(new FileUploadResponse($"/uploads/{storedName}", type, file.FileName));
    }
}

public record FileUploadResponse(string Url, string Type, string FileName);
