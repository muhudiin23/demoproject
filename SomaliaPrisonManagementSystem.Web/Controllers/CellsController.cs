using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Data;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Controllers;

public class CellsController(ApplicationDbContext context) : Controller
{
    private const string EntityName = "Cell";

    public async Task<IActionResult> Index()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Index.cshtml", await context.Cells.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var cell = await context.Cells.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (cell is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Details.cshtml", cell);
    }

    public IActionResult Create()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Create.cshtml", new Cell());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cell cell)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Create.cshtml", cell);
        }
        context.Add(cell);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var cell = await context.Cells.FindAsync(id);
        if (cell is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Edit.cshtml", cell);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cell cell)
    {
        if (id != cell.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Edit.cshtml", cell);
        }
        context.Update(cell);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var cell = await context.Cells.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (cell is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Delete.cshtml", cell);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cell = await context.Cells.FindAsync(id);
        if (cell is not null)
        {
            context.Cells.Remove(cell);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
