using ClincManagementApi.DTOs.Specialization;
using ClincManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml;

namespace ClincManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecializationController : ControllerBase
    {
        private readonly ISpecializationService _specializationService;

        public SpecializationController(ISpecializationService specializationSerrvice)
        {
            _specializationService = specializationSerrvice;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _specializationService.GetAllAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSpecializationDto dto)
        {
            await _specializationService.CreateAsync(dto);

            return Ok("Created Successfully");
        }


        [HttpPut]
        public async Task<IActionResult> Update(int id, UpdatedSpecializationDto dto)
        {
            var updated = await _specializationService.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return Ok("Updated Successfully");

        }
    }
}
