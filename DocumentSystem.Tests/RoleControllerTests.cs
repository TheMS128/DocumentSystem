using DocumentSystem.Controllers;
using DocumentSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class RoleControllerTests : TestBase
{
#pragma warning disable NUnit1032
    private RoleManager<IdentityRole> _roleManager = null!;
    private UserManager<ApplicationUser> _userManager = null!;
#pragma warning restore NUnit1032

    [SetUp]
    public new void Setup()
    {
        base.Setup();
        _roleManager = ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        _userManager = ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    }

    [Test]
    public async Task Create_ValidRole_CreatesRoleInDb()
    {
        var controller = new RoleController(_roleManager, _userManager);
        string roleName = "TestRole";

        var result = await controller.Create(roleName);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        var exists = await _roleManager.RoleExistsAsync(roleName);
        Assert.That(exists, Is.True);
    }

    [Test]
    public async Task Assign_ValidUserAndRole_AssignsRole()
    {
        var controller = new RoleController(_roleManager, _userManager);

        await _roleManager.CreateAsync(new IdentityRole("Manager"));
        var user = new ApplicationUser { UserName = "test", Email = "test@test.com" };
        await _userManager.CreateAsync(user, "Pass123");

        var result = await controller.Assign(user.Id, "Manager");

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var userInDb = await _userManager.FindByIdAsync(user.Id);
        var isInRole = await _userManager.IsInRoleAsync(userInDb!, "Manager");
        Assert.That(isInRole, Is.True);
    }
}