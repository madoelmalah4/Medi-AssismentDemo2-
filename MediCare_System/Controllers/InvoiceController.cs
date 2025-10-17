using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediCare_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {

        readonly IInvoice _inv_repo;

        public InvoiceController(IInvoice inv_repo)
        {
            _inv_repo = inv_repo;
        }

        [HttpGet("getInvoiceWithPatientNames")]
        public async Task<IActionResult> getInvoiceWithPatientNames()
        {
            var res = await _inv_repo.GetinvoicesWithPatientNames();

            var finalRes = res.Select(x => new Invoice_DTO_Get
            {
                Id = x.Id,
                DateIssued = x.DateIssued,
                PatientName = x.Patient.FullName,
                TotalAmount = x.TotalAmount
            });

            return Ok(finalRes);

        }

        [HttpGet("AverageAndTotalAmount")]
        public async Task<IActionResult> AverageAndTotalAmount()
        {
            var res = await _inv_repo.CalcAverageAndTotalRevenue();
            return Ok(res);
        }

        [HttpGet("GetInvoicetTotal")]
        public async Task<IActionResult> GetInvoicetTotal()
        {
            var res = await _inv_repo.GetTop5InvoicesByTotalAmmount();

            var Finalres = res.Select(x => new Invoice_DTO_Get 
            { 
                DateIssued = x.DateIssued,
                Id = x.Id,
                PatientName = x.Patient.FullName,
                TotalAmount = x.TotalAmount
            });

            return Ok(Finalres);
        }

    }
}
