using Domain.Entities.DoctorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class DoctorScheduleSpecification : BaseSpecifications<DoctorSchedule, int>
    {
        public DoctorScheduleSpecification(int? doctorId = null, DayOfWeek? dayOfWeek = null, TimeSpan? startTime = null, TimeSpan? endTime = null)
            : base(s =>
                (!doctorId.HasValue || s.DoctorId == doctorId.Value) &&
                (!dayOfWeek.HasValue || s.DayOfWeek == dayOfWeek.Value) &&
                (!startTime.HasValue || s.StartTime >= startTime.Value) &&
                (!endTime.HasValue || s.EndTime <= endTime.Value)
            )
        {
       
            AddIncludes(s => s.Doctor);
        }
    }

}
