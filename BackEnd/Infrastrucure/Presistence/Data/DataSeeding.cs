using Domain.Contracts;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Shared.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Presistence.Data
{
    public class DataSeeding(RoleManager<IdentityRole> _roleManager, UserManager<User> _userManager) : IDataSeeding
    {


        public async Task SeedIdentityDataAsync()
        {
            try
            {
             
                var roles = new[] { "Admin", "Doctor", "Patient" };
                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                        await _roleManager.CreateAsync(new IdentityRole(role));
                }

            
                var adminEmail = "nour@gmail.com";
                var adminUser = await _userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new User
                    {
                        FullName = "Nourhan",
                        PhoneNumber = "01029427364",
                        Email = adminEmail,
                        UserName = "Nour",
                        UserType = UserType.Admin
                    };

                    await _userManager.CreateAsync(adminUser, "P@ssw0rd");
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }

               
                var doctorEmail = "amr@gmail.com";
                var doctorUser = await _userManager.FindByEmailAsync(doctorEmail);

                if (doctorUser == null)
                {
                    doctorUser = new User
                    {
                        FullName = "AmrEbrahim",
                        PhoneNumber = "01039428364",
                        Email = doctorEmail,
                        UserName = "Amr",
                        UserType = UserType.Doctor
                    };

                    await _userManager.CreateAsync(doctorUser, "Pa$$w0rd");
                    await _userManager.AddToRoleAsync(doctorUser, "Doctor");
                }

                var patientEmail = "patient@gmail.com";
                var patientUser = await _userManager.FindByEmailAsync(patientEmail);

                if (patientUser == null)
                {
                    patientUser = new User
                    {
                        FullName = "Patient User",
                        PhoneNumber = "01011111111",
                        Email = patientEmail,
                        UserName = "patient",
                        UserType = UserType.Patient
                    };

                    await _userManager.CreateAsync(patientUser, "Pa$$w0rd");
                    await _userManager.AddToRoleAsync(patientUser, "Patient");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

    }
}
