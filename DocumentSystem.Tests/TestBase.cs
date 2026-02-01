using DocumentSystem.Data;
using DocumentSystem.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace DocumentSystem.Tests;

public class TestBase
{
    protected ServiceProvider ServiceProvider { get; private set; } = null!;
    protected ApplicationDbContext Context { get; private set; } = null!;
    
    public class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = "wwwroot";
        public IFileProvider WebRootFileProvider { get; set; } = null!;
        public string ApplicationName { get; set; } = "DocumentSystem";
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public string EnvironmentName { get; set; } = "Development";
    }

    [SetUp]
    public void Setup()
    {
        var services = new ServiceCollection();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite("DataSource=:memory:"));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 3;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.AddLogging(lb => lb.AddConsole());
        services.AddHttpContextAccessor();
        services.AddSingleton<IWebHostEnvironment, FakeWebHostEnvironment>();

        services.AddControllersWithViews();

        ServiceProvider = services.BuildServiceProvider();

        Context = ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Context.Database.OpenConnection();
        Context.Database.EnsureCreated();
    }

    [TearDown]
    public void TearDown()
    {
        Context.Database.CloseConnection();
        Context.Dispose();
        ServiceProvider.Dispose();
    }
}
