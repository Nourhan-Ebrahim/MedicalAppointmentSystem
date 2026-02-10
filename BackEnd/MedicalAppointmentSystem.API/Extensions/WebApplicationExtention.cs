using Domain.Entities.AppointmentModule;
using Domain.Entities.DoctorModule;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Identity;
using Shared.Enums;

namespace MedicalAppointmentSystem.API.Extensions
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication> SeedDataBaseAsync(this WebApplication webApplication)
        {
            using var scope = webApplication.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var identityDb = scope.ServiceProvider.GetRequiredService<IdentityApplicationDbContext>(); 
            var allDoctors = db.Doctors.ToList();
           
            if (!db.Departments.Any())
            {
                var cardiology = new Department { Name = "Cardiology" };
                var pediatrics = new Department { Name = "Pediatrics" };
                var orthopedics = new Department { Name = "Orthopedics" };
                var dermatology = new Department { Name = "Dermatology" };
                var neurology = new Department { Name = "Neurology" };

                db.Departments.AddRange(cardiology, pediatrics, orthopedics, dermatology, neurology);
                await db.SaveChangesAsync();
            }

        
            if (!db.Doctors.Any())
            {
                var cardiology = db.Departments.First(d => d.Name == "Cardiology");
                var pediatrics = db.Departments.First(d => d.Name == "Pediatrics");
                var orthopedics = db.Departments.First(d => d.Name == "Orthopedics");
                var dermatology = db.Departments.First(d => d.Name == "Dermatology");
                var neurology = db.Departments.First(d => d.Name == "Neurology");

                var doctors = new List<Doctor>
    {
        new Doctor
        {
            FullName="Dr. Ahmed Hassan",
            Department=cardiology,
            YearsOfExperience=15,
            Status=DoctorStatus.Available,
            Price=400,
            Location="Cairo",
            ImageUrl="images/doctors/staff-1.jpg",
            Bio="Expert in Cardiology with over 15 years of experience."
        },
        new Doctor
        {
            FullName="Dr.El-Sayed Ahmed",
            Department=cardiology,
            YearsOfExperience=12,
            Status=DoctorStatus.Busy,
            Price=420,
            Location="Cairo",
            ImageUrl="images/doctors/staff-2.jpg",
            Bio="Specializes in heart diseases and patient care."
        },
        new Doctor
        {
            FullName="Dr.Mona Samir",
            Department=cardiology,
            YearsOfExperience=17,
            Status=DoctorStatus.Available,
            Price=430,
            Location="Cairo",
            ImageUrl="images/doctors/staff-3.jpg",
            Bio="Experienced cardiologist with advanced treatment techniques."
        },
        new Doctor
        {
            FullName="Dr. Dina Hossam",
            Department=cardiology,
            YearsOfExperience=14,
            Status=DoctorStatus.OnLeave,
            Price=440,
            Location="Cairo",
            ImageUrl="images/doctors/staff-4.jpg",
            Bio="Focused on preventive cardiology and patient wellness."
        },

        new Doctor
        {
            FullName="Dr. Hossam Mahmoud",
            Department=pediatrics,
            YearsOfExperience=10,
            Status=DoctorStatus.Busy,
            Price=300,
            Location="Giza",
            ImageUrl="images/doctors/staff-5.jpg",
            Bio="Pediatrician passionate about child healthcare."
        },
        new Doctor
        {
            FullName="Dr. Dina Khalil",
            Department=pediatrics,
            YearsOfExperience=9,
            Status=DoctorStatus.Available,
            Price=310,
            Location="Giza",
            ImageUrl="images/doctors/staff-6.jpg",
            Bio="Specialist in child growth and nutrition."
        },
        new Doctor
        {
            FullName="Dr. Yousef Hamdy",
            Department=pediatrics,
            YearsOfExperience=13,
            Status=DoctorStatus.Available,
            Price=320,
            Location="Giza",
            ImageUrl="images/doctors/staff-7.jpg",
            Bio="Experienced in pediatric emergencies and vaccinations."
        },
        new Doctor
        {
            FullName="Dr. Nabil Rashad",
            Department=pediatrics,
            YearsOfExperience=11,
            Status=DoctorStatus.OnLeave,
            Price=330,
            Location="Giza",
            ImageUrl="images/doctors/staff-8.jpg",
            Bio="Focus on child developmental disorders."
        },

        new Doctor
        {
            FullName="Dr. Omar Abdelrahman",
            Department=orthopedics,
            YearsOfExperience=18,
            Status=DoctorStatus.Available,
            Price=450,
            Location="Alexandria",
            ImageUrl="images/doctors/staff-9.jpg",
            Bio="Orthopedic surgeon specialized in sports injuries."
        },
        new Doctor
        {
            FullName="Dr. Hanan Mostafa",
            Department=orthopedics,
            YearsOfExperience=14,
            Status=DoctorStatus.Busy,
            Price=460,
            Location="Alexandria",
            ImageUrl="images/doctors/staff-10.jpg",
            Bio="Expert in joint replacement and orthopedic care."
        },

        new Doctor
        {
            FullName="Dr. Mahmoud Fathy",
            Department=orthopedics,
            YearsOfExperience=19,
            Status=DoctorStatus.Available,
            Price=470,
            Location="Alexandria",
            ImageUrl="images/doctors/staff-11.jpg",
            Bio="Specialist in spinal surgeries and orthopedic rehabilitation."
        },
        new Doctor
        {
            FullName="Dr. Hamdy Yassin",
            Department=orthopedics,
            YearsOfExperience=15,
            Status=DoctorStatus.OnLeave,
            Price=480,
            Location="Alexandria",
            ImageUrl="images/doctors/staff-12.jpg",
            Bio="Focused on pediatric orthopedics and corrective surgeries."
        },

        new Doctor
        {
            FullName="Dr. Nada Fouad",
            Department=dermatology,
            YearsOfExperience=8,
            Status=DoctorStatus.Busy,
            Price=350,
            Location="Mansoura",
            ImageUrl="images/doctors/staff-13.jpg",
            Bio="Dermatologist specializing in skin care and acne treatment."
        },
        new Doctor
        {
            FullName="Dr. Farah Adel",
            Department=dermatology,
            YearsOfExperience=11,
            Status=DoctorStatus.Available,
            Price=370,
            Location="Mansoura",
            ImageUrl="images/doctors/staff-14.jpg",
            Bio="Expert in cosmetic dermatology and laser treatments."
        },
        new Doctor
        {
            FullName="Dr. Mohamed Galal",
            Department=dermatology,
            YearsOfExperience=10,
            Status=DoctorStatus.Available,
            Price=360,
            Location="Mansoura",
            ImageUrl="images/doctors/staff-15.jpg",
            Bio="Specializes in pediatric dermatology and skin allergies."
        },
        new Doctor
        {
            FullName="Dr. shimaa Samy",
            Department=dermatology,
            YearsOfExperience=12,
            Status=DoctorStatus.OnLeave,
            Price=380,
            Location="Mansoura",
            ImageUrl="images/doctors/staff-16.jpg",
            Bio="Focused on chronic skin conditions and treatment plans."
        },

        new Doctor
        {
            FullName="Dr. Rawan Youssef",
            Department=neurology,
            YearsOfExperience=20,
            Status=DoctorStatus.Available,
            Price=500,
            Location="Tanta",
            ImageUrl="images/doctors/staff-17.jpg",
            Bio="Neurologist specialized in brain and nervous system disorders."
        },
        new Doctor
        {
            FullName="Dr. Rania Nabil",
            Department=neurology,
            YearsOfExperience=16,
            Status=DoctorStatus.Busy,
            Price=520,
            Location="Tanta",
            ImageUrl="images/doctors/staff-18.jpg",
            Bio="Expert in neurological rehabilitation and patient care."
        },
        new Doctor
        {
            FullName="Dr. Walid Farouk",
            Department=neurology,
            YearsOfExperience=22,
            Status=DoctorStatus.Available,
            Price=550,
            Location="Tanta",
            ImageUrl="images/doctors/staff-19.jpg",
            Bio="Specialist in neurodegenerative diseases and stroke management."
        },
        new Doctor
        {
            FullName="Dr. Ahmed Fadel",
            Department=neurology,
            YearsOfExperience=18,
            Status=DoctorStatus.OnLeave,
            Price=540,
            Location="Tanta",
            ImageUrl="images/doctors/staff-20.jpg",
            Bio="Focused on pediatric neurology and epilepsy treatment."
        },
    };

                db.Doctors.AddRange(doctors);
                await db.SaveChangesAsync();
            }


         
            if (!db.DoctorSchedules.Any())
            {
                var schedules = new List<DoctorSchedule>();

                foreach (var doctor in allDoctors)
                {
                    schedules.Add(new DoctorSchedule
                    {
                        DoctorId = doctor.Id, 
                        DayOfWeek = DayOfWeek.Monday,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(12, 0, 0),
                        SlotDurationInMinutes = 30
                    });
                    schedules.Add(new DoctorSchedule
                    {
                        DoctorId = doctor.Id,
                        DayOfWeek = DayOfWeek.Wednesday,
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0),
                        SlotDurationInMinutes = 30
                    });
                    schedules.Add(new DoctorSchedule
                    {
                        DoctorId = doctor.Id,
                        DayOfWeek = DayOfWeek.Friday,
                        StartTime = new TimeSpan(10, 0, 0),
                        EndTime = new TimeSpan(13, 0, 0),
                        SlotDurationInMinutes = 30
                    });
                }

                db.DoctorSchedules.AddRange(schedules);
                await db.SaveChangesAsync();


            }
           

          

            await db.SaveChangesAsync();


            return webApplication;
        }
         
        
    }
}
