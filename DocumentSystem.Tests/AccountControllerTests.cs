using DocumentSystem.Controllers;
using DocumentSystem.Models;
using DocumentSystem.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class AccountControllerTests : TestBase
{
#pragma warning disable NUnit1032
    private UserManager<ApplicationUser> _userManager = null!;
    private SignInManager<ApplicationUser> _signInManager = null!;
    private RoleManager<IdentityRole> _roleManager = null!;
#pragma warning restore NUnit1032

    [SetUp]
    public new void Setup()
    {
        base.Setup();
        _userManager = ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        _signInManager = ServiceProvider.GetRequiredService<SignInManager<ApplicationUser>>();
        _roleManager = ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var httpContextAccessor = ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        var context = new DefaultHttpContext();
        context.RequestServices = ServiceProvider;
        httpContextAccessor.HttpContext = context;
    }

    [Test]
    public async Task Register_ValidModel_CreatesUserAndRedirects()
    {
        var controller = new AccountController(_userManager, _signInManager, _roleManager);

        var httpContext = new DefaultHttpContext();
        httpContext.RequestServices = ServiceProvider;

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new ControllerActionDescriptor()
        };

        var model = new RegisterViewModel
        {
            Email = "reg@test.com",
            Password = "Pass123",
            ConfirmPassword = "Pass123"
        };

        var result = await controller.Register(model);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var user = await _userManager.FindByEmailAsync("reg@test.com");
        Assert.That(user, Is.Not.Null);

        var isInRole = await _userManager.IsInRoleAsync(user!, "Employee");
        Assert.That(isInRole, Is.True);
    }
}