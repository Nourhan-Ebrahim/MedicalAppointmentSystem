using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IServiceManger
    {
        public IDoctorService DoctorService { get; }
        public IAdminService AdminService { get; }
        public IAuthenticationService AuthenticationService { get; }
        public IAppointmentService AppointmentService { get; }
        public IDoctorAppointmentService DoctorAppointmentService { get; }
        public IDepartmentService DepartmentService { get; }
    }
}
