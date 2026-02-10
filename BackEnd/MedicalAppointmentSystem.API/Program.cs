
using MedicalAppointmentSystem.API.Extensions;
using System.Threading.Tasks;

namespace MedicalAppointmentSystem.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region DI Container
            var builder = WebApplication.CreateBuilder(args);

            //Infrastructure Services
            builder.Services.AddInfrastrutureService(builder.Configuration);
            // Web Api Services
            builder.Services.AddWebApiServices(builder.Configuration);
            //Core Services
            builder.Services.AddCoreServices(builder.Configuration); 
            #endregion
         
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            await app.SeedDataBaseAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAngularProject");
         app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
