using DocumentSystem.Data;
using DocumentSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Data Source=app.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;          // Не требовать цифры
    options.Password.RequiredLength = 4;            // Мин. длина 4 символа
    options.Password.RequireNonAlphanumeric = false;// Не требовать спецсимволы (!@#)
    options.Password.RequireUppercase = false;      // Не требовать заглавные
    options.Password.RequireLowercase = false;      // Не требовать строчные
    
    options.User.RequireUniqueEmail = true;         // Email должен быть уникальным
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        context.Database.Migrate();

        string[] roleNames = { "Administrator", "Manager", "Employee" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        if (await userManager.FindByEmailAsync("admin@localhost") == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin@localhost",
                Email = "admin@localhost",
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "admin");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Administrator");
            }
        }

        if (await userManager.FindByEmailAsync("manager@localhost") == null)
        {
            var managerUser = new ApplicationUser
            {
                UserName = "manager@localhost",
                Email = "manager@localhost",
                FirstName = "Ivan",
                LastName = "Boss",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(managerUser, "manager");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(managerUser, "Manager");
            }
        }

        if (await userManager.FindByEmailAsync("employee@localhost") == null)
        {
            var employeeUser = new ApplicationUser
            {
                UserName = "employee@localhost",
                Email = "employee@localhost",
                FirstName = "Peter",
                LastName = "Worker",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(employeeUser, "employee");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(employeeUser, "Employee");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при наполнении базы данных начальными данными.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();