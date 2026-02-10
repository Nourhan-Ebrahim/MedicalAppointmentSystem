using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;
using Shared.Common;

namespace MedicalAppointmentSystem.API.Extensions
{
    public static class CoreServicesExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg => { },typeof(AssemblyReference).Assembly);
            services.AddScoped<IServiceManger, ServiceManger>();
            services.AddScoped<IAttachmentService, AttachmentService>();
            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
            return services;
        }
    }
}
