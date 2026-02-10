using AutoMapper;
using Domain.Contracts;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Services.Abstraction.Contracts;
using Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class ServiceManger(IUnitOfWork _unitOfWork,IMapper _mapper,UserManager<User> _userManager,IOptions<JwtOptions> _options,IAttachmentService _attachmentService, IHttpContextAccessor _httpContextAccessor) : IServiceManger
    {
        private readonly Lazy<IDoctorService> _doctorService = new Lazy<IDoctorService>(() => new DoctorService(_unitOfWork, _mapper));
        private readonly Lazy<IAdminService> _adminService=new Lazy<IAdminService>(()=>new AdminService(_unitOfWork, _mapper,_attachmentService,_userManager));
        private readonly Lazy<IAuthenticationService> _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(_userManager, _options));
        private readonly Lazy<IAppointmentService> _appointmentService = new Lazy<IAppointmentService>(() => new AppointmentService( _mapper,_unitOfWork,_httpContextAccessor));
        private readonly Lazy<IDoctorAppointmentService> _doctorAppointmentService = new Lazy<IDoctorAppointmentService>(() => new DoctorAppointmentService( _unitOfWork, _mapper,_userManager,_httpContextAccessor));
        private readonly Lazy<IDepartmentService> _departmentService = new Lazy<IDepartmentService>(() => new DepartmentService(_unitOfWork, _mapper));
        public IDoctorService DoctorService =>_doctorService.Value;

        public IAdminService AdminService => _adminService.Value;

        public IAuthenticationService AuthenticationService => _authenticationService.Value;

        public IAppointmentService AppointmentService => _appointmentService.Value;

        public IDoctorAppointmentService DoctorAppointmentService => _doctorAppointmentService.Value;

        public IDepartmentService DepartmentService => _departmentService.Value;
    }
}
