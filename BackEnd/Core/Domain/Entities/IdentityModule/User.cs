using Domain.Entities.AppointmentModule;
using Microsoft.AspNetCore.Identity;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.IdentityModule
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public UserType UserType { get; set; }
        // Doctor - Patient - Admin

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
