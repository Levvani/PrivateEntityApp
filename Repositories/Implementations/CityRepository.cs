using PrivateEntityApp.Data;
using PrivateEntityApp.Models;
using PrivateEntityApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PrivateEntityApp.Repositories.Implementations
{
    public class CityRepository : ICityRepository
    {
        private readonly ApplicationDbContext _context;
        
        public CityRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<City?> GetByIdAsync(int id)
        {
            return await _context.Cities.FindAsync(id);
        }
        
        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}