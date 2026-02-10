using Shared;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
using Shared.Dtos.AppointmentsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IAdminService
    {
        //Get All Doctors
        Task<DoctorsWithStatsDto> GetAllAsync();
        //Create Doctor
        Task <DoctorCreateResultDto> CreateAsync(DoctorCreateDto doctorCreate);

        //Update Doctor
        Task<DoctorResultDto> Update(DoctorUpdateDto doctorUpdate);
        //Delete Doctor
        Task<bool> DeleteAsync (int id);
        //Get All Departments
        Task <IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync();
        //Get All Appoinments
        Task<IEnumerable<ClientAppointmentDto>> GetAllAppointmentsAsync(PatientAppointmentSpecificationParameters parameters);
    }
}
