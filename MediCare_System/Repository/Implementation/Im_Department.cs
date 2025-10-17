using MediCare_System.Models;
using MediCare_System.Models.Data;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace MediCare_System.Repository.Implementation
{
    public class Im_Department : Im_Repository<Department>, IDepartment
    {
        public Im_Department(AppDbContext context) : base(context)
        {
        }

        public async Task<Department> GetDepWithLoading(int id)
        {
            return await _context.departments
                .Include(x => x.doctors)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<object>> RetreivedoctorCountAndAverageExperience()
        {
            return await _context.departments.Include(x => x.doctors)
                .Select(x => new
                {
                    CountDocs = x.doctors.Count(),
                    AverageExperience = x.doctors.Any() ? x.doctors.Average(x => x.ExperienceYears) : 0
                })
                .ToListAsync();
        }
    }
}
