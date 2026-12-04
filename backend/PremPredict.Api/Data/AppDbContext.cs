using Microsoft.EntityFrameworkCore;
using PremPredict.Api.Models;

namespace PremPredict.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Team> Teams { get; set; } = null!;
    public DbSet<Match> Matches { get; set; } = null!;
    public DbSet<WeeklyPrediction> WeeklyPredictions { get; set; } = null!;
    public DbSet<TablePrediction> TablePredictions { get; set; } = null!;
}