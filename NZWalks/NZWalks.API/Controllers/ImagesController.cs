using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private const long MaxFileSize = 10 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }

        [HttpPost("Upload")]
        [Authorize(Roles = "Writer")]
        [RequestSizeLimit(MaxFileSize)]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request)
        {
            if (request?.File == null || request.File.Length == 0)
            {
                return BadRequest("Please select a non-empty image file.");
            }

            if (request.File.Length > MaxFileSize)
            {
                return BadRequest("Image size must not exceed 10 MB.");
            }

            var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest("Only JPG, JPEG, and PNG files are supported.");
            }

            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return BadRequest("Image name is required.");
            }

            if (!await HasValidImageSignature(request.File, extension))
            {
                return BadRequest("The uploaded file is not a valid JPG, JPEG, or PNG image.");
            }

            var image = new Image
            {
                File = request.File,
                FileExtension = extension,
                FileSizeInBytes = request.File.Length,
                FileName = Guid.NewGuid().ToString("N"),
                FileDescription = request.FileDescription
            };

            await imageRepository.Upload(image);
            return Ok(image);
        }

        private static async Task<bool> HasValidImageSignature(IFormFile file, string extension)
        {
            var header = new byte[8];

            await using var stream = file.OpenReadStream();
            var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

            if (extension == ".png")
            {
                byte[] pngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };
                return bytesRead == pngSignature.Length && header.SequenceEqual(pngSignature);
            }

            return bytesRead >= 3 &&
                   header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }
    }
}