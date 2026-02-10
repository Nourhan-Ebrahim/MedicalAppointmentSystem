namespace MedicalAppointmentSystem.API.Extensions
{
    public static class WebApiServicesExtenion
    {
        public static IServiceCollection AddWebApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            var frontUrl = configuration.GetSection("URLS")["FrontUrl"];
           services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularProject", policy =>
                {
                    policy.WithOrigins(frontUrl).AllowAnyHeader().AllowAnyMethod();
                });
            });

            return services;

        }
    }
}
