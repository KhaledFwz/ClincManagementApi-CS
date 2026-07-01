using ClincManagementApi.Data;
using ClincManagementApi.DTOs.Doctor;
using ClincManagementApi.Models;
using ClincManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClincManagementApi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDBContext _context;

        public DoctorService(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<DoctorDto>> GetAllAsync()
        {
            var doctors = await _context.Doctors.Include(x => x.Specialization)
                .Select(x => new DoctorDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Phone = x.Phone,
                    SpecializationName = x.Specialization.Name
                }).ToListAsync();
            return doctors;

        }



        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors.Include(x => x.Specialization)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (doctor == null) return null;
            return new DoctorDto
            {
                Name = doctor.Name,
                Phone = doctor.Phone,
                SpecializationName = doctor.Specialization.Name
            };
        }


        public async Task CreateAsync(CreateDoctorDto dto)
        {
            var doctor = new Doctor
            {
                Name = dto.Name,
                Phone = dto.Phone,
                SpecializationId = dto.SpecializationId
            };
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            var upDoctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
            if (upDoctor == null) return false;

            upDoctor.Name = dto.Name;
            upDoctor.Phone = dto.Phone;
            upDoctor.SpecializationId = dto.SpecializationId;

            await _context.SaveChangesAsync();
            return true;
           
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deldoctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
            if (deldoctor == null) return false;

            _context.Doctors.Remove(deldoctor);
            _context.SaveChanges();
            return true;
        }
    }
}
