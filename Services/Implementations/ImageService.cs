using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PrivateEntityApp.Services.Interfaces;

namespace PrivateEntityApp.Services.Implementations;

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageService> _logger;


public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
    {
        _environment = environment;
        _logger = logger;
    }
    
    public async Task<string> SaveImageAsync(IFormFile image, int individualId)
    {
        if (image == null || image.Length == 0)
            throw new ArgumentException("Invalid image file");
        
        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException("Invalid file type. Only jpg, jpeg, png, and gif are allowed");
        
        // Validate file size (max 5MB)
        if (image.Length > 5 * 1024 * 1024)
            throw new ArgumentException("File size must not exceed 5MB");
        
        // Create images directory if it doesn't exist
        var imagesPath = Path.Combine(_environment.WebRootPath, "images");
        if (!Directory.Exists(imagesPath))
            Directory.CreateDirectory(imagesPath);
        
        // Generate unique filename
        var fileName = $"{individualId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(imagesPath, fileName);
        
        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }
        
        // Return relative path
        return $"/images/{fileName}";
    }
    
    public Task DeleteImageAsync(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return Task.CompletedTask;
        
        try
        {
            var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                _logger.LogInformation($"Deleted image: {imagePath}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting image: {imagePath}");
        }
        
        return Task.CompletedTask;
    }
}