using AutoMapper;
using Domain.Entities.DoctorModule;
using Shared.Dtos;
using Shared.Dtos.AdminModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class DoctorProfile:Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorResultDto>()
                .ForMember(dest=>dest.DepartmentName,options=>options.MapFrom(src=>src.Department.Name))
                .ForMember(dest=>dest.Status,options=>options.MapFrom(src=>src.Status.ToString()))
                .ForMember(dest=>dest.ImageUrl,options=>options.MapFrom<PictureUrlResolver>()).
                ReverseMap();
            CreateMap<DoctorCreateDto, Doctor>()
    .ForMember(dest => dest.Status,
        opt => opt.MapFrom(src => Enum.Parse<DoctorStatus>(src.Status, true)));

        }
    }
}
