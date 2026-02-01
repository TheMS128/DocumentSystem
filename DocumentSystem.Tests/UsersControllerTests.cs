using DocumentSystem.Controllers;
using DocumentSystem.Models;
using DocumentSystem.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class UsersControllerTests : TestBase
{
#pragma warning disable NUnit1032
    private UserManager<ApplicationUser> _userManager = null!;
    private RoleManager<IdentityRole> _roleManager = null!;
#pragma warning restore NUnit1032

    [SetUp]
    public new void Setup()
    {
        base.Setup();
        _userManager = ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        _roleManager = ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    }

    [Test]
    public async Task Create_ValidModel_CreatesUserAndRedirects()
    {
        // Arrange
        var controller = new UsersController(_userManager, _roleManager);
        var model = new CreateUserViewModel
        {
            Email = "newuser@test.com",
            Password = "Password123",
            FirstName = "John",
            LastName = "Doe",
            Role = "" // Без роли
        };

        // Act
        var result = await controller.Create(model);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        var createdUser = await _userManager.FindByEmailAsync("newuser@test.com");
        Assert.That(createdUser, Is.Not.Null);
        Assert.That(createdUser!.FirstName, Is.EqualTo("John"));
    }

    [Test]
    public async Task DeleteConfirmed_RemovesUser()
    {
        // Arrange
        var user = new ApplicationUser { UserName = "del", Email = "del@test.com" };
        await _userManager.CreateAsync(user, "Pass123");
        var controller = new UsersController(_userManager, _roleManager);

        // Act
        var result = await controller.DeleteConfirmed(user.Id);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        var deletedUser = await _userManager.FindByIdAsync(user.Id);
        Assert.That(deletedUser, Is.Null);
    }
}