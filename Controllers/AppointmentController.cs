using HospitalManagementSystem.Models.Entities;
using HospitalManagementSystem.Models.ViewModels;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppointmentService _appointmentService;
        private readonly PatientService _patientService;
        private readonly DoctorService _doctorService;

        public AppointmentController(
            AppointmentService appointmentService,
            PatientService patientService,
            DoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();

            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            var model = new AppointmentViewModel();

            var patients = await _patientService.GetAllPatientsAsync();
            var doctors = await _doctorService.GetAllDoctorsAsync();

            model.PatientOptions = patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.FirstName} {p.LastName}"
            }).ToList();

            model.DoctorOptions = doctors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"Dr. {d.FirstName} {d.LastName} - {d.Specialization}"
            }).ToList();

            model.AppointmentDate = DateTime.Now;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var patients = await _patientService.GetAllPatientsAsync();
                var doctors = await _doctorService.GetAllDoctorsAsync();

                model.PatientOptions = patients.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.FirstName} {p.LastName}"
                }).ToList();

                model.DoctorOptions = doctors.Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"Dr. {d.FirstName} {d.LastName} - {d.Specialization}"
                }).ToList();

                return View(model);
            }

            var appointment = new Appointment
            {
                PatientId = model.PatientId,
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate,
                Notes = model.Notes,
                IsCompleted = false
            };

            await _appointmentService.AddAppointmentAsync(appointment);

            TempData["SuccessMessage"] = "Appointment created successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            var patients = await _patientService.GetAllPatientsAsync();
            var doctors = await _doctorService.GetAllDoctorsAsync();

            var model = new AppointmentViewModel
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                Notes = appointment.Notes,
                IsCompleted = appointment.IsCompleted,

                PatientOptions = patients.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.FirstName} {p.LastName}"
                }).ToList(),

                DoctorOptions = doctors.Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"Dr. {d.FirstName} {d.LastName} - {d.Specialization}"
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var patients = await _patientService.GetAllPatientsAsync();
                var doctors = await _doctorService.GetAllDoctorsAsync();

                model.PatientOptions = patients.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.FirstName} {p.LastName}"
                }).ToList();

                model.DoctorOptions = doctors.Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"Dr. {d.FirstName} {d.LastName} - {d.Specialization}"
                }).ToList();

                return View(model);
            }

            var appointment =
                await _appointmentService.GetAppointmentByIdAsync(model.Id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.PatientId = model.PatientId;
            appointment.DoctorId = model.DoctorId;
            appointment.AppointmentDate = model.AppointmentDate;
            appointment.Notes = model.Notes;
            appointment.IsCompleted = model.IsCompleted;

            await _appointmentService.UpdateAppointmentAsync(appointment);

            TempData["SuccessMessage"] =
                "Appointment updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _appointmentService.DeleteAppointmentAsync(id);

            TempData["SuccessMessage"] =
                "Appointment deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}