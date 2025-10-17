using MediCare_System.Models;

namespace MediCare_System.Repository.Interface
{
    public interface IAppointment : IRepository<Appointment>
    {

        Task<IEnumerable<object>> GetMonthleyRevnueGoupByMonthAndYear();
        Task<IEnumerable<object>> GetAllDepsWitThiesCompletedAppointments();
    }
}
