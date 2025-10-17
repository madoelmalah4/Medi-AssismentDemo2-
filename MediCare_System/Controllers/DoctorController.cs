using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace MediCare_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {

        readonly IDoctor _doc_repo;

        public DoctorController(IDoctor doc_repo)
        {
            _doc_repo = doc_repo;
        }

        [HttpGet("GetDoctorsWithAppoitmentLoading")]
        public async Task<IActionResult>GetDoctorsWithAppoitmentLoading() 
        {

            var Docs = await _doc_repo.GetDoctorsWithAppoitmentLoading();

            var FinalRes = Docs.Select(x => new
            {
                Id = x.Id,
                ExperienceYears = x.ExperienceYears,
                Name = x.Name,
                Specialization = x.Specialization,
                CountOfAppointments = x.appointments.Count()
            });

            return Ok(FinalRes);

        }

        [HttpGet("GetTop3RevnueMakersDoctors")]
        public async Task<IActionResult> GetTop3RevnueMakersDoctors()
        {

            var TopDocs = await _doc_repo.GetTop3RevnueMakersDoctors();

            var FinalRes = TopDocs.Select(x => new Doctor_DTO_Get
            {
                Id = x.Id,
                ExperienceYears = x.ExperienceYears,
                Name = x.Name,
                Specialization = x.Specialization,
            });

            return Ok(FinalRes);
        }

        [HttpGet("GroupDoctorByDepartmentAndCalculateAverageRevenue")]
        public async Task<IActionResult> GroupDoctorByDepartmentAndCalculateAverageRevenue()
        {
            var Docs = await _doc_repo.GroupDoctorByDepartmentAndCalculateAverageRevenue();

            return Ok(Docs);

        }

    }
}
