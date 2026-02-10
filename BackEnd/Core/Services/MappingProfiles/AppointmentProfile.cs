using AutoMapper;
using Domain.Entities.AppointmentModule;
using Shared.Dtos.AppointmentsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class AppointmentProfile:Profile
    {
        public AppointmentProfile()
        {
            CreateMap<CreateAppointment, ClientAppointment>().ForMember(dest=>dest.Time,options=>options.MapFrom(src=>src.Time));
; CreateMap<ClientAppointment, ClientAppointmentDto>()
                .ForMember(dest => dest.DepartmentName, options => options.MapFrom(src => src.Department.Name))
                  .ForMember(dest => dest.DoctorName, options => options.MapFrom(src => src.Doctor.FullName))
                    .ForMember(dest => dest.Status, options => options.MapFrom(src => src.Status.ToString()));
                    


        }
    }
}
