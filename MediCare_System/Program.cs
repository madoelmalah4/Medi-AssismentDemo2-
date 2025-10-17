using MediCare_System.Models.Data;
using MediCare_System.Repository;
using MediCare_System.Repository.Implementation;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(e => e.UseSqlServer(builder.Configuration.GetConnectionString("Con")));

builder.Services.AddScoped(typeof(IRepository<>), (typeof(Im_Repository<>)));

builder.Services.AddScoped<IDoctor, Im_Doctor>();
builder.Services.AddScoped<IPatient, Im_Patient>();
builder.Services.AddScoped<IAppointment, Im_Appointment>();
builder.Services.AddScoped<IInvoice, Im_Invoice>();
builder.Services.AddScoped<IDepartment, Im_Department>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
