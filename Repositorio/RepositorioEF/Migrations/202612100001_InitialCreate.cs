using Microting.EntityFrameworkCore.MySql.Metadata;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Repositorio.RepositorioEF;
namespace Repositorio.RepositorioEF.Migrations;
[DbContext(typeof(GameVaultDbContext))]
[Migration("202612100001_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Games", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
            Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
            Platform = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
            Genre = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
            Publisher = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false),
            Year = table.Column<int>(type: "int", nullable: true),
            NorthAmericaSales = table.Column<double>(type: "double", nullable: false),
            EuropeSales = table.Column<double>(type: "double", nullable: false),
            JapanSales = table.Column<double>(type: "double", nullable: false),
            OtherSales = table.Column<double>(type: "double", nullable: false),
            GlobalSales = table.Column<double>(type: "double", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Games", x => x.Id));
        migrationBuilder.CreateTable(name: "Users", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
            Username = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
            PasswordHash = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
            Role = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Users", x => x.Id));
        migrationBuilder.CreateIndex(name: "IX_Games_Name", table: "Games", column: "Name");
        migrationBuilder.CreateIndex(name: "IX_Games_Platform", table: "Games", column: "Platform");
        migrationBuilder.CreateIndex(name: "IX_Games_Genre", table: "Games", column: "Genre");
        migrationBuilder.CreateIndex(name: "IX_Users_Username", table: "Users", column: "Username", unique: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder) { migrationBuilder.DropTable(name: "Games"); migrationBuilder.DropTable(name: "Users"); }
    protected override void BuildTargetModel(ModelBuilder modelBuilder) => MigrationModel.Configure(modelBuilder);
}
