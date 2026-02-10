using AutoMapper;
using Domain.Entities.DoctorModule;
using Microsoft.Extensions.Configuration;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class PictureUrlResolver(IConfiguration configuration) : IValueResolver<Doctor, DoctorResultDto, string>
    {
        public string Resolve(Doctor source, DoctorResultDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.ImageUrl)) return string.Empty;
            return $"{configuration.GetSection("URLS")["BaseUrl"]}{source.ImageUrl}";
        }
    }
}
