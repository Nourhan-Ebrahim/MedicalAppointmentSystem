using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class DoctorSpecificationParameters
    {
        public int ? DoctorId { get; set; }
        public int? DepartmentId { get; set; }
  
        public DateTime? Date { get; set; }
        public string? UserId { get; set; }


    }
}
