using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.AdminModule
{
    public class DoctorsWithStatsDto
    {
        public int TotalDoctors { get; set; }
        public int AppointmentsToday { get; set; }
        public int TotalPatients{ get; set; }
        public int TotalDepartments{ get; set; }
        public IEnumerable<DoctorResultDto> Doctors { get; set; }
    }

}
