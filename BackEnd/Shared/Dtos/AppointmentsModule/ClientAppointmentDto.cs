using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.AppointmentsModule
{
    public record ClientAppointmentDto
    {
        public int Id { get; init; } 
        public string DoctorName { get; init; } = string.Empty;
        public string DepartmentName { get; init; } = string.Empty;
        public string PatientName { get; set; }
        public DateTime Date { get; init; }
        public string Status { get; init; }
        public string AdditionalNotes { get; init; } = string.Empty;
        public string Time { get; init; }

        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string PatientId { get; init; }
        public int DoctorId { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }


    }

}
