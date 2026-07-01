using ClincManagementApi.DTOs.Patient;
using ClincManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.JSInterop.Infrastructure;
using System.Text.Json.Serialization;

namespace ClincManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patient = await _patientService.GetAllAsync();
            return Ok(patient);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientDto dto)
        {
            await _patientService.CreateAsync(dto);
            return Ok("Patient Created Successfully" );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdatePatientDto dto)
        {
            
            var patient = await _patientService.UpdateAsync(id, dto);
            if (patient == false) return NotFound();
            return Ok(new
            {
                Message = "Patient Updated Successfully",
                Data = dto
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _patientService.DeleteAsync(id);
            if (patient == false) return NotFound();

            return Ok("Patient Deleted Successfully");
        }





    }
}
