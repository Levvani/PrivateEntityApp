using PrivateEntityApp.Models;

namespace PrivateEntityApp.Repositories.Interfaces;

public interface ICityRepository
{
    Task<City?> GetByIdAsync(int id);
    Task<List<City>> GetAllAsync();
}