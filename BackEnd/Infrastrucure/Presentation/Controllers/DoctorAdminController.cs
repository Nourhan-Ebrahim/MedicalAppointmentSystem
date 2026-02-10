using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.AppointmentsModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorAdminController(IServiceManger  _serviceManger):ApiController
    {
        [HttpGet("MyAppointments")]
        public async Task<ActionResult<IEnumerable<ClientAppointmentDto>>> GetMyAppointments()
        {
                       var appointments = await _serviceManger.DoctorAppointmentService.GetMyAppointmentsAsync();
            return Ok(appointments);
        }
        [HttpPut]
        public async Task<ActionResult<ClientAppointmentDto>> UpdateAppointmentStatus(int appointmentId, string status)
        {
            try
            {
               
                if (!Enum.TryParse<AppointmentStatus>(status, true, out var statusEnum))
                    return BadRequest(new { message = "Invalid status value" });

                var updatedAppointment = await _serviceManger.DoctorAppointmentService
                    .UpdateAppointmentStatusAsync(appointmentId, statusEnum);

                return Ok(updatedAppointment);
            }

            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
