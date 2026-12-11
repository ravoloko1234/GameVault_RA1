using Microsoft.EntityFrameworkCore;
using Modelo.Entidades;
namespace Repositorio.RepositorioEF;
public class GameVaultDbContext(DbContextOptions<GameVaultDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<AppUser> Users => Set<AppUser>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Game>(e =>
        {
            e.ToTable("Games"); e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(250).IsRequired();
            e.Property(x => x.Platform).HasMaxLength(60);
            e.Property(x => x.Genre).HasMaxLength(120);
            e.Property(x => x.Publisher).HasMaxLength(180);
            e.HasIndex(x => x.Name);
            e.HasIndex(x => x.Platform);
            e.HasIndex(x => x.Genre);
        });
        b.Entity<AppUser>(e =>
        {
            e.ToTable("Users"); e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.Role).HasMaxLength(30);
        });
    }
}
