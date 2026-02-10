using Domain.Entities.AppointmentModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.DoctorModule
{
    public class Doctor:BaseEntity<int>
    {
        public string FullName { get; set; }=string.Empty;
        public string? ImageUrl { get; set; }= string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string UserId { get; set; }
        public int YearsOfExperience { get; set; }
        public DoctorStatus Status { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; } = string.Empty;
        public Department Department { get; set; }
        public int DepartmentId { get; set; }
        public ICollection<ClientAppointment> DoctorAppointments { get; set; } = new List<ClientAppointment>();
    }
}

