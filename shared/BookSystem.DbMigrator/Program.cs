using Serilog;
using BookSystem.Administration.EntityFrameworkCore;
using BookSystem.Projects.EntityFrameworkCore;
using BookSystem.SaaS.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;

namespace BookSystem.DbMigrator;

internal class Program
{
    private static async Task Main(string[] args)
    {
        BookSystemLogging.Initialize();

        var builder = Host.CreateApplicationBuilder(args);

        builder.AddServiceDefaults();

        builder.AddNpgsqlDbContext<AdministrationDbContext>(
            connectionName: BookSystemNames.AdministrationDb
        );
        builder.AddNpgsqlDbContext<IdentityDbContext>(connectionName: BookSystemNames.IdentityServiceDb);
        builder.AddNpgsqlDbContext<SaaSDbContext>(connectionName: BookSystemNames.SaaSDb);
        builder.AddNpgsqlDbContext<ProjectsDbContext>(connectionName: BookSystemNames.ProjectsDb);

        builder.Configuration.AddAppSettingsSecretsJson();

        builder.Logging.AddSerilog();

        builder.Services.AddHostedService<DbMigratorHostedService>();

        var host = builder.Build();

        await host.RunAsync();
    }
}
