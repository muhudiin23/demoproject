using System.ComponentModel.DataAnnotations;

namespace SomaliaPrisonManagementSystem.Web.Models;

public class Prisoner
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "National ID")]
    public string NationalId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Admission Date")]
    [DataType(DataType.Date)]
    public DateTime AdmissionDate { get; set; } = DateTime.UtcNow.Date;

    [StringLength(500)]
    public string? Notes { get; set; }
}
