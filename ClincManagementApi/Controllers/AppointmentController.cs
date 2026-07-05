using ClincManagementApi.DTOs.Appointment;
using ClincManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClincManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointment = await _appointmentService.GetAllAsync();

            return Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            await _appointmentService.CreateAsync(dto);
            return Ok("Appointment Created!!");
        }




        //hhhhh
        //?????

    }
}
