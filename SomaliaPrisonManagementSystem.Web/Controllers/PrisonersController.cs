using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Data;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Controllers;

public class PrisonersController(ApplicationDbContext context) : Controller
{
    private const string EntityName = "Prisoner";

    public async Task<IActionResult> Index()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Index.cshtml", await context.Prisoners.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var prisoner = await context.Prisoners.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (prisoner is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Details.cshtml", prisoner);
    }

    public IActionResult Create()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Create.cshtml", new Prisoner());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Prisoner prisoner)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Create.cshtml", prisoner);
        }
        context.Add(prisoner);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var prisoner = await context.Prisoners.FindAsync(id);
        if (prisoner is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Edit.cshtml", prisoner);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Prisoner prisoner)
    {
        if (id != prisoner.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Edit.cshtml", prisoner);
        }
        context.Update(prisoner);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var prisoner = await context.Prisoners.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (prisoner is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Delete.cshtml", prisoner);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var prisoner = await context.Prisoners.FindAsync(id);
        if (prisoner is not null)
        {
            context.Prisoners.Remove(prisoner);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
