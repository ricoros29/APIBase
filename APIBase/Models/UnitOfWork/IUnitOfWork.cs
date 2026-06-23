using Models.DataRepository;

namespace Models.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IRepository<Student> Students { get; }
        public IRepository<Course> Courses { get; }

        public void Save();

    }
}
