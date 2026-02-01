using DocumentSystem.Controllers;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace DocumentSystem.Tests;

[TestFixture]
public class HomeControllerTests
{
    [Test]
    public void Index_ReturnsViewResult()
    {
        var controller = new HomeController();

        var result = controller.Index();

        Assert.That(result, Is.InstanceOf<ViewResult>());
    }

    [Test]
    public void Privacy_ReturnsViewResult()
    {
        var controller = new HomeController();

        var result = controller.Privacy();

        Assert.That(result, Is.InstanceOf<ViewResult>());
    }
}