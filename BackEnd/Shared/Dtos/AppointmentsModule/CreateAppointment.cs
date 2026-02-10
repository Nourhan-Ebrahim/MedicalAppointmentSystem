using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.AppointmentsModule
{
    public class CreateAppointment
    {
        public string Time { get; set; } // مثلا "14:00"

        public int DoctorId { get; set; }
        public int DepartmentId { get; set; }

        public string PatientId { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? AdditionalNotes { get; set; }
    }

}
