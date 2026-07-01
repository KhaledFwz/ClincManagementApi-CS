using ClincManagementApi.DTOs.Patient;

namespace ClincManagementApi.Services.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientDto>> GetAllAsync();

        Task<PatientDto?> GetByIdAsync(int id);

        Task CreateAsync(CreatePatientDto dto);

        Task<bool> UpdateAsync(int id, UpdatePatientDto dto);

        Task<bool> DeleteAsync(int id);

    }
}
