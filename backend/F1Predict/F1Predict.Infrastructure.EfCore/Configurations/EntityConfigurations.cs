using F1Predict.Data;
using F1Predict.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace F1Predict.Infrastructure.EfCore.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(u => u.Nickname).HasMaxLength(32);
        b.Property(u => u.VkId).HasMaxLength(64);
        b.Property(u => u.TelegramId).HasMaxLength(64);
        
        b.HasIndex(u => u.VkId).IsUnique().HasFilter("\"vk_id\" IS NOT NULL");
        b.HasIndex(u => u.TelegramId).IsUnique().HasFilter("\"telegram_id\" IS NOT NULL");

        b.HasData(DataSeederEf.Users);
    }
}

public class ConstructorConfiguration : IEntityTypeConfiguration<Constructor>
{
    public void Configure(EntityTypeBuilder<Constructor> b)
    {
        b.Property(c => c.Name).HasMaxLength(100);
        b.Property(c => c.Nationality).HasMaxLength(100);
        b.HasData(DataSeederEf.Constructors);
    }
}

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> b)
    {
        b.Property(d => d.FirstName).HasMaxLength(100);
        b.Property(d => d.LastName).HasMaxLength(100);
        b.Property(d => d.Number).HasMaxLength(3);
        b.Property(d => d.Nationality).HasMaxLength(100);

        b.HasIndex(d => d.Number).IsUnique();

        b.HasOne(d => d.Constructor).WithMany()
            .HasForeignKey(d => d.ConstructorId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasData(DataSeederEf.Drivers);
    }
}

public class GrandPrixConfiguration : IEntityTypeConfiguration<GrandPrix>
{
    public void Configure(EntityTypeBuilder<GrandPrix> b)
    {
        b.Property(g => g.Name).HasMaxLength(100);
        b.Property(g => g.CircuitName).HasMaxLength(100);
        b.Property(g => g.Country).HasMaxLength(100);
        b.HasIndex(g => new { g.Year, g.RoundNumber }).IsUnique();
        b.HasData(DataSeederEf.GrandPrix);
    }
}

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> b)
    {
        b.Property(s => s.Name).HasMaxLength(50);
        b.HasOne(s => s.GrandPrix).WithMany(g => g.Sessions)
            .HasForeignKey(s => s.GrandPrixId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasData(DataSeederEf.Sessions);
    }
}

public class SeasonConfiguration : IEntityTypeConfiguration<Season>
{
    public void Configure(EntityTypeBuilder<Season> b)
    {
        b.HasIndex(s => s.Year).IsUnique();
    }
}

public class DriverResultConfiguration : IEntityTypeConfiguration<DriverResult>
{
    public void Configure(EntityTypeBuilder<DriverResult> b)
    {
        b.HasIndex(r => new { r.SessionId, r.DriverId }).IsUnique();
        b.HasIndex(r => new { r.SessionId, r.Position }).IsUnique();

        b.HasOne(r => r.Session).WithMany(s => s.Results)
            .HasForeignKey(r => r.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(r => r.Driver).WithMany()
            .HasForeignKey(r => r.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasData(DataSeederEf.DriverResults);
    }
}

public class PredictionConfiguration : IEntityTypeConfiguration<Prediction>
{
    public void Configure(EntityTypeBuilder<Prediction> b)
    {
        b.HasIndex(p => new { p.UserId, p.SessionId }).IsUnique();

        b.HasOne(p => p.User).WithMany(u => u.Predictions)
            .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(p => p.Session).WithMany()
            .HasForeignKey(p => p.SessionId).OnDelete(DeleteBehavior.Cascade);


        b.HasOne(p => p.DriverTopOne).WithMany()
            .HasForeignKey(p => p.DriverTopOneId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(p => p.DriverTopTwo).WithMany()
            .HasForeignKey(p => p.DriverTopTwoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(p => p.DriverTopThree).WithMany()
            .HasForeignKey(p => p.DriverTopThreeId).OnDelete(DeleteBehavior.Restrict);

        b.HasData(DataSeederEf.Predictions);
    }
}

public class TitleConfiguration : IEntityTypeConfiguration<Title>
{
    public void Configure(EntityTypeBuilder<Title> b)
    {
        b.HasIndex(t => new { t.UserId, t.Year }).IsUnique();
        b.HasOne(t => t.User).WithMany(u => u.Titles)
            .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasData(DataSeederEf.Titles);
    }
}

public class UsersChampionshipConfiguration : IEntityTypeConfiguration<UsersChampionship>
{
    public void Configure(EntityTypeBuilder<UsersChampionship> b)
    {
        b.Property(c => c.InviteCode).HasMaxLength(6);
        b.HasIndex(c => c.InviteCode).IsUnique();

        b.HasOne(c => c.CreatedByUser).WithMany()
            .HasForeignKey(c => c.CreatedByUserId)
            .OnDelete(DeleteBehavior.Cascade); 

        b.HasData(DataSeederEf.UsersChampionships);
    }
}

public class UserInChampionshipConfiguration : IEntityTypeConfiguration<UserInChampionship>
{
    public void Configure(EntityTypeBuilder<UserInChampionship> b)
    {
        b.HasOne(p => p.User).WithOne(u => u.UserInChampionship)
            .HasForeignKey<UserInChampionship>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(p => p.Championship).WithMany(c => c.Users)
            .HasForeignKey(p => p.ChampionshipId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasData(DataSeederEf.UserInChampionships);
    }
}