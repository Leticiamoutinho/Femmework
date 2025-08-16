using Femmework.Infra.Context;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace Femmework.API.Infra.Context
{
    public class FemmeworkContextFactory : IDesignTimeDbContextFactory<FemmeworkContext>
    {
        public FemmeworkContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FemmeworkContext>();
                       

            optionsBuilder.UseMySql(FemmeworkContext.connectionString, ServerVersion.AutoDetect(FemmeworkContext.connectionString));

            return new FemmeworkContext(optionsBuilder.Options);
        }
    }
}
