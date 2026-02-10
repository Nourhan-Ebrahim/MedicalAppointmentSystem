using Domain.Entities.AppointmentModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class AppointmentSpecification:BaseSpecifications<ClientAppointment,int>
    {
        public AppointmentSpecification(PatientAppointmentSpecificationParameters parameters) : base(a =>
            (!parameters.DoctorId.HasValue || a.DoctorId == parameters.DoctorId.Value) &&
            (string.IsNullOrEmpty(parameters.PatientId) || a.PatientId == parameters.PatientId) &&
            (!parameters.Date.HasValue || a.Date.Date == parameters.Date.Value.Date) &&
            (string.IsNullOrEmpty(parameters.Time) || a.Time == parameters.Time) &&
            (!parameters.AppointmentId.HasValue || a.Id == parameters.AppointmentId.Value) &&
          (!parameters.DepartmentId.HasValue || a.DepartmentId == parameters.DepartmentId.Value)


        )
           
        {
            AddIncludes(a => a.Doctor);
            AddIncludes(a => a.Department);

        }
    }
}
