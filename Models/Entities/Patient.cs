using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models.Entities;

public class Patient
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public required string FirstName { get; set; }

    [Required]
    [StringLength(50)]
    public required string LastName { get; set; }

    [Required]
    [StringLength(11)]
    public required string NationalId { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [StringLength(10)]
    public required string Gender { get; set; }

    [StringLength(5)]
    public string? BloodType { get; set; }

    [Required]
    [Phone]
    public required string PhoneNumber { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
}