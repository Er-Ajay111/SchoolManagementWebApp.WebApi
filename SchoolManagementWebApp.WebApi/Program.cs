
using Microsoft.EntityFrameworkCore;
using SchoolManagementWebApp.BL.Student.Implementation;
using SchoolManagementWebApp.BL.Student.IServices;
using SchoolManagementWebApp.BL.Utility.Student;
using SchoolManagementWebApp.DB.Data;

namespace SchoolManagementWebApp.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"),
                    x=>x.MigrationsAssembly("SchoolManagementWebApp.WebApi"));
            });
            builder.Services.AddAutoMapper(typeof(StudentMappingProfile));
            builder.Services.AddScoped<IStudentService,StudentService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");    

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
