using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
using Shared.Dtos.AppointmentsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Presentation.Controllers
{
    [Authorize]
    public class AppointmentController(IServiceManger _serviceManger) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ClientAppointmentDto> >CreateAppointment(CreateAppointment createAppointment)
        {
            if (!ModelState.IsValid) return BadRequest();
          
            try
            {
                var appointment = await _serviceManger.AppointmentService.CreateOrUpdateAppointmentAsync(createAppointment);
                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }
        [HttpGet("AllAppointments")]
        public async Task<ActionResult<IEnumerable<ClientAppointmentDto>>> GetAppointments()
        {
            return Ok(await _serviceManger.AppointmentService.GetAppointmentsAsync());
        }
        [HttpGet("DoctorsByDepartments")]
        public async Task<ActionResult<IEnumerable<DoctorResultDto>>> GetDoctorsByDepartments(int departmentId)
        {
            return Ok(await _serviceManger.AppointmentService.GetDoctorsByDepartments(departmentId));
        }
        [HttpGet("Departments")]
        public async Task<ActionResult<IEnumerable<DepartmentResultDto>>> GetDepartments()
        {
            return Ok(await _serviceManger.AppointmentService.GetAllDepartmentsAsync());
        }
        [HttpGet("AvailableSlots")]
        public async Task<ActionResult<List<string>>> GetAvailableSlots(int doctorId,DateTime date)
        {
            var slots = await _serviceManger.AppointmentService.GetAvailableSlotsAsync(doctorId, date);
            var result = slots.Select(s => new { Time = s }).ToList();

            return Ok(result);

        }
        [HttpPatch("cancel/{id}")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var result = await _serviceManger.AppointmentService.CancelAppointment(id);
            return Ok(result);
        }

    }
}
