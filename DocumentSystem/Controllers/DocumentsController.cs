using DocumentSystem.Data;
using DocumentSystem.Enums;
using DocumentSystem.Models;
using DocumentSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DocumentSystem.Controllers;

[Authorize]
public class DocumentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _appEnvironment;

    public DocumentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
        IWebHostEnvironment appEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _appEnvironment = appEnvironment;
    }

    private void PopulateTagDropdowns(int? selectedType = null, int? selectedDept = null, int? selectedCase = null)
    {
        var allTags = _context.Tags.ToList();

        ViewBag.Types = new SelectList(allTags.Where(t => t.Category == TagCategory.DocumentType), "TagID", "Name",
            selectedType);
        ViewBag.Departments = new SelectList(allTags.Where(t => t.Category == TagCategory.Department), "TagID", "Name",
            selectedDept);
        ViewBag.Cases = new SelectList(allTags.Where(t => t.Category == TagCategory.Case), "TagID", "Name",
            selectedCase);
    }

    private bool DocumentExists(int id)
    {
        return _context.Documents.Any(e => e.DocumentID == id);
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        var query = _context.Documents
            .Include(d => d.Author)
            .Include(d => d.Tags)
            .AsQueryable();

        if (!User.IsInRole("Administrator") && !User.IsInRole("Manager"))
        {
            query = query.Where(d => d.AuthorId == user.Id);
        }

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Download(int? id)
    {
        if (id == null) return NotFound();

        var document = await _context.Documents.FindAsync(id);
        if (document == null || string.IsNullOrEmpty(document.FilePath))
        {
            return NotFound("Файл не найден.");
        }

        var user = await _userManager.GetUserAsync(User);
        if (document.AuthorId != user.Id && !User.IsInRole("Manager") && !User.IsInRole("Administrator"))
        {
            return Forbid();
        }

        string fullPath = Path.Combine(_appEnvironment.ContentRootPath, "Uploads", document.FilePath);

        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound("Файл физически отсутствует на сервере.");
        }

        return PhysicalFile(fullPath, "application/octet-stream", document.OriginalFileName);
    }

    public IActionResult Create()
    {
        PopulateTagDropdowns();
        return View(new DocumentFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DocumentFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Получаем текущего пользователя
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var document = new Document
            {
                Title = model.Title,
                Description = model.Content,
                Status = DocumentStatus.Created,
                CreatedAt = DateTime.Now,
                AuthorId = user.Id,
                Tags = new List<Tag>()
            };

            if (model.UploadedFile != null)
            {
                string uploadsFolder = Path.Combine(_appEnvironment.ContentRootPath, "Uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid() + "_" + model.UploadedFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.UploadedFile.CopyToAsync(fileStream);
                }

                document.FilePath = uniqueFileName;
                document.OriginalFileName = model.UploadedFile.FileName;
            }

            if (model.SelectedTypeId.HasValue)
            {
                var tag = await _context.Tags.FindAsync(model.SelectedTypeId.Value);
                if (tag != null) document.Tags.Add(tag);
            }

            if (model.SelectedDepartmentId.HasValue)
            {
                var tag = await _context.Tags.FindAsync(model.SelectedDepartmentId.Value);
                if (tag != null) document.Tags.Add(tag);
            }

            if (model.SelectedCaseId.HasValue)
            {
                var tag = await _context.Tags.FindAsync(model.SelectedCaseId.Value);
                if (tag != null) document.Tags.Add(tag);
            }

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateTagDropdowns(model.SelectedTypeId, model.SelectedDepartmentId, model.SelectedCaseId);

        return View(model);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var document = await _context.Documents
            .Include(d => d.Tags)
            .FirstOrDefaultAsync(d => d.DocumentID == id);

        if (document == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (document.AuthorId != user.Id && !User.IsInRole("Manager") && !User.IsInRole("Administrator"))
        {
            return Forbid();
        }

        var model = new DocumentFormViewModel
        {
            DocumentID = document.DocumentID,
            Title = document.Title,
            Content = document.Description,
            Status = document.Status,
            CurrentFileName = document.OriginalFileName,
            SelectedTypeId = document.Tags.FirstOrDefault(t => t.Category == TagCategory.DocumentType)?.TagID,
            SelectedDepartmentId = document.Tags.FirstOrDefault(t => t.Category == TagCategory.Department)?.TagID,
            SelectedCaseId = document.Tags.FirstOrDefault(t => t.Category == TagCategory.Case)?.TagID
        };

        PopulateTagDropdowns(model.SelectedTypeId, model.SelectedDepartmentId, model.SelectedCaseId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DocumentFormViewModel model)
    {
        if (id != model.DocumentID) return NotFound();

        var existingDoc = await _context.Documents
            .Include(d => d.Tags)
            .FirstOrDefaultAsync(d => d.DocumentID == id);

        if (existingDoc == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (existingDoc.AuthorId != user.Id && !User.IsInRole("Manager") && !User.IsInRole("Administrator"))
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            try
            {
                existingDoc.Title = model.Title;
                existingDoc.Description = model.Content;
                existingDoc.Status = model.Status;

                if (model.UploadedFile != null)
                {
                    if (!string.IsNullOrEmpty(existingDoc.FilePath))
                    {
                        string oldPath = Path.Combine(_appEnvironment.ContentRootPath, "Uploads", existingDoc.FilePath);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string uploadsFolder = Path.Combine(_appEnvironment.ContentRootPath, "Uploads");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid() + "_" + model.UploadedFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.UploadedFile.CopyToAsync(fileStream);
                    }

                    existingDoc.FilePath = uniqueFileName;
                    existingDoc.OriginalFileName = model.UploadedFile.FileName;
                }

                existingDoc.Tags.Clear();
                if (model.SelectedTypeId.HasValue)
                    existingDoc.Tags.Add(await _context.Tags.FindAsync(model.SelectedTypeId.Value));
                if (model.SelectedDepartmentId.HasValue)
                    existingDoc.Tags.Add(await _context.Tags.FindAsync(model.SelectedDepartmentId.Value));
                if (model.SelectedCaseId.HasValue)
                    existingDoc.Tags.Add(await _context.Tags.FindAsync(model.SelectedCaseId.Value));

                _context.Update(existingDoc);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocumentExists(model.DocumentID)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        PopulateTagDropdowns(model.SelectedTypeId, model.SelectedDepartmentId, model.SelectedCaseId);
        return View(model);
    }

    [Authorize(Roles = "Manager, Administrator")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var document = await _context.Documents.FirstOrDefaultAsync(m => m.DocumentID == id);
        if (document == null) return NotFound();

        return View(document);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        if (document != null)
        {
            if (!string.IsNullOrEmpty(document.FilePath))
            {
                string fullPath = Path.Combine(_appEnvironment.ContentRootPath, "Uploads", document.FilePath);
                if (System.IO.File.Exists(fullPath))
                {
                    try
                    {
                        System.IO.File.Delete(fullPath);
                    }
                    catch
                    {
                    }
                }
            }

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}