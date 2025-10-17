using MediCare_System.Models;
using MediCare_System.Models.Data;
using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace MediCare_System.Repository.Implementation
{
    public class Im_Patient : Im_Repository<Patient>, IPatient
    {
        public Im_Patient(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<object>> AgeGroupsQuestion()
        {

            var Pats = await _context.patients
              .Select(x => new
              {
                  Age = DateTime.Now.Year - x.DateOfBirth.Year == 0 ? 1 : DateTime.Now.Year - x.DateOfBirth.Year
              })
              .GroupBy(x => 
              x.Age < 18 ? "under 18" : x.Age >= 18 && x.Age <= 60 ? "18-60" : "over 60" 
              )
              .Select(x => new
              {
                  Age = x.Key,
                  PateintCount = x.Count(),
                  ages = x.Select(x => new
                  {
                      age = x.Age
                  })
              })
              .ToListAsync();
            return Pats;
        }

        public async Task<IEnumerable<Patient>> GetAllPaitnetsWithLoading()
        {
            return await _context.patients.Include(x => x.invoices).ToListAsync();
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsWithOverAllAbovAmmount()
        {
            var averageInvoideTotalAmmount = await _context.invoices.AverageAsync(x => x.TotalAmount);

            return await _context.patients
                .Include(x => x.invoices)
                .Where(x => x.invoices.Sum(x => x.TotalAmount) > averageInvoideTotalAmmount)
                .ToListAsync();

        }
    }
}
