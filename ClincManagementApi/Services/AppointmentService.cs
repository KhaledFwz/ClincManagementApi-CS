using ClincManagementApi.Data;
using ClincManagementApi.DTOs.Appointment;
using ClincManagementApi.Models;
using ClincManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClincManagementApi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDBContext _context;

        public AppointmentService(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<AppointmentDto>> GetAllAsync()
        {
            var appointments = await _context.Appointments.Include(x => x.Doctor)
                .Include(x => x.Patient)
                .Select(x => new AppointmentDto
                {
                    AppointmentDate = x.AppointmentDate,
                    DoctorName = x.Doctor.Name,
                    PatientName = x.Patient.Name,
                }).ToListAsync();
            return appointments;
        }

        public async Task CreateAsync(CreateAppointmentDto dto)
        {
            var appointment = new Appointment
            {
                AppointmentDate = dto.AppointmentDate,
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId

            };

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
        }

    }
}
