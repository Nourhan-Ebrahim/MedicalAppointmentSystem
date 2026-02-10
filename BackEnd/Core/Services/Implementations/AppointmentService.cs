using AutoMapper;
using Domain.Contracts;
using Domain.Entities.AppointmentModule;
using Domain.Entities.DoctorModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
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
    public class AppointmentService(IMapper _mapper,IUnitOfWork _unitOfWork, IHttpContextAccessor _httpContextAccessor
       ) : IAppointmentService
    {





        public async Task<IEnumerable<DoctorResultDto>> GetDoctorsByDepartments(int departmrntId)
        {
            //1] DoctorsByDepartmentSpecification to check if the doctor exists in the department
            var parameters = new DoctorSpecificationParameters()
            {
                DepartmentId = departmrntId
            };
            var specification =new DoctorSpecification(parameters);
            var doctors = await _unitOfWork.GetRepository<Doctor, int>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<DoctorResultDto>>(doctors);
        }
        public async Task<IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync()
        {
            var departments = await _unitOfWork.GetRepository<Department, int>().GetAllAsync();
            var departmentsDto = _mapper.Map<IEnumerable<DepartmentResultDto>>(departments);
            return departmentsDto;
        }

       


        public async Task<IEnumerable<ClientAppointmentDto>> GetAppointmentsAsync()
        {
            var patientId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(patientId))
                throw new Exception("Patient not authenticated");

            var parameters = new PatientAppointmentSpecificationParameters
            {
                PatientId = patientId
            };

            var spec = new AppointmentSpecification(parameters);


            var repo =  _unitOfWork.GetRepository<ClientAppointment, int>();
            var appointments = await repo.GetAllAsync(spec);
            return  _mapper.Map<IEnumerable<ClientAppointmentDto>>(appointments);

        }
        public async Task<ClientAppointmentDto> CreateOrUpdateAppointmentAsync(CreateAppointment createAppointment)
        {
         
            var patientId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(patientId))
                throw new Exception("Patient not authenticated");

            createAppointment.PatientId = patientId;

            var repo = _unitOfWork.GetRepository<ClientAppointment, int>();
            var parmeters= new PatientAppointmentSpecificationParameters
            {
                DoctorId = createAppointment.DoctorId,
                PatientId = patientId,
                Date = createAppointment.Date
            };
            var spec = new AppointmentSpecification(parmeters);
            var existingAppointments = await repo.GetAllAsync(spec);

            if (existingAppointments.Any())
            {
                throw new Exception("You already have an appointment with this doctor on this date.");
            }


            var timeConflictParams = new PatientAppointmentSpecificationParameters
            {
                DoctorId = createAppointment.DoctorId,
                Date = createAppointment.Date,
                Time = createAppointment.Time
            };
            var timeConflictSpec = new AppointmentSpecification(timeConflictParams);

            var appointmentsAtSameDay = await repo.GetAllAsync(timeConflictSpec);

            if (appointmentsAtSameDay.Any(a => a.Time == createAppointment.Time))
            {
                throw new Exception("This time slot is already booked by another patient. Please choose another time.");
            }

           
            var appointment = _mapper.Map<ClientAppointment>(createAppointment);
            await repo.AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            var parametersApp = new PatientAppointmentSpecificationParameters
            {
                AppointmentId = appointment.Id
            };

            var specifaction = new AppointmentSpecification(parametersApp);
            var appointmentWithDetails = await repo.GetByIdAsync(specifaction);

            var dto = _mapper.Map<ClientAppointmentDto>(appointmentWithDetails);
            return dto with
            {
                Success = true,
                Message = "Appointment created successfully."
            };
        }

      
        public async Task<List<string>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            var day = date.DayOfWeek;

            var spec = new DoctorScheduleSpecification(doctorId: doctorId, dayOfWeek: date.DayOfWeek);

            var schedules = await _unitOfWork.GetRepository<DoctorSchedule, int>().GetAllAsync(spec);

            if (!schedules.Any())
                return new List<string>();


            var parameters = new PatientAppointmentSpecificationParameters
            {
                DoctorId = doctorId,
                Date = date
            };

            var appointments = await _unitOfWork.GetRepository<ClientAppointment, int>()
                .GetAllAsync(new AppointmentSpecification(parameters));


            var bookedSlots = appointments.Select(a => a.Time).ToList(); 

            var allSlots = new List<string>();
            foreach (var schedule in schedules)
            {
                var current = schedule.StartTime;
                while (current + TimeSpan.FromMinutes(schedule.SlotDurationInMinutes) <= schedule.EndTime)
                {
                   
                    var slot = DateTime.Today.Add(current).ToString("h:mm tt"); // h:mm tt => 2:00 PM

                    allSlots.Add(slot);
                    current = current.Add(TimeSpan.FromMinutes(schedule.SlotDurationInMinutes));
                }
            }

            
            var availableSlots = allSlots.Where(s => !bookedSlots.Contains(s)).ToList();

            return availableSlots;
        }

        public async Task<ClientAppointmentDto> CancelAppointment(int appointmentId)
        {
            var repo = _unitOfWork.GetRepository<ClientAppointment, int>();
            var parameters = new PatientAppointmentSpecificationParameters
            {
                AppointmentId = appointmentId
            };

            var spec = new AppointmentSpecification(parameters);
            var appointment = await repo.GetByIdAsync(spec);
            if (appointment == null)
                throw new AppointmentNotFoundException(appointmentId);
            if (appointment.Status == AppointmentStatus.Cancelled)
                throw new Exception("Appointment already cancelled");
            appointment.Status = AppointmentStatus.Cancelled;
            appointment.UpdatedAt = DateTime.UtcNow;
         await   repo.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<ClientAppointmentDto>(appointment);

            return dto with
            {
                Success = true,
                Message = "Appointment cancelled successfully"
            };
        }
    }




}

