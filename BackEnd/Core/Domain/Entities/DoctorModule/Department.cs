using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.DoctorModule
{
    public class Department:BaseEntity<int>
    {
        public string Name { get; set; }=string.Empty;
    }
}
