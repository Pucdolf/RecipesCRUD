using Cookbook.Infrastructure.DbContext;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cookbook.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseEnvironment("Test");
        builder.ConfigureServices(services =>
        {
            // var descriptor = services.SingleOrDefault(t =>
            //     t.ServiceType == typeof(DbContextOptions<AppDbContext>));
            //
            // if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options => { options.UseInMemoryDatabase("DatabaseTest"); });
        });
    }
}