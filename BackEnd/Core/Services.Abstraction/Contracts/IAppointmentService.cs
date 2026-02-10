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
    public interface IAppointmentService
    {
        //Create or Update Appointment
        Task<ClientAppointmentDto> CreateOrUpdateAppointmentAsync( CreateAppointment createAppointment);
        //Get Appointments
       Task<IEnumerable<ClientAppointmentDto>> GetAppointmentsAsync();
        Task<List<string>> GetAvailableSlotsAsync(int doctorId, DateTime date);
        Task<IEnumerable<DoctorResultDto>> GetDoctorsByDepartments(int departmrntId);
        Task<IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync();
        Task <ClientAppointmentDto> CancelAppointment(int appointmentId);

    }
}
