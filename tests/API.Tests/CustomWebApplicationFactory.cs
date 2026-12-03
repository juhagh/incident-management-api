using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string TestConnectionString = "DataSource=:memory:";
    private const string TestJwtKey = "test-ci-secret-key-at-least-32-characters-long";
    public const string AdminUsername = "adminuser";
    public const string AdminPassword = "adminPassw0rd@";
    public const string AdminRole = "Admin";
    public const string OperatorUsername = "operatoruser";
    public const string OperatorPassword = "operatorPassw0rd@";
    public const string OperatorRole = "Operator";
    
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", TestJwtKey);

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DemoUsers:Users:0:Username"] = AdminUsername,
                ["DemoUsers:Users:0:Password"] = AdminPassword,
                ["DemoUsers:Users:0:Role"] = AdminRole,
                ["DemoUsers:Users:1:Username"] = OperatorUsername,
                ["DemoUsers:Users:1:Password"] = OperatorPassword,
                ["DemoUsers:Users:1:Role"] = OperatorRole
            });
        });
        
        builder.ConfigureServices(services =>
        {
            // Register SQLite
            var connection = new SqliteConnection(TestConnectionString);
            connection.Open();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connection));
            
            // Re-register IApplicationDbContext pointing to SQLite context
            services.AddScoped<IApplicationDbContext>(sp =>
                sp.GetRequiredService<ApplicationDbContext>());
            
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
            db.Set<Incident>().Add(
                Incident.Create(
                    "Test Incident",
                    "Seeded for integration test",
                    IncidentSeverity.Critical,
                    1));
            db.SaveChanges();
            
            // // Replace the JWT bearer MW config
            // services.PostConfigure<JwtBearerOptions>(
            //     JwtBearerDefaults.AuthenticationScheme, options =>
            //     {
            //         options.TokenValidationParameters.IssuerSigningKey =
            //             new SymmetricSecurityKey(
            //                 Encoding.UTF8.GetBytes(TestJwtKey));
            //     });
        });
    }
}