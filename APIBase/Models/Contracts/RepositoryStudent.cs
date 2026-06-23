using Models.Contracts;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.DataRepository;

namespace APIBase.Models.Contracts
{
    public class RepositoryStudent : Repository<Student>, IRepositoryStudent, IDisposable
    {
        readonly ApplicationContext _context;

        public RepositoryStudent(ApplicationContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddAsync(Student entity)
        {
            _context.Students.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Student?> GetAsync(int id) => await _context.Students.FindAsync(id);

        public async Task UpdateAsync(Student entityToUpdate, Student entity)
        {
            entityToUpdate.FirstName = entity.FirstName;
            entityToUpdate.LastName = entity.LastName;
            entityToUpdate.Address = entity.Address;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync<Student>();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
