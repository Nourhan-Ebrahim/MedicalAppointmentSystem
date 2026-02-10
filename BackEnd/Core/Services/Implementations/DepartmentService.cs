using AutoMapper;
using Domain.Contracts;
using Domain.Entities.DoctorModule;
using Domain.Exceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos.AdminModule;
using Shared.Dtos.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class DepartmentService(IUnitOfWork _unitOfWork,IMapper _mapper) : IDepartmentService
    {
        public async Task<DepartmentResultDto> AddDepartmentAsync(DepartmentCreateDto departmentCreate)
        {
          var repo=  _unitOfWork.GetRepository<Department, int>();
            var department=_mapper.Map<Department>(departmentCreate);
            await repo.AddAsync(department);
            await _unitOfWork.SaveChangesAsync();
            var departmentResultDto = _mapper.Map<DepartmentResultDto>(department);
            return departmentResultDto;

        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var departmentRepo = _unitOfWork.GetRepository<Department, int>();
            var doctorRepo = _unitOfWork.GetRepository<Doctor, int>();

            var department = await departmentRepo.GetByIdAsync(id);
            if (department == null)
                throw new DepartmentNotFoundException(id);

            var parameters = new DoctorSpecificationParameters
            {
                DepartmentId = id
            };

            var spec = new DoctorSpecification(parameters);
               var hasDoctors=  await doctorRepo.GetByIdAsync(spec);

            if (hasDoctors is not null)
                throw new Exception("Cannot delete department with assigned doctors");

            departmentRepo.Delete(department);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync()
        {
         var Departments=await   _unitOfWork.GetRepository<Department, int>().GetAllAsync();
            var departmentsDto = _mapper.Map<IEnumerable<DepartmentResultDto>>(Departments);
            return departmentsDto;
        }

        public async Task<DepartmentResultDto> UpdateDepartmentAsync(DepartmentUpdateDto departmentUpdate)
        {
            var department = await _unitOfWork.GetRepository<Department, int>().GetByIdAsync(departmentUpdate.Id);
            if (department == null)
                throw new DepartmentNotFoundException(departmentUpdate.Id);
            department.Id= departmentUpdate.Id;
            department.Name=departmentUpdate.Name;
            await _unitOfWork.GetRepository<Department, int>().UpdateAsync(department);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DepartmentResultDto>(department);


        }
    }
}
