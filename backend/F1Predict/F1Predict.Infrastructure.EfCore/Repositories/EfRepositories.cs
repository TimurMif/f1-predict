using F1Predict.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Predict.Infrastructure.EfCore.Repositories;

public class EfDriverRepository(F1PredictDbContext db) : EfRepository<Driver>(db)
{
    protected override IQueryable<Driver> Query() => Db.Drivers.Include(d => d.Constructor);

    // InMemory возвращал false, если на пилота ссылаются результаты/прогнозы.
    // FK Restrict — страховка в БД, но контракт репозитория сохраняем:
    public override async Task<bool> DeleteAsync(int id)
    {
        if (await Db.DriverResults.AnyAsync(r => r.DriverId == id)) return false;
        if (await Db.Predictions.AnyAsync(p =>
                p.DriverTopOneId == id || p.DriverTopTwoId == id || p.DriverTopThreeId == id))
            return false;
        return await base.DeleteAsync(id);
    }
}

public class EfGrandPrixRepository(F1PredictDbContext db) : EfRepository<GrandPrix>(db)
{
    protected override IQueryable<GrandPrix> Query() => Db.GrandPrix.Include(g => g.Sessions);
}

public class EfSessionRepository(F1PredictDbContext db) : EfRepository<Session>(db)
{
    protected override IQueryable<Session> Query() => Db.Sessions.Include(s => s.GrandPrix);
}

public class EfDriverResultRepository(F1PredictDbContext db) : EfRepository<DriverResult>(db)
{
    protected override IQueryable<DriverResult> Query() =>
        Db.DriverResults.Include(r => r.Driver).ThenInclude(d => d.Constructor);
}

public class EfPredictionRepository(F1PredictDbContext db) : EfRepository<Prediction>(db)
{
    protected override IQueryable<Prediction> Query() =>
        Db.Predictions
            .Include(p => p.User)
            .Include(p => p.Session)
            .Include(p => p.DriverTopOne)
            .Include(p => p.DriverTopTwo)
            .Include(p => p.DriverTopThree);
}

public class EfUserRepository(F1PredictDbContext db) : EfRepository<User>(db)
{
    protected override IQueryable<User> Query() =>
        Db.Users.Include(u => u.Titles).Include(u => u.UserInChampionship);
}

public class EfTitleRepository(F1PredictDbContext db) : EfRepository<Title>(db)
{
    protected override IQueryable<Title> Query() => Db.Titles.Include(t => t.User);
}

public class EfUsersChampionshipRepository(F1PredictDbContext db) : EfRepository<UsersChampionship>(db)
{
    protected override IQueryable<UsersChampionship> Query() =>
        Db.UsersChampionships
            .Include(c => c.CreatedByUser)
            .Include(c => c.Users).ThenInclude(p => p.User);
}

public class EfUserInChampionshipRepository(F1PredictDbContext db) : EfRepository<UserInChampionship>(db)
{
    protected override IQueryable<UserInChampionship> Query() =>
        Db.UserInChampionships.Include(p => p.User).Include(p => p.Championship);
}