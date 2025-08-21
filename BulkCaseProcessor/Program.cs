using BulkCaseProcessor.Data;
using BulkCaseProcessor.Options;
using BulkCaseProcessor.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var host = new HostBuilder()
    .ConfigureAppConfiguration(cfg =>
    {
        cfg.AddJsonFile("appsettings.json", optional: true)
           .AddJsonFile("local.settings.json", optional: true)
           .AddEnvironmentVariables();
    })
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((ctx, services) =>
    {
        var config = ctx.Configuration;

        services.Configure<CaseApiOptions>(config.GetSection("CaseApi"));

        // EF Core DbContext
        services.AddDbContext<BulkCaseDbContext>(options =>
            options.UseSqlServer(config["SqlConnectionString"]));

        // Repository
        services.AddScoped<IBulkCaseRepository, EfBulkCaseRepository>();

        // HttpClient + CaseSender (unchanged)
        services.AddHttpClient("CaseApi");
        services.AddScoped<ICaseSender, CaseSender>();
    })
    .Build();

await host.RunAsync();
