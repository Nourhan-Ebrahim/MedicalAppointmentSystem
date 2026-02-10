using Domain.Entities.DoctorModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class DoctorSpecification : BaseSpecifications<Doctor, int>
    {
        public DoctorSpecification(DoctorSpecificationParameters parameters)
            : base(d =>
                (!parameters.DoctorId.HasValue || d.Id == parameters.DoctorId.Value) &&
                (!parameters.DepartmentId.HasValue || d.DepartmentId == parameters.DepartmentId.Value)
            && (string.IsNullOrEmpty(parameters.UserId) || d.UserId == parameters.UserId)
            )
        {
            // Include department info
            AddIncludes(d => d.Department);
        }
    }
}
