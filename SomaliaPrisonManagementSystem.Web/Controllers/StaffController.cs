using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Data;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Controllers;

public class StaffController(ApplicationDbContext context) : Controller
{
    private const string EntityName = "Staff";

    public async Task<IActionResult> Index()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Index.cshtml", await context.StaffMembers.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var staff = await context.StaffMembers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (staff is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Details.cshtml", staff);
    }

    public IActionResult Create()
    {
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Create.cshtml", new Staff());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Staff staff)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Create.cshtml", staff);
        }
        context.Add(staff);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var staff = await context.StaffMembers.FindAsync(id);
        if (staff is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Edit.cshtml", staff);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Staff staff)
    {
        if (id != staff.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Entity"] = EntityName;
            return View("~/Views/Crud/Edit.cshtml", staff);
        }
        context.Update(staff);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var staff = await context.StaffMembers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (staff is null) return NotFound();
        ViewData["Entity"] = EntityName;
        return View("~/Views/Crud/Delete.cshtml", staff);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var staff = await context.StaffMembers.FindAsync(id);
        if (staff is not null)
        {
            context.StaffMembers.Remove(staff);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
