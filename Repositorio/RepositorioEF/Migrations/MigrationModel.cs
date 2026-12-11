using Microting.EntityFrameworkCore.MySql.Metadata;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;
namespace Repositorio.RepositorioEF.Migrations;
internal static class MigrationModel
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16").HasAnnotation("Relational:MaxIdentifierLength", 64);
        modelBuilder.Entity("Modelo.Entidades.Game", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
            b.Property<double>("EuropeSales").HasColumnType("double"); b.Property<double>("GlobalSales").HasColumnType("double");
            b.Property<string>("Genre").IsRequired().HasMaxLength(120).HasColumnType("varchar(120)");
            b.Property<string>("Name").IsRequired().HasMaxLength(250).HasColumnType("varchar(250)");
            b.Property<double>("JapanSales").HasColumnType("double"); b.Property<double>("NorthAmericaSales").HasColumnType("double");
            b.Property<double>("OtherSales").HasColumnType("double"); b.Property<string>("Platform").IsRequired().HasMaxLength(60).HasColumnType("varchar(60)");
            b.Property<string>("Publisher").IsRequired().HasMaxLength(180).HasColumnType("varchar(180)"); b.Property<int?>("Year").HasColumnType("int");
            b.HasKey("Id"); b.HasIndex("Name"); b.HasIndex("Platform"); b.HasIndex("Genre"); b.ToTable("Games");
        });
        modelBuilder.Entity("Modelo.Entidades.AppUser", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
            b.Property<string>("PasswordHash").IsRequired().HasMaxLength(500).HasColumnType("varchar(500)");
            b.Property<string>("Role").IsRequired().HasMaxLength(30).HasColumnType("varchar(30)"); b.Property<string>("Username").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            b.HasKey("Id"); b.HasIndex("Username").IsUnique(); b.ToTable("Users");
        });
    }
}
