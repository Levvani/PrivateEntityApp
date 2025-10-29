using Microsoft.AspNetCore.Http;

namespace PrivateEntityApp.Services.Interfaces;

    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile image, int individualId);
        Task DeleteImageAsync(string imagePath);
    }
