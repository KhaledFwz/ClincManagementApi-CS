using ClincManagementApi.DTOs.Specialization;

namespace ClincManagementApi.Services.Interfaces
{
    public interface ISpecializationService
    {
        Task<List<SpecializationDto>> GetAllAsync();

        Task CreateAsync(CreateSpecializationDto dto);

        Task<bool> UpdateAsync(int id, UpdatedSpecializationDto dto);
    }
}
