using MediCare_System.Models;
using MediCare_System.Models.Data;
using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace MediCare_System.Repository.Implementation
{
    public class Im_Invoice : Im_Repository<Invoice>, IInvoice
    {
        public Im_Invoice(AppDbContext context) : base(context)
        {
        }

        public async Task<object> CalcAverageAndTotalRevenue()
        {
            var revenueTotal = await _context.invoices.SumAsync(x => x.TotalAmount);
            var average = await _context.invoices.AverageAsync(x => x.TotalAmount);
            return new
            {
                average,
                revenueTotal
            };
        }

        public async Task<IEnumerable<Invoice>> GetinvoicesWithPatientNames()
        {
            return await _context.invoices.Include(x => x.Patient)
                 .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetTop5InvoicesByTotalAmmount()
        {

            return await _context.invoices.Include(x => x.Patient)
                .OrderByDescending(x => x.TotalAmount)
                .Take(5)
                .ToListAsync();
        }
    }
}
