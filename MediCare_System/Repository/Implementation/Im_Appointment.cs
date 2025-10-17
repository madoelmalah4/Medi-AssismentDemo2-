using MediCare_System.Models;
using MediCare_System.Models.Data;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace MediCare_System.Repository.Implementation
{
    public class Im_Appointment : Im_Repository<Appointment>, IAppointment
    {
        public Im_Appointment(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<object>> GetAllDepsWitThiesCompletedAppointments()
        {

            var res = await _context.departments
                .Include(x => x.doctors)
                .ThenInclude(x => x.appointments)
                .Select(x => new
                {
                    DepName = x.Name,
                    CountOfComleted = x.doctors.Select(e => new
                    {
                        TotalAppointments = e.appointments.Where(x => x.Status == "Completed").Count()
                    })
                })
                .ToListAsync();
            return res;
        }

        public async Task<IEnumerable<object>> GetMonthleyRevnueGoupByMonthAndYear()
        {
            var res = await _context.appointments
                .GroupBy(x => new { 
                Year = x.Date.Year,
                Month = x.Date.Month
                })
                .Select(x => new 
                {
                Month = x.Key.Month,
                Year = x.Key.Year,
                TotalRevnue = x.Sum(x => x.Fee)
                })
                .ToListAsync();

            return res;

        }
    }
}
