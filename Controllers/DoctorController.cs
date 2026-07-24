using HospitalManagementSystem.Models.Entities;
using HospitalManagementSystem.Models.ViewModels;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DoctorService _doctorService;

        public DoctorController(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // LIST
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            return View(doctors);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View(new DoctorViewModel());
        }

        // CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create(DoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var doctor = new Doctor
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Specialization = model.Specialization,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            await _doctorService.AddDoctorAsync(doctor);

            TempData["SuccessMessage"] = "Doctor added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound();

            var model = new DoctorViewModel
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Specialization = doctor.Specialization,
                PhoneNumber = doctor.PhoneNumber,
                Email = doctor.Email
            };

            return View(model);
        }

        // EDIT (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(DoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var doctor = await _doctorService.GetDoctorByIdAsync(model.Id);

            if (doctor == null)
                return NotFound();

            doctor.FirstName = model.FirstName;
            doctor.LastName = model.LastName;
            doctor.Specialization = model.Specialization;
            doctor.PhoneNumber = model.PhoneNumber;
            doctor.Email = model.Email;

            await _doctorService.UpdateDoctorAsync(doctor);

            TempData["SuccessMessage"] = "Doctor updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _doctorService.DeleteDoctorAsync(id);

            TempData["SuccessMessage"] = "Doctor deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}