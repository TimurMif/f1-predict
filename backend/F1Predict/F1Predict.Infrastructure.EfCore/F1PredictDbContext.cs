using F1Predict.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Predict.Infrastructure.EfCore;

/// <summary>
/// EF Core контекст (PostgreSQL). InMemory-контекст F1PredictContext в Domain пока живёт параллельно.
/// </summary>
public class F1PredictDbContext(DbContextOptions<F1PredictDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Constructor> Constructors => Set<Constructor>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<GrandPrix> GrandPrix => Set<GrandPrix>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<DriverResult> DriverResults => Set<DriverResult>();
    public DbSet<Prediction> Predictions => Set<Prediction>();
    public DbSet<UsersChampionship> UsersChampionships => Set<UsersChampionship>();
    public DbSet<UserInChampionship> UserInChampionships => Set<UserInChampionship>();
    public DbSet<Title> Titles => Set<Title>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(F1PredictDbContext).Assembly);
    }
}