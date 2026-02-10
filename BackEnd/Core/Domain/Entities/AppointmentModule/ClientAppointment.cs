using Domain.Entities.DoctorModule;
using Domain.Entities.IdentityModule;
using Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Entities.AppointmentModule
{
    public class ClientAppointment:BaseEntity<int>
    {

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public string PatientId { get; set; }
        public string Time { get; set; }

    

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public DateTime Date { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public string AdditionalNotes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
