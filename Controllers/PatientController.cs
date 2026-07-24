using HospitalManagementSystem.Models.Entities;
using HospitalManagementSystem.Models.ViewModels;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class PatientController : Controller
    {
        private readonly PatientService _patientService;

        public PatientController(PatientService patientService)
        {
            _patientService = patientService;
        }

        // LIST
        public async Task<IActionResult> Index(string? searchTerm, string? sortOrder)
        {
            var patients = await _patientService.GetAllPatientsAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            ViewBag.IdSort = sortOrder == "id" ? "id_desc" : "id";
            ViewBag.FirstNameSort = sortOrder == "firstname" ? "firstname_desc" : "firstname";
            ViewBag.LastNameSort = sortOrder == "lastname" ? "lastname_desc" : "lastname";

            switch (sortOrder)
            {
                case "id":
                    patients = patients.OrderBy(p => p.Id).ToList();
                    break;

                case "id_desc":
                    patients = patients.OrderByDescending(p => p.Id).ToList();
                    break;

                case "firstname":
                    patients = patients.OrderBy(p => p.FirstName).ToList();
                    break;

                case "firstname_desc":
                    patients = patients.OrderByDescending(p => p.FirstName).ToList();
                    break;

                case "lastname":
                    patients = patients.OrderBy(p => p.LastName).ToList();
                    break;

                case "lastname_desc":
                    patients = patients.OrderByDescending(p => p.LastName).ToList();
                    break;

                default:
                    patients = patients.OrderBy(p => p.Id).ToList();
                    break;
            }

            return View(patients);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            var model = new PatientViewModel();

            return View(model);
        }

        // CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create(PatientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var patient = new Patient
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                NationalId = model.NationalId,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                BloodType = model.BloodType,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Address = model.Address,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            await _patientService.AddPatientAsync(patient);

            TempData["SuccessMessage"] = "Patient added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            var model = new PatientViewModel
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                NationalId = patient.NationalId,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodType = patient.BloodType,
                PhoneNumber = patient.PhoneNumber,
                Email = patient.Email,
                Address = patient.Address
            };

            return View(model);
        }

        // EDIT (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(PatientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var patient = await _patientService.GetPatientByIdAsync(model.Id);

            if (patient == null)
            {
                return NotFound();
            }

            patient.FirstName = model.FirstName;
            patient.LastName = model.LastName;
            patient.NationalId = model.NationalId;
            patient.DateOfBirth = model.DateOfBirth;
            patient.Gender = model.Gender;
            patient.BloodType = model.BloodType;
            patient.PhoneNumber = model.PhoneNumber;
            patient.Email = model.Email;
            patient.Address = model.Address;

            await _patientService.UpdatePatientAsync(patient);

            TempData["SuccessMessage"] = "Patient updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _patientService.DeletePatientAsync(id);

            TempData["SuccessMessage"] = "Patient deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}