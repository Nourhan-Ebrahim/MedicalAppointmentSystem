using AutoMapper;
using Domain.Contracts;
using Domain.Entities.AppointmentModule;
using Domain.Entities.DoctorModule;
using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
using Shared.Dtos.AppointmentsModule;
using Shared.Enums;
using System;
using System.Collections.Generic;


namespace Services.Implementations
{
    public class AdminService(IUnitOfWork _unitOfWork,IMapper _mapper, IAttachmentService _attachmentService, UserManager<User> _userManager) 
        : IAdminService
    {
        public async Task<DoctorCreateResultDto> CreateAsync([FromForm] DoctorCreateDto doctorCreate)
        {
            try
            {
            
                var email = $"{doctorCreate.FullName.Replace(" ", "").ToLower()}{Guid.NewGuid().ToString()[..4]}@medicare.com";
                var password = $"Doc@{Guid.NewGuid().ToString()[..6]}";

                var user = new User
                {
                    FullName = doctorCreate.FullName,
                    Email = email,
                    UserName = email,
                    UserType = UserType.Doctor
                };

                var result = await _userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new Exception(result.Errors.First().Description);

                await _userManager.AddToRoleAsync(user, "Doctor");

            
                var doctor = _mapper.Map<Doctor>(doctorCreate);
                doctor.UserId = user.Id;

                if (doctorCreate.ImageFile is not null)
                    doctor.ImageUrl = _attachmentService.UploadFile(
                        doctorCreate.ImageFile,
                        "images/doctors"
                    );

                var doctorRepo = _unitOfWork.GetRepository<Doctor, int>();
                await doctorRepo.AddAsync(doctor);
                await _unitOfWork.SaveChangesAsync();

                var scheduleRepo = _unitOfWork.GetRepository<DoctorSchedule, int>();
                var defaultDays = new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday };
                var defaultSchedules = new List<DoctorSchedule>();

                foreach (var day in defaultDays)
                {
                    defaultSchedules.Add(new DoctorSchedule
                    {
                        DoctorId = doctor.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0),
                        SlotDurationInMinutes = 30
                    });
                }

                foreach (var schedule in defaultSchedules)
                {
                    await scheduleRepo.AddAsync(schedule);
                }

                await _unitOfWork.SaveChangesAsync();


                var dto = _mapper.Map<DoctorCreateResultDto>(doctor);
                dto.Email = email;
                dto.TempPassword= password;

                return dto;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw; 
            }
        }




        public async Task<bool> DeleteAsync(int id)
        {
        var doctor=await _unitOfWork.GetRepository<Doctor,int>().GetByIdAsync(id);
            if (doctor ==null) throw new  DoctorNotFoundException(id);
            _unitOfWork.GetRepository<Doctor, int>().Delete(doctor);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ClientAppointmentDto>> GetAllAppointmentsAsync( PatientAppointmentSpecificationParameters parameters)
        {
                        var spec = new AppointmentSpecification(parameters);

            var repository =  _unitOfWork.GetRepository<ClientAppointment, int>();
            var appointments = await repository.GetAllAsync(spec);
            var patientIds = appointments.Select(a => a.PatientId).Distinct().ToList();
            var patients = await _userManager.Users
                .Where(u => patientIds.Contains(u.Id))
                .ToListAsync();
       
            var appointmentsDto = appointments.Select(a =>
            {
                var patientName = patients.FirstOrDefault(p => p.Id == a.PatientId)?.FullName ?? "Unknown";
                return new ClientAppointmentDto
                {
                    Id = a.Id,
                    DoctorName = a.Doctor.FullName,
                    DepartmentName = a.Department.Name,
                    PatientName = patientName,
                    Date = a.Date,
                    Time = a.Time,
                    Status = a.Status.ToString(),
                    AdditionalNotes = a.AdditionalNotes,
                    PatientId=a.PatientId
                    
                    

                };
            });
            return (appointmentsDto);
        }

        public async Task<DoctorsWithStatsDto> GetAllAsync()
        {
            var arguments = new DoctorSpecificationParameters();

            var specifications = new DoctorSpecification(arguments);
            var doctors = await _unitOfWork.GetRepository<Doctor, int>().GetAllAsync(specifications);
            var doctorsDto = _mapper.Map<IEnumerable<DoctorResultDto>>(doctors);

          
            var totalDoctors = doctorsDto.Count();
            var appoinments =await _unitOfWork.GetRepository<ClientAppointment, int>().GetAllAsync();
             var  TotalPatients=appoinments.Count();
            var departments=await _unitOfWork.GetRepository<Department, int>().GetAllAsync();
            var TotalDepartments=departments.Count();

            var parameters = new PatientAppointmentSpecificationParameters
            {
                Date = DateTime.Today 
            };

            var spec = new AppointmentSpecification(parameters);

            var appointmentsToday = await _unitOfWork
                .GetRepository<ClientAppointment, int>()
                .GetAllAsync(spec);


            return new DoctorsWithStatsDto
            {
                TotalDoctors = totalDoctors,
              
                AppointmentsToday = appointmentsToday.Count(),
                Doctors = doctorsDto,
                TotalPatients=TotalPatients,
                TotalDepartments= TotalDepartments
            };
        }


        public async Task<IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync()
        {
            var departments= await _unitOfWork.GetRepository<Department,int>().GetAllAsync();
            var departmentsDto=_mapper.Map<IEnumerable<DepartmentResultDto>>(departments);
            return departmentsDto;
        }

        public async Task<DoctorResultDto> Update(DoctorUpdateDto doctorUpdate)
        {
            var doctor = await _unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorUpdate.Id);
            if (doctor == null) throw new DoctorNotFoundException(doctorUpdate.Id);
            doctor.FullName = doctorUpdate.FullName;
            doctor.Bio = doctorUpdate.Bio;

            doctor.YearsOfExperience = doctorUpdate.YearsOfExperience;
            doctor.Price = doctorUpdate.Price;
            doctor.Location = doctorUpdate.Location;
            doctor.DepartmentId = doctorUpdate.DepartmentId;
            if (doctorUpdate.ImageFile != null)
            {
                var imageName = _attachmentService.UploadFile(doctorUpdate.ImageFile, "images/doctors");
                doctor.ImageUrl = imageName;  
            }
            await _unitOfWork.GetRepository<Doctor, int>().UpdateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DoctorResultDto>(doctor);


        }
    }
}
