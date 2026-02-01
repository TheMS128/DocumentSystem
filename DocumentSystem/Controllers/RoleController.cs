using DocumentSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DocumentSystem.Controllers;

[Authorize(Roles = "Administrator")]
public class RoleController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly List<string> _systemRoles = new() { "Administrator", "Manager", "Employee" };

    public RoleController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        ViewBag.SystemRoles = _systemRoles;
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string roleName)
    {
        if (!string.IsNullOrWhiteSpace(roleName))
        {
            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded) return RedirectToAction("Index");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name != null && _systemRoles.Contains(role.Name))
        {
            return RedirectToAction("Index");
        }

        return View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string roleName)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name != null && _systemRoles.Contains(role.Name))
        {
            ModelState.AddModelError("", "Нельзя изменять системные роли.");
            return View(role);
        }

        if (!string.IsNullOrWhiteSpace(roleName))
        {
            role.Name = roleName;
            var result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded) return RedirectToAction("Index");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
        }

        return View(role);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name != null && _systemRoles.Contains(role.Name))
        {
            return RedirectToAction("Index");
        }

        return View(role);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name != null && _systemRoles.Contains(role.Name))
        {
            return RedirectToAction("Index");
        }

        await _roleManager.DeleteAsync(role);

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Assign()
    {
        ViewBag.Users = new SelectList(_userManager.Users.ToList(), "Id", "UserName");
        ViewBag.Roles = new SelectList(_roleManager.Roles.ToList(), "Name", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null && !string.IsNullOrEmpty(roleName))
        {
            if (!await _userManager.IsInRoleAsync(user, roleName))
            {
                var result = await _userManager.AddToRoleAsync(user, roleName);
                if (result.Succeeded) return RedirectToAction("Index");

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            else
            {
                ModelState.AddModelError("", "Пользователь уже имеет эту роль.");
            }
        }

        ViewBag.Users = new SelectList(_userManager.Users.ToList(), "Id", "UserName");
        ViewBag.Roles = new SelectList(_roleManager.Roles.ToList(), "Name", "Name");
        return View();
    }
}