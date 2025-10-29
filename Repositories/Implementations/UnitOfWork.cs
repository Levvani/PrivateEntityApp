using PrivateEntityApp.Data;
using PrivateEntityApp.Repositories.Interfaces;

namespace PrivateEntityApp.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IPrivateEntityRepository? _individuals;
        private ICityRepository? _cities;
        
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IPrivateEntityRepository PrivateEntities
        {
            get
            {
                // Lazy initialization - only create when first accessed
                _individuals ??= new PrivateEntityRepository(_context);
                return _individuals;
            }
        }
        
        public ICityRepository Cities
        {
            get
            {
                // Lazy initialization - only create when first accessed
                _cities ??= new CityRepository(_context);
                return _cities;
            }
        }
        
        public async Task<int> SaveChangesAsync()
        {
            // This commits all changes to the database
            // Returns the number of rows affected
            return await _context.SaveChangesAsync();
        }
        
        public void Dispose()
        {
            // Clean up database connection
            _context.Dispose();
        }
    }
}