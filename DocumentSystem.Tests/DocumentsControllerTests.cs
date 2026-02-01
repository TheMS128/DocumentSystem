using System.Security.Claims;
using DocumentSystem.Controllers;
using DocumentSystem.Enums;
using DocumentSystem.Models;
using DocumentSystem.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class DocumentsControllerTests : TestBase
{
#pragma warning disable NUnit1032
    private UserManager<ApplicationUser> _userManager = null!;
    private IWebHostEnvironment _env = null!;
#pragma warning restore NUnit1032

    [SetUp]
    public new void Setup()
    {
        base.Setup();
        _userManager = ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        _env = ServiceProvider.GetRequiredService<IWebHostEnvironment>();
    }

    private void SetupControllerContext(Controller controller, string userId, string role = "Employee")
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, "testuser"),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Test]
    public async Task Create_ValidDocument_SavesToDbAndRedirects()
    {
        var user = new ApplicationUser { UserName = "doc_author", Email = "author@doc.com" };
        await _userManager.CreateAsync(user, "Pass123");

        var controller = new DocumentsController(Context, _userManager, _env);
        SetupControllerContext(controller, user.Id);

        var model = new DocumentFormViewModel
        {
            Title = "My Report",
            Content = "Some content",
            Status = DocumentStatus.Created
        };

        var result = await controller.Create(model);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var doc = Context.Documents.FirstOrDefault(d => d.Title == "My Report");
        Assert.That(doc, Is.Not.Null);
        Assert.That(doc!.AuthorId, Is.EqualTo(user.Id));
    }

    [Test]
    public async Task Edit_AuthorCanEditOwnDocument()
    {
        var user = new ApplicationUser { UserName = "editor", Email = "editor@doc.com" };
        await _userManager.CreateAsync(user, "Pass123");

        var doc = new Document
        {
            Title = "Old Title",
            Description = "Old Desc",
            AuthorId = user.Id,
            CreatedAt = DateTime.Now
        };
        Context.Documents.Add(doc);
        await Context.SaveChangesAsync();

        var controller = new DocumentsController(Context, _userManager, _env);
        SetupControllerContext(controller, user.Id);

        var editModel = new DocumentFormViewModel
        {
            DocumentID = doc.DocumentID,
            Title = "New Title",
            Content = "New Desc",
            Status = DocumentStatus.UnderReview
        };

        var result = await controller.Edit(doc.DocumentID, editModel);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var updatedDoc = await Context.Documents.FindAsync(doc.DocumentID);
        Assert.That(updatedDoc!.Title, Is.EqualTo("New Title"));
    }
}