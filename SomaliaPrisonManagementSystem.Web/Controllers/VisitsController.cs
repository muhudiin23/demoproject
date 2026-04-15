using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Data;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Controllers;

public class VisitsController(ApplicationDbContext context) : Controller
{
    private const string EntityName = "Visit";

    public async Task<IActionResult> Index()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Index.cshtml", await context.Visits.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var visit = await context.Visits.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
        if (visit is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Details.cshtml", visit);
    }

    public IActionResult Create()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Create.cshtml", new Visit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Visit visit)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Create.cshtml", visit);
        }
        context.Add(visit);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var visit = await context.Visits.FindAsync(id);
        if (visit is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Edit.cshtml", visit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Visit visit)
    {
        if (id != visit.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Edit.cshtml", visit);
        }
        context.Update(visit);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var visit = await context.Visits.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
        if (visit is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Delete.cshtml", visit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var visit = await context.Visits.FindAsync(id);
        if (visit is not null)
        {
            context.Visits.Remove(visit);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
