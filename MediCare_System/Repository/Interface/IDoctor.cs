using MediCare_System.Models;

namespace MediCare_System.Repository.Interface
{
    public interface IDoctor : IRepository<Doctor>
    {

        Task<IEnumerable<Doctor>> GetDoctorsWithAppoitmentLoading();
        Task<IEnumerable<Doctor>> GetTop3RevnueMakersDoctors();
        Task<IEnumerable<object>> GroupDoctorByDepartmentAndCalculateAverageRevenue();
        Task<IEnumerable<object>> CalculateNUmberOfAppointPerDoctor(); 

    }
}
