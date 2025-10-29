using PrivateEntityApp.DTO;
using PrivateEntityApp.Models;

namespace PrivateEntityApp.Repositories.Interfaces
{
    public interface IPrivateEntityRepository
    {
        Task<PrivateEntity?> GetByIdAsync(int id);
        Task<PagedResult<PrivateEntity>> SearchAsync(SearchPrivateEntityDto searchDto);
        Task<PrivateEntity> AddAsync(PrivateEntity privateEntity);
        Task UpdateAsync(PrivateEntity privateEntity);
        Task DeleteAsync(PrivateEntity principalEntity);
        Task<bool> ExistsAsync(int id);
        Task<List<RelationReportDto>> GetRelationshipReportAsync();
    }
}