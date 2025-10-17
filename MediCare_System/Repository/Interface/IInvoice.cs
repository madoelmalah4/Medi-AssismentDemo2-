using MediCare_System.Models;

namespace MediCare_System.Repository.Interface
{
    public interface IInvoice : IRepository<Invoice> 
    {

        Task<IEnumerable<Invoice>> GetinvoicesWithPatientNames();
        Task<object> CalcAverageAndTotalRevenue();
        Task<IEnumerable<Invoice>> GetTop5InvoicesByTotalAmmount();

    }
}
