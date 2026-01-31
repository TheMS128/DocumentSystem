using DocumentSystem.Data;
using DocumentSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentSystem.Controllers;

[Authorize] 
public class DocumentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DocumentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var documents = await _context.Documents.Include(d => d.Author).ToListAsync();
        return View(documents);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Document document)
    {
        ModelState.Remove("Author");
        ModelState.Remove("AuthorId");

        if (ModelState.IsValid)
        {
            var user = await _userManager.GetUserAsync(User);
            document.AuthorId = user.Id;
            document.CreatedAt = DateTime.Now;

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(document);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var document = await _context.Documents.FindAsync(id);
        if (document == null) return NotFound();

        return View(document);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Document document)
    {
        if (id != document.DocumentID) return NotFound();

        ModelState.Remove("Author");
        ModelState.Remove("AuthorId");

        if (ModelState.IsValid)
        {
            try
            {
                var existingDoc = await _context.Documents.FindAsync(id);
                if (existingDoc != null)
                {
                    existingDoc.Title = document.Title;
                    existingDoc.Content = document.Content;

                    _context.Update(existingDoc);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocumentExists(document.DocumentID)) return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(document);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var document = await _context.Documents
            .FirstOrDefaultAsync(m => m.DocumentID == id);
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
            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool DocumentExists(int id)
    {
        return _context.Documents.Any(e => e.DocumentID == id);
    }
}