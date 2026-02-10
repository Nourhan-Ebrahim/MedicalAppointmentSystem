using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos;
using Shared.Dtos.AppointmentsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class DoctorsController(IServiceManger _serviceManger) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResultDto>>> GetAllDoctors()
            => Ok(await _serviceManger.DoctorService.GetAllDoctorsAsync());
     
    }
}