using Models.DataRepository;

namespace Models.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationContext _context;
        public IRepository<Student>? _students;
        public IRepository<Course>? _courses;

        public UnitOfWork(ApplicationContext context)
        {
            _context = context;
        }

        public IRepository<Student> Students
        {
            get
            {
                return _students == null ?
                    _students = new Repository<Student>(_context) : 
                    _students;
            }
        }

        public IRepository<Course> Courses
        {
            get
            {
                return _courses == null ?
                    _courses = new Repository<Course>(_context) :
                    _courses;
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
