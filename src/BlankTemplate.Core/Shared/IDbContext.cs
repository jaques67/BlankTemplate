using BlankTemplate.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BlankTemplate.Core.Shared;

public interface IDbContext
{
    DbSet<TEntity> Set<TEntity>() where TEntity : class, IEntity;
    
    Task<int> SaveChangesAsync();
}