using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class DoctorNotFoundException:NotFoundException
    {
        public DoctorNotFoundException(int id):base($"Doctor With Id {id} Not Found")
        {
            
        }
    }
}
