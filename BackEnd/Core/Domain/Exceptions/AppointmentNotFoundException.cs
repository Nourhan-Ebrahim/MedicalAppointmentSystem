using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class AppointmentNotFoundException:NotFoundException
    {
        public AppointmentNotFoundException(int id ):base($"Appointment With {id} not found.")
        {
            
        }
    }
}
