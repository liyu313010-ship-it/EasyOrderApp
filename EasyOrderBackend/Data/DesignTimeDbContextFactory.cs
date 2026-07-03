using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EasyOrderBackend.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EasyOrderDbContext>
{
    public EasyOrderDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<EasyOrderDbContext>()
            .UseMySql(
                "Server=localhost;Database=EasyOrderDB;User=design;Password=design;",
                new MySqlServerVersion(new Version(9, 4, 0)))
            .Options;
        return new EasyOrderDbContext(options);
    }
}
