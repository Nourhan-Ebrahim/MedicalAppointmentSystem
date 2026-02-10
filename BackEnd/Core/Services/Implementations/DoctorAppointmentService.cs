using AutoMapper;
using Domain.Contracts;
using Domain.Entities.AppointmentModule;
using Domain.Entities.DoctorModule;
using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos.AppointmentsModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class DoctorAppointmentService(IUnitOfWork _unitOfWork,IMapper _mapper,UserManager<User> _userManager, IHttpContextAccessor _httpContextAccessor) : IDoctorAppointmentService
    {
        public async Task<IEnumerable<ClientAppointmentDto>> GetMyAppointmentsAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                throw new Exception("User not authenticated");

            
            var doctorSpec = new DoctorSpecification(new DoctorSpecificationParameters { UserId = userId });
            var doctor = (await _unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorSpec));

            if (doctor == null)
                throw new Exception("This user is not registered as a doctor");

         
            var parameters = new PatientAppointmentSpecificationParameters
            {
                DoctorId = doctor.Id
            };
            var spec = new AppointmentSpecification(parameters);

            var repo = _unitOfWork.GetRepository<ClientAppointment, int>();
            var appointments = await repo.GetAllAsync(spec);

            var patientIds = appointments.Select(a => a.PatientId).ToList();
            var patients = await _userManager.Users
                .Where(u => patientIds.Contains(u.Id))
                .ToListAsync();

            var appointmentsDto = appointments.Select(a =>
            {
                var patient = patients.FirstOrDefault(p => p.Id == a.PatientId);
                return new ClientAppointmentDto
                {
                    Id = a.Id,
                    DoctorName = a.Doctor?.FullName ?? "Unknown",
                    DepartmentName = a.Department?.Name ?? "Unknown",
                    PatientName = patient?.FullName ?? patient?.UserName ?? "Unknown",
                    Date = a.Date,
                    Time = a.Time,
                    Status = a.Status.ToString(),
                    AdditionalNotes = a.AdditionalNotes
                };
            }).ToList();

            return appointmentsDto;
        }




        public async Task<ClientAppointmentDto> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status)
        {
          var repo=  _unitOfWork.GetRepository<ClientAppointment, int>();
            var parameters = new PatientAppointmentSpecificationParameters()
            {
                AppointmentId = appointmentId
            };
            var spec = new AppointmentSpecification(parameters);
        var appoinment= await repo.GetByIdAsync(spec);
            if (appoinment == null)
                throw new AppointmentNotFoundException(appointmentId);
            appoinment.Status= status;
          await  repo.UpdateAsync(appoinment);
         await   _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ClientAppointmentDto>(appoinment);
        }
    }
}
