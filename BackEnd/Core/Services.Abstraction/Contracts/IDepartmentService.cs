using Shared.Dtos.AdminModule;
using Shared.Dtos.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IDepartmentService
    {
        //Get All Departments
      public Task<IEnumerable<DepartmentResultDto>> GetAllDepartmentsAsync();
        //Add Department
        public Task <DepartmentResultDto> AddDepartmentAsync(DepartmentCreateDto departmentCreate);
        //Update Department
        public Task<DepartmentResultDto> UpdateDepartmentAsync(DepartmentUpdateDto departmentUpdate);
        //Delete Department
        public Task<bool> DeleteDepartmentAsync(int id);
    }
}
