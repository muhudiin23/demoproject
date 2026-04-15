using System.ComponentModel.DataAnnotations;

namespace SomaliaPrisonManagementSystem.Web.Models;

public class Visit
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Prisoner ID")]
    public int PrisonerId { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Visitor Name")]
    public string VisitorName { get; set; } = string.Empty;

    [Display(Name = "Relationship to Prisoner")]
    [StringLength(80)]
    public string? Relationship { get; set; }

    [Required]
    [Display(Name = "Visit Date")]
    [DataType(DataType.Date)]
    public DateTime VisitDate { get; set; } = DateTime.UtcNow.Date;

    [Display(Name = "Approved")]
    public bool IsApproved { get; set; }
}
