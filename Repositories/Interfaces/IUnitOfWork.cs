namespace PrivateEntityApp.Repositories.Interfaces;

public interface IUnitOfWork: IDisposable
{
    IPrivateEntityRepository PrivateEntities { get; }  
    ICityRepository Cities { get; }
    Task<int> SaveChangesAsync();
}