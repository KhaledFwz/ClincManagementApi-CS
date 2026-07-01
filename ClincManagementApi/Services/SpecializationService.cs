using ClincManagementApi.Data;
using ClincManagementApi.DTOs.Specialization;
using ClincManagementApi.Models;
using ClincManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClincManagementApi.Services
{
    public class SpecializationService : ISpecializationService
    {
        private readonly ApplicationDBContext _context;

        public SpecializationService(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<SpecializationDto>> GetAllAsync()
        {
            return await _context.Specializations.Select(x => new SpecializationDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
        }

        public async Task CreateAsync(CreateSpecializationDto dto)
        {
            var specialization = new Specialization
            {
                Name = dto.Name
            };

            await _context.Specializations.AddAsync(specialization);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, UpdatedSpecializationDto dto)
        {
            var specializtion = await _context.Specializations.FirstOrDefaultAsync(x => x.Id == id);
            if (specializtion == null) return false;

            specializtion.Name = dto.Name;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
