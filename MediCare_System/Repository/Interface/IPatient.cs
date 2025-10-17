using MediCare_System.Models;
using MediCare_System.Models.DTO_s;

namespace MediCare_System.Repository.Interface
{
    public interface IPatient : IRepository<Patient>
    {

        Task<IEnumerable<Patient>> GetAllPaitnetsWithLoading();
        Task<IEnumerable<object>> AgeGroupsQuestion();
        Task<IEnumerable<Patient>> GetAllPatientsWithOverAllAbovAmmount();
 
    }
}
