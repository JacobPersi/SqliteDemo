using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;
using SqliteWasmBlazor;

namespace SqliteDemo.DataServices;

public static partial class ServiceHelper
{
    public static void AddDataServices(IServiceCollection services)
    {
        services.AddDbContextFactory<TestDbContext>(options =>
        {
            var connection = new SqliteWasmConnection($"Data Source={nameof(TestDbContext)}.db");
            options.UseSqliteWasm(connection);
        });
        services.AddSingleton<IDBInitializationService, DBInitializationService>();
    }

    public static async Task InitializeDatabaseAsync(WebAssemblyHost host)
    {
        await host.Services.InitializeSqliteWasmDatabaseAsync<TestDbContext>();

        var logLevel =
#if DEBUG
            Microsoft.Extensions.Logging.LogLevel.Debug;
#else
            Microsoft.Extensions.Logging.LogLevel.Error;
#endif
        SqliteWasmLogger.SetLogLevel(logLevel);

        using (var scope = host.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var factory = services.GetRequiredService<IDbContextFactory<TestDbContext>>();
            var context = await factory.CreateDbContextAsync();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
           // SeedData(context);
        }
    }

    private static void SeedData(TestDbContext dbContext)
    {
        dbContext.Test.Add(new SqliteDemo.Database.Entities.TestEntity() { Value = new SqliteDemo.Database.Entities.TestData { Name = "Emilie", Age = 26 } });
        dbContext.SaveChanges();
    }
}
