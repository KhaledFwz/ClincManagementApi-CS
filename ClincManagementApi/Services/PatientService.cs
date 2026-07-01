using ClincManagementApi.Data;
using ClincManagementApi.DTOs.Patient;
using ClincManagementApi.Models;
using ClincManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClincManagementApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDBContext _context;

        public PatientService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<PatientDto>> GetAllAsync()
        {
            return await _context.Patients.Select(x => new PatientDto
            {
                Id = x.Id,
                Name = x.Name,
                Phone = x.Phone,
                Gender = x.Gender,
                Age = x.Age
            }).ToListAsync();
           
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
            if (patient == null) return null;

            return new PatientDto
            {
                Name = patient.Name,
                Age = patient.Age,
                Phone = patient.Phone,
                Gender = patient.Gender
            };
        }

        public async Task CreateAsync(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                Name = dto.Name,
                Age = dto.Age,
                Gender = dto.Gender,
                Phone = dto.Phone
            };

            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();
        }



        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
            if (patient == null) return false;

            patient.Name = dto.Name;
            patient.Phone = dto.Phone;
            patient.Age = dto.Age;
            patient.Gender = dto.Gender;
            await _context.SaveChangesAsync();

            return true;

        }
        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
            if (patient == null) return false;

             _context.Patients.Remove(patient);
            _context.SaveChanges();
            return true;

        }
    }
}
