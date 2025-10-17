using MediCare_System.Models;
using MediCare_System.Models.Data;
using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;

namespace MediCare_System.Repository.Implementation
{


    public class Im_Doctor : Im_Repository<Doctor>, IDoctor
    {
        public Im_Doctor(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<object>> CalculateNUmberOfAppointPerDoctor()
        {
            return await _context.doctors.Include(x => x.appointments)
                 .GroupBy(x => x.Name)
                 .Select(x => new 
                 {
                     Name = x.Key,
                     NumberOfAppointments = x.Select(x => new
                     {
                         NumberOfAppointments = x.appointments.Count()
                     })
                 })
                 .ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsWithAppoitmentLoading()
        {
            return await _context.doctors.Include(x => x.appointments).ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetTop3RevnueMakersDoctors()
        {
            return await _context.doctors.Include(x => x.appointments)
                .OrderByDescending(x => x.appointments.Sum(x => x.Fee))
                .Take(3)
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GroupDoctorByDepartmentAndCalculateAverageRevenue()
        {
            var Docs = await _context.doctors
                .Include(x => x.appointments)
                .Include(x => x.Department)
                .GroupBy(x => x.Department)
                .Select(x => new
                {
                    DepName = x.Key.Name,
                    Doctors = x.Select(e => new Doctor_DTO_Get
                    {
                        Id = e.Id,
                        Name = e.Name,
                        ExperienceYears = e.ExperienceYears,
                        Specialization = e.Specialization
                    }),
                    DocsCount = x.Count(),
                    AverageYearOfExperience = x.Average(s => s.ExperienceYears)
                })
                .ToListAsync();
            return Docs;
        }
    }
}
