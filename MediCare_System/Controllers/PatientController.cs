using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MediCare_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {

        readonly IPatient _patient_repo;

        public PatientController(IPatient patient_repo)
        {
            _patient_repo = patient_repo;
        }


        [HttpGet("GetAllPaitnetsWithLoading")]
        public async Task<IActionResult> GetAllPaitnetsWithLoading()
        {


            var Patients = await _patient_repo.GetAllPaitnetsWithLoading();


            var FinalRes = Patients.Select(x => new 
            {
                Id = x.Id,
                DateOfBirth = x.DateOfBirth,
                Email = x.Email,
                FullName = x.FullName,
                Phone = x.Phone,
                NumberOfVisits = x.invoices.Count()
            });

            return Ok(FinalRes);
        }


        [HttpGet("AgeGroupsQuestion")]
        public async Task<IActionResult> AgeGroupsQuestion()
        {

            var res = await _patient_repo.AgeGroupsQuestion();

            return Ok(res);

        }


        [HttpGet("GetAllPatientsWithOverAllAbovAmmount")]
        public async Task<IActionResult> GetAllPatientsWithOverAllAbovAmmount()
        {
            var Pats = await _patient_repo.GetAllPatientsWithOverAllAbovAmmount();

            var FinalRes = Pats.Select(x => new Patinet_DTO_Get
            {
                Id = x.Id,
                DateOfBirth = x.DateOfBirth,
                Email = x.Email,
                FullName = x.FullName,
                Phone =x.Phone
            });

            return Ok(FinalRes);
        }
    }

}
