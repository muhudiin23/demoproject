using Microsoft.EntityFrameworkCore;
using SomaliaPrisonManagementSystem.Web.Models;

namespace SomaliaPrisonManagementSystem.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Prisoner> Prisoners => Set<Prisoner>();
    public DbSet<Cell> Cells => Set<Cell>();
    public DbSet<Staff> StaffMembers => Set<Staff>();
    public DbSet<Case> Cases => Set<Case>();
    public DbSet<Visit> Visits => Set<Visit>();
}
