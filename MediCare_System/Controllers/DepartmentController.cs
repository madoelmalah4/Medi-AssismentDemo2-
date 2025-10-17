using MediCare_System.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediCare_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {

        readonly IDepartment _dep_repo;

        public DepartmentController(IDepartment dep_repo)
        {
            _dep_repo = dep_repo;
        }

        [HttpGet("RetreivedoctorCountAndAverageExperience")]
        public async Task<IActionResult> RetreivedoctorCountAndAverageExperience()
        {

            var res = await _dep_repo.RetreivedoctorCountAndAverageExperience();

            return Ok(res);
        }


        [HttpDelete("DeleteDepIfThereIsNoDocs/{id}")]
        public async Task<IActionResult> DeleteDepIfThereIsNoDocs(int id)
        {

            var dep = await _dep_repo.GetDepWithLoading(id);

            if (dep == null)
                return BadRequest();

            if (dep.doctors.Any())
                return BadRequest("Cannot Delete This Dep");

            await _dep_repo.Delete(id);
            await _dep_repo.Save();
            return Ok("Deleted");
        }
    }
}
