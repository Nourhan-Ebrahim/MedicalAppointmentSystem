using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class PatientAppointmentSpecificationParameters
    {
        public int? DoctorId { get; set; }
        public DateTime? Date { get; set; }
        public string? Time { get; set; }
        public string? PatientId { get; set; }
        public int? AppointmentId { get; set; }
        public int ? DepartmentId { get; set; }

    }
}
