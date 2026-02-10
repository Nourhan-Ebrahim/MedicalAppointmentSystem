using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class DepartmentNotFoundException:NotFoundException
    {
        public DepartmentNotFoundException(int id ):base($"Department With Id {id} not found")
        {
            
        }
    }
}
