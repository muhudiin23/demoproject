using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Data;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Controllers;

public class CasesController(ApplicationDbContext context) : Controller
{
    private const string EntityName = "Case";

    public async Task<IActionResult> Index()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Index.cshtml", await context.Cases.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var prisonCase = await context.Cases.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (prisonCase is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Details.cshtml", prisonCase);
    }

    public IActionResult Create()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Create.cshtml", new Case());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Case prisonCase)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Create.cshtml", prisonCase);
        }
        context.Add(prisonCase);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var prisonCase = await context.Cases.FindAsync(id);
        if (prisonCase is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Edit.cshtml", prisonCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Case prisonCase)
    {
        if (id != prisonCase.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Edit.cshtml", prisonCase);
        }
        context.Update(prisonCase);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var prisonCase = await context.Cases.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (prisonCase is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Delete.cshtml", prisonCase);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var prisonCase = await context.Cases.FindAsync(id);
        if (prisonCase is not null)
        {
            context.Cases.Remove(prisonCase);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
