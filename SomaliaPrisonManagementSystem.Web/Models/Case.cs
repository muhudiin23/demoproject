using System.ComponentModel.DataAnnotations;

namespace SomaliaPrisonManagementSystem.Web.Models;

public class Case
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Prisoner ID")]
    public int PrisonerId { get; set; }

    [Required]
    [StringLength(250)]
    [Display(Name = "Case Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(100)]
    [Display(Name = "Court Status")]
    public string? CourtStatus { get; set; }

    [Display(Name = "Filed Date")]
    [DataType(DataType.Date)]
    public DateTime? FiledDate { get; set; }
}
