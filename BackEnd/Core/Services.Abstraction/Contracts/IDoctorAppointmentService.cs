using Shared.Dtos.AppointmentsModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IDoctorAppointmentService
    {
        Task<IEnumerable<ClientAppointmentDto>> GetMyAppointmentsAsync();
        Task<ClientAppointmentDto> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status);
    }

}
