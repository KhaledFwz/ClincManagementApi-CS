using ClincManagementApi.DTOs.Doctor;

namespace ClincManagementApi.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<List<DoctorDto>> GetAllAsync();

        Task<DoctorDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateDoctorDto dto);


        Task<bool> UpdateAsync(int id, UpdateDoctorDto dto);


        Task<bool> DeleteAsync(int id);
    }
}
