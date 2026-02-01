using DocumentSystem.Controllers;
using DocumentSystem.Enums;
using DocumentSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class TagsControllerTests : TestBase
{
    [Test]
    public async Task Create_ValidTag_RedirectsToIndex_AndSavesToDb()
    {
        var controller = new TagsController(Context);
        var newTag = new Tag { Name = "TestTag", Category = TagCategory.Department };

        var result = await controller.Create(newTag);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        var redirect = (RedirectToActionResult)result;
        Assert.That(redirect.ActionName, Is.EqualTo(nameof(TagsController.Index)));

        var savedTag = await Context.Tags.FirstOrDefaultAsync(t => t.Name == "TestTag");
        Assert.That(savedTag, Is.Not.Null);
        Assert.That(savedTag!.Category, Is.EqualTo(TagCategory.Department));
    }

    [Test]
    public async Task Index_ReturnsView_WithListOfTags()
    {
        Context.Tags.Add(new Tag { Name = "Tag1", Category = TagCategory.Case });
        Context.Tags.Add(new Tag { Name = "Tag2", Category = TagCategory.DocumentType });
        await Context.SaveChangesAsync();

        var controller = new TagsController(Context);

        var result = await controller.Index();

        Assert.That(result, Is.InstanceOf<ViewResult>());
        var viewResult = (ViewResult)result;
        var model = viewResult.Model as List<Tag>;
        
        Assert.That(model, Is.Not.Null);
        Assert.That(model!.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task Edit_ValidTag_UpdatesDb()
    {
        var tag = new Tag { Name = "OldName", Category = TagCategory.Case };
        Context.Tags.Add(tag);
        await Context.SaveChangesAsync();

        var controller = new TagsController(Context);
        tag.Name = "NewName"; 

        var result = await controller.Edit(tag.TagID, tag);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        
        var updatedTag = await Context.Tags.FindAsync(tag.TagID);
        Assert.That(updatedTag!.Name, Is.EqualTo("NewName"));
    }

    [Test]
    public async Task DeleteConfirmed_RemovesTagFromDb()
    {
        var tag = new Tag { Name = "ToDelete", Category = TagCategory.Department };
        Context.Tags.Add(tag);
        await Context.SaveChangesAsync();

        var controller = new TagsController(Context);

        var result = await controller.DeleteConfirmed(tag.TagID);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(await Context.Tags.AnyAsync(t => t.TagID == tag.TagID), Is.False);
    }
}