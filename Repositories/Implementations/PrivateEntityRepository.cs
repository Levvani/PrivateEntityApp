using PrivateEntityApp.Data;
using PrivateEntityApp.DTO;
using PrivateEntityApp.Enums;
using PrivateEntityApp.Models;
using PrivateEntityApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PrivateEntityApp.Repositories.Implementations
{
    public class PrivateEntityRepository : IPrivateEntityRepository
    {
        private readonly ApplicationDbContext _context;
        
        public PrivateEntityRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<PrivateEntity?> GetByIdAsync(int id)
        {
            return await _context.PrivateEntities
                .Include(i => i.City)
                .Include(i => i.PhoneNumbers)
                .Include(i => i.RelatedEntities)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
        
        public async Task<PagedResult<PrivateEntity>> SearchAsync(SearchPrivateEntityDto searchDto)
        {
            var query = _context.PrivateEntities
                .Include(i => i.City)
                .Include(i => i.PhoneNumbers)
                .AsQueryable();
            
            // Quick search
            if (!string.IsNullOrWhiteSpace(searchDto.QuickSearch))
            {
                query = query.Where(i =>
                    i.FirstName.Contains(searchDto.QuickSearch) ||
                    i.LastName.Contains(searchDto.QuickSearch) ||
                    i.PersonalNumber.Contains(searchDto.QuickSearch));
            }
            
            // Detailed search
            if (!string.IsNullOrWhiteSpace(searchDto.FirstName))
                query = query.Where(i => i.FirstName.Contains(searchDto.FirstName));
            
            if (!string.IsNullOrWhiteSpace(searchDto.LastName))
                query = query.Where(i => i.LastName.Contains(searchDto.LastName));
            
            if (!string.IsNullOrWhiteSpace(searchDto.PersonalNumber))
                query = query.Where(i => i.PersonalNumber.Contains(searchDto.PersonalNumber));
            
            if (searchDto.Gender.HasValue)
                query = query.Where(i => i.Gender == searchDto.Gender.Value);
            
            if (searchDto.CityId.HasValue)
                query = query.Where(i => i.CityId == searchDto.CityId.Value);
            
            if (searchDto.DateOfBirthFrom.HasValue)
                query = query.Where(i => i.DateOfBirth >= searchDto.DateOfBirthFrom.Value);
            
            if (searchDto.DateOfBirthTo.HasValue)
                query = query.Where(i => i.DateOfBirth <= searchDto.DateOfBirthTo.Value);
            
            var totalCount = await query.CountAsync();
            
            var items = await query
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();
            
            return new PagedResult<PrivateEntity>
            {
                Items = items,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }
        
        public async Task<PrivateEntity> AddAsync(PrivateEntity individual)
        {
            await _context.PrivateEntities.AddAsync(individual);
            return individual;
        }
        
        public Task UpdateAsync(PrivateEntity individual)
        {
            _context.PrivateEntities.Update(individual);
            return Task.CompletedTask;
        }
        
        public Task DeleteAsync(PrivateEntity individual)
        {
            _context.PrivateEntities.Remove(individual);
            return Task.CompletedTask;
        }
        
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PrivateEntities.AnyAsync(i => i.Id == id);
        }
        
        public async Task<List<RelationReportDto>> GetRelationshipReportAsync()
        {
            var individuals = await _context.PrivateEntities
                .Include(i => i.RelatedEntities)
                .ToListAsync();
            
            var report = individuals.Select(i => new RelationReportDto
            {
                PrivateEntityId = i.Id,
                FirstName = i.FirstName,
                LastName = i.LastName,
                RelationshipCounts = Enum.GetValues<RelationType>()
                    .Select(rt => new RelationshipCountDto
                    {
                        RelationshipType = rt,
                        Count = i.RelatedEntities.Count(r => r.RelationType == rt)
                    })
                    .Where(rc => rc.Count > 0)
                    .ToList()
            }).ToList();
            
            return report;
        }
    }
}