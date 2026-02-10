using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
using Shared.Dtos.AppointmentsModule;
using Shared.Dtos.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize]
    public class AdminController(IServiceManger _serviceManger) : ApiController
    {
        //GetAllDoctors
        [HttpGet]
        public async Task<ActionResult<DoctorsWithStatsDto>> GetAllAsync()
            => Ok(await _serviceManger.AdminService.GetAllAsync());
        //create
        [HttpPost]
        public async Task<ActionResult<DoctorCreateResultDto>> CreateAsync(DoctorCreateDto doctorCreate)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _serviceManger.AdminService.CreateAsync(doctorCreate);
            return Ok(created);

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _serviceManger.AdminService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DoctorResultDto>> UpdateAsync(int id, [FromForm] DoctorUpdateDto doctorUpdateDto)
        {
            if (id != doctorUpdateDto.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _serviceManger.AdminService.Update(doctorUpdateDto);
            return Ok(updated);
        }

        [HttpGet("Departments")]
        public async Task<ActionResult<IEnumerable<DepartmentResultDto>>> GetDepartments()
        {
            return Ok(await _serviceManger.AdminService.GetAllDepartmentsAsync());
        }
        //Add Department
        [HttpPost("AddDepartment")]
        public async Task<ActionResult<DepartmentResultDto>> AddDepartment(DepartmentCreateDto departmentCreate)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _serviceManger.DepartmentService.AddDepartmentAsync(departmentCreate);
            return Ok(created);
        }
        //Delete Department
        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            await _serviceManger.DepartmentService.DeleteDepartmentAsync(id);
            return NoContent();


        }
        //Update Department
        [HttpPut("UpdateDepartment/{id}")]
        public async Task<ActionResult<DepartmentResultDto>> UpdateDepartment(int id, [FromForm] DepartmentUpdateDto departmentUpdate)
        {
            if (id != departmentUpdate.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _serviceManger.DepartmentService.UpdateDepartmentAsync(departmentUpdate);
            return Ok(updated);
        }
        //Get All Appointments
        [HttpGet("Appointments")]
        public async Task<ActionResult<IEnumerable<ClientAppointmentDto>>> GetAllAppointments([FromQuery]PatientAppointmentSpecificationParameters parameters)
        {
            return Ok(await _serviceManger.AdminService.GetAllAppointmentsAsync(parameters));
        }
    }
}