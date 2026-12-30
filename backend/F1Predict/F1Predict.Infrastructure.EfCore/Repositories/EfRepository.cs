using F1Predict.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace F1Predict.Infrastructure.EfCore.Repositories;

/// <summary>
/// Базовый EF-репозиторий. Наследники переопределяют Query(), добавляя Include
/// для навигаций, которые сервисы и маппинг ожидают увидеть загруженными.
/// </summary>
public class EfRepository<T>(F1PredictDbContext db) : IRepository<T> where T : class
{
    protected readonly F1PredictDbContext Db = db;

    protected virtual IQueryable<T> Query() => Db.Set<T>();

    public Task<List<T>> GetAllAsync() => Query().ToListAsync();

    public Task<T?> GetByIdAsync(int id) =>
        Query().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public async Task<T> AddAsync(T entity)
    {
        Db.Add(entity);
        await Db.SaveChangesAsync(); // Id сгенерирует БД (identity)
        return entity;
    }

    public async Task<bool> UpdateAsync(T entity)
    {
        var id = (int)Db.Entry(entity).Property("Id").CurrentValue!;
        var tracked = Db.Set<T>().Local.FirstOrDefault(e =>
            (int)Db.Entry(e).Property("Id").CurrentValue! == id);

        if (tracked is not null && !ReferenceEquals(tracked, entity))
            Db.Entry(tracked).CurrentValues.SetValues(entity); // обновляем уже отслеживаемый экземпляр
        else
            Db.Entry(entity).State = EntityState.Modified;     // подключаем только корень, не граф

        try
        {
            await Db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException) // строки с таким Id нет
        {
            return false;
        }
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await Db.Set<T>().FindAsync(id);
        if (entity is null) return false;
        Db.Remove(entity);
        await Db.SaveChangesAsync();
        return true;
    }
}