
using MediCare_System.Models.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace MediCare_System.Repository
{
    public class Im_Repository<T> : IRepository<T> where T : class
    {

        protected AppDbContext _context;
        readonly DbSet<T> _Set;

        public Im_Repository(AppDbContext context)
        {
            _context = context;
            _Set = _context.Set<T>();
        }

        public async Task Add(T Entity)
        {
            await _Set.AddAsync(Entity);
        }

        public async Task Delete(int id)
        {
            var res = await GetbyId(id);
            _Set.Remove(res);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _Set.ToListAsync();
        }

        public async Task<T> GetbyId(int id)
        {
            return await _Set.FindAsync(id);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(T Entity)
        {
            _Set.Update(Entity);
        }
    }
}
