using System.ComponentModel.DataAnnotations;

namespace SomaliaPrisonManagementSystem.Web.Models;

public class Cell
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Cell Number")]
    public string CellNumber { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Capacity { get; set; } = 1;

    [Display(Name = "Current Occupancy")]
    [Range(0, 100)]
    public int CurrentOccupancy { get; set; }

    [StringLength(200)]
    [Display(Name = "Block / Wing")]
    public string? Block { get; set; }
}
