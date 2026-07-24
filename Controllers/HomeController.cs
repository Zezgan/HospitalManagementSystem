using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Models.ViewModels;

namespace HospitalManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PatientService _patientService;
        private readonly DoctorService _doctorService;
        private readonly AppointmentService _appointmentService;

        public HomeController(
            ILogger<HomeController> logger,
            PatientService patientService,
            DoctorService doctorService,
            AppointmentService appointmentService)
        {
            _logger = logger;
            _patientService = patientService;
            _doctorService = doctorService;
            _appointmentService = appointmentService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TotalPatients = await _patientService.GetPatientCountAsync(),
                TotalDoctors = await _doctorService.GetDoctorCountAsync(),
                TotalAppointments = await _appointmentService.GetAppointmentCountAsync(),
                UpcomingAppointments = await _appointmentService.GetUpcomingAppointmentsAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
