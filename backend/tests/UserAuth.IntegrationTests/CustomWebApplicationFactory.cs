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
    /// <summary>
    /// Custom WebApplicationFactory that replaces the PostgreSQL database
    /// with a SQLite in-memory database for fast, isolated integration tests.
    /// A single SQLite connection is kept open for the lifetime of the factory
    /// so the in-memory database persists across requests.
    /// </summary>
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory()
        {
            // The connection must stay open so the in-memory database survives.
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove everything related to EF Core and Npgsql so we can
                // register a clean SQLite-backed context without provider conflicts.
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

                // Build the DbContextOptions manually so only SQLite is registered
                // as a provider -- this avoids the dual-provider validation error.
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

        /// <summary>
        /// Called once the host is fully built. Creates the database schema.
        /// </summary>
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
