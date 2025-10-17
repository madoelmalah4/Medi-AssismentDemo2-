using MediCare_System.Models;

namespace MediCare_System.Repository.Interface
{
    public interface IDepartment : IRepository<Department>
    {

        Task<IEnumerable<object>> RetreivedoctorCountAndAverageExperience();
        Task<Department> GetDepWithLoading(int id);
    }
}
