using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using WebATB.Interfaces;

namespace WebATB.Services;

public class ImageService : IImageService
{
    private readonly IConfiguration _configuration;
    private readonly List<int> _imageSizes;

    public ImageService(IConfiguration configuration)
    {
        _configuration = configuration;
        _imageSizes = configuration
            .GetRequiredSection("ImageSizes")
            .Get<List<int>>() ?? new List<int> { 256, 512, 1024 };
    }

    public async Task DeleteImageAsync(string name)
    {
        var dir = Path.Combine(Directory.GetCurrentDirectory(), _configuration["ImagesDir"] ?? "images");

        Task[] tasks = _imageSizes
            .AsParallel()
            .Select(size =>
            {
                return Task.Run(() =>
                {
                    var path = Path.Combine(dir, $"{size}_{name}");
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                });
            })
            .ToArray();

        await Task.WhenAll(tasks);
    }

    public async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("No file provided or file is empty.");
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("File must be an image.");
        }

        using MemoryStream ms = new();
        await file.CopyToAsync(ms);
        var bytes = ms.ToArray();

        var imageName = await SaveImageAsync(bytes);
        return imageName;
    }

    private async Task<string> SaveImageAsync(byte[] bytes)
    {
        string imageName = Guid.NewGuid().ToString() + ".webp";
        Task[] tasks = _imageSizes
            .AsParallel()
            .Select(s => SaveImageAsync(bytes, imageName, s))
            .ToArray();
        await Task.WhenAll(tasks);
        return imageName;
    }

    /// <summary>
    /// Зберігає зображення у різних розмірах
    /// </summary>
    /// <param name="bytes">набір байтів зображення</param>
    /// <param name="name">назва фото</param>
    /// <param name="size">розмір із яким зберігати</param>
    /// <returns></returns>
    private async Task SaveImageAsync(byte[] bytes, string name, int size)
    {
        var dirName = _configuration.GetValue<string>("ImagesDir") ?? "images";
        var dirPath = Path.Combine(Directory.GetCurrentDirectory(), dirName);
        Directory.CreateDirectory(dirPath);
        var path = Path.Combine(dirPath, $"{size}_{name}");

        try
        {
            using var image = Image.Load(bytes);
            image.Mutate(imgContext => {
                imgContext.Resize(new ResizeOptions
                {
                    Size = new Size(size, size),
                    Mode = ResizeMode.Max
                });
            });
            await image.SaveAsWebpAsync(path);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to process image for size {size}: {ex.Message}", ex);
        }
    }
}