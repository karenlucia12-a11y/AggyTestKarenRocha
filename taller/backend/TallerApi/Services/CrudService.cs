using Microsoft.EntityFrameworkCore;
using TallerApi.Data;
using TallerApi.Models;

namespace TallerApi.Services;

public interface ICrudService<T> where T : class, IEntity
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task<bool> UpdateAsync(int id, T entity);
    Task<bool> DeleteAsync(int id);
}

public class CrudService<T>(TallerDbContext db) : ICrudService<T> where T : class, IEntity
{
    protected readonly TallerDbContext Db = db;

    public Task<List<T>> GetAllAsync() => Db.Set<T>().AsNoTracking().OrderBy(e => e.Id).ToListAsync();

    public Task<T?> GetByIdAsync(int id) => Db.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task<T> CreateAsync(T entity)
    {
        entity.Id = 0;
        Db.Set<T>().Add(entity);
        await Db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(int id, T entity)
    {
        if (!await Db.Set<T>().AnyAsync(e => e.Id == id)) return false;
        entity.Id = id;
        Db.Set<T>().Update(entity);
        await Db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await Db.Set<T>().FindAsync(id);
        if (entity is null) return false;
        Db.Set<T>().Remove(entity);
        await Db.SaveChangesAsync();
        return true;
    }
}
