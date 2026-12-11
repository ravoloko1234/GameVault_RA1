using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Repositorio.RepositorioEF;
namespace Repositorio.RepositorioEF.Migrations;
[DbContext(typeof(GameVaultDbContext))]
public class GameVaultDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => MigrationModel.Configure(modelBuilder);
}
