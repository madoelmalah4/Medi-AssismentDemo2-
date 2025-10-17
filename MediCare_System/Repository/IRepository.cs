namespace MediCare_System.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetbyId(int id);
        Task<IEnumerable<T>> GetAll();
        Task Add(T Entity);
        void Update(T Entity);
        Task Delete(int id);
        Task Save();
    }
}
