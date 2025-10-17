using MediCare_System.Models;
using MediCare_System.Models.DTO_s;
using MediCare_System.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediCare_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {

        readonly IAppointment _app_repo;
        readonly IDoctor _doc_repo;

        public AppointmentController(IAppointment app_repo , IDoctor doc_repo)
        {
            _app_repo = app_repo;
            _doc_repo = doc_repo;
        }


        [HttpPost("AddNewAppoint")]
        public async Task<IActionResult> AddNewAppoint(Appointment_DTO_Get Dto)
        {

            var res = new Appointment
            {
                Date = Dto.Date,
                Fee = Dto.Fee,
                PatientId = Dto.PatientId,
                DoctorId  = Dto.DoctorId,
                Status = Dto.Status,
            };

            await _app_repo.Add(res);
            await _app_repo.Save();
            return Ok("Added");
        }

        [HttpGet("GetMonthleyRevnueGoupByMonthAndYear")]
        public async Task<IActionResult> GetMonthleyRevnueGoupByMonthAndYear()
        {

            var appoints = await _app_repo.GetMonthleyRevnueGoupByMonthAndYear();
            return Ok(appoints);
        }


        [HttpGet("CalculateNUmberOfAppointPerDoctor")]
        public async Task<IActionResult> CalculateNUmberOfAppointPerDoctor()
        {

            var res = await _doc_repo.CalculateNUmberOfAppointPerDoctor();
            return Ok(res);

        }

        [HttpGet("GetAllDepsWitThiesCompletedAppointments")]
        public async Task<IActionResult> GetAllDepsWitThiesCompletedAppointments()
        {
            var res = await _app_repo.GetAllDepsWitThiesCompletedAppointments();
            return Ok(res);
        }
    }
}
