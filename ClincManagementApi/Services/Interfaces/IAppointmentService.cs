using ClincManagementApi.DTOs.Appointment;

namespace ClincManagementApi.Services.Interfaces
{
    public interface IAppointmentService
    {
        public Task<List<AppointmentDto>> GetAllAsync();

        public Task CreateAsync(CreateAppointmentDto dto);
    }
}
