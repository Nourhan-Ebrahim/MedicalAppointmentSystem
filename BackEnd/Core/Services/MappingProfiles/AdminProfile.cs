using AutoMapper;
using Domain.Entities.DoctorModule;
using Shared.Dtos.AdminModule;
using Shared.Dtos.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class AdminProfile:Profile
    {
        public AdminProfile()
        {
            CreateMap<Department, DepartmentResultDto>();
            CreateMap<DepartmentCreateDto, Department>();
            CreateMap<Doctor, DoctorCreateResultDto>();
        }
    }
}
