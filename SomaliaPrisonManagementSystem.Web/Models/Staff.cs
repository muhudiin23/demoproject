using System.ComponentModel.DataAnnotations;

namespace SomaliaPrisonManagementSystem.Web.Models;

public class Staff
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Role { get; set; } = string.Empty;

    [Phone]
    [StringLength(40)]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(120)]
    [Display(Name = "Email Address")]
    public string? EmailAddress { get; set; }
}
