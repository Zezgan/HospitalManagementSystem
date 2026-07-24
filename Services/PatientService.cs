using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class PatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Patient>> GetAllPatientsAsync(string? searchTerm = null)
        {
            var query = _context.Patients
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.FirstName.Contains(searchTerm) ||
                    p.LastName.Contains(searchTerm) ||
                    p.NationalId.Contains(searchTerm));
            }

            return await query.ToListAsync();
        }
        public async Task AddPatientAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
        }
        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }
        public async Task UpdatePatientAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }
        public async Task DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return;
            }

            patient.IsActive = false;

            await _context.SaveChangesAsync();
        }

        public async Task<int> GetPatientCountAsync()
        {
            return await _context.Patients.CountAsync();
        }
    }


}
