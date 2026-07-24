using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models.ViewModels
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Patient")]
        public int PatientId { get; set; }

        [Required]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [Required]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        public bool IsCompleted { get; set; }

        public List<SelectListItem> PatientOptions { get; set; } = new();

        public List<SelectListItem> DoctorOptions { get; set; } = new();
    }
}
