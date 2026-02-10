using AutoMapper;
using Domain.Contracts;
using Domain.Entities.DoctorModule;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class DoctorService(IUnitOfWork _unitOfWork,IMapper _mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorResultDto>> GetAllDoctorsAsync()
        {
            var parameters = new DoctorSpecificationParameters();
            var specifiactions = new DoctorSpecification(parameters);
         var doctors= await  _unitOfWork.GetRepository<Doctor, int>().GetAllAsync(specifiactions);
            var doctorsDTo=_mapper.Map<IEnumerable<DoctorResultDto>>(doctors);
            return doctorsDTo;

        }
    }
}
