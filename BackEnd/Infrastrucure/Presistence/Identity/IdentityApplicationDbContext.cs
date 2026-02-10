using Domain.Entities.AppointmentModule;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Identity
{
    public class IdentityApplicationDbContext:IdentityDbContext<User>
    {
        public IdentityApplicationDbContext(DbContextOptions<IdentityApplicationDbContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
         
          

        }
    }
}
