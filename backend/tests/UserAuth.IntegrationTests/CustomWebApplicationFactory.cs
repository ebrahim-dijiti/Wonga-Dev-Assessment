using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using UserAuth.Infrastructure.Data;

namespace UserAuth.IntegrationTests
{
    // swaps out Postgres for in-memory SQLite so tests run without a real DB
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory()
        {
            // keep connection open or the in-memory db gets destroyed
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // strip out all the Npgsql/EF registrations so we can use SQLite instead
                var descriptorsToRemove = services
                    .Where(d =>
                        (d.ServiceType.FullName?.Contains("EntityFramework") ?? false) ||
                        (d.ServiceType.FullName?.Contains("DbContext") ?? false) ||
                        (d.ServiceType.FullName?.Contains("Npgsql") ?? false) ||
                        d.ServiceType == typeof(AppDbContext) ||
                        d.ServiceType == typeof(DbConnection) ||
                        (d.ImplementationType?.FullName?.Contains("EntityFramework") ?? false) ||
                        (d.ImplementationType?.FullName?.Contains("Npgsql") ?? false) ||
                        (d.ImplementationType?.FullName?.Contains("DbContext") ?? false))
                    .ToList();

                foreach (var d in descriptorsToRemove)
                {
                    services.Remove(d);
                }

                // register SQLite context to avoid dual-provider conflict
                services.AddScoped(_ =>
                {
                    var opts = new DbContextOptionsBuilder<AppDbContext>()
                        .UseSqlite(_connection)
                        .ConfigureWarnings(w => w.Ignore(
                            Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning))
                        .Options;
                    return new AppDbContext(opts);
                });
            });

            builder.UseEnvironment("Development");
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);

            using var scope = host.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            return host;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection.Dispose();
        }
    }
}
