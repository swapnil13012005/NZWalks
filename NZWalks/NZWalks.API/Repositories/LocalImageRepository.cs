using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext dbContext;

        public LocalImageRepository(
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            NZWalksDbContext dbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
        }

        public async Task<Image> Upload(Image image)
        {
            var imageDirectory = Path.Combine(webHostEnvironment.ContentRootPath, "Images");
            Directory.CreateDirectory(imageDirectory);

            var safeFileName = $"{Guid.NewGuid():N}{image.FileExtension.ToLowerInvariant()}";
            var localFilePath = Path.Combine(imageDirectory, safeFileName);

            await using (var stream = new FileStream(localFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await image.File.CopyToAsync(stream);
            }

            var request = httpContextAccessor.HttpContext?.Request;
            if (request == null)
            {
                File.Delete(localFilePath);
                throw new InvalidOperationException("The current HTTP request is unavailable.");
            }

            image.FileName = Path.GetFileNameWithoutExtension(safeFileName);
            image.FilePath = $"{request.Scheme}://{request.Host}{request.PathBase}/Images/{safeFileName}";

            try
            {
                await dbContext.Images.AddAsync(image);
                await dbContext.SaveChangesAsync();
                return image;
            }
            catch
            {
                if (File.Exists(localFilePath))
                {
                    File.Delete(localFilePath);
                }

                throw;
            }
        }
    }
}