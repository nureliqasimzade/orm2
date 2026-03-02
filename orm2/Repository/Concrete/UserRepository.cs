using orm2.DataAccess;
using orm2.Entities;
using orm2.Repository.Abstract;

namespace orm2.Repository.Concrete
{
    public class UserRepository : IRepository<User>
    {
        private readonly OneToOneDbContext _context;

        public UserRepository(OneToOneDbContext context)
        {
            _context = context;
        }

        public User Add(User obj)
        {
            _context.Users.Add(obj);
            return obj;
        }

        public bool Delete(User obj)
        {
            _context.Users.Remove(obj);
            return true;
        }

        public User? Get(int id)
        {
            return _context.Users.Find(id);
        }

        public User? Get(System.Linq.Expressions.Expression<Func<User, bool>> exp)
        {
            return _context.Users.FirstOrDefault(exp);
        }

        public IEnumerable<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public IEnumerable<User> GetByFilter(System.Linq.Expressions.Expression<Func<User, bool>> exp)
        {
            return _context.Users.Where(exp).ToList();
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }

        public User Update(User obj)
        {
            _context.Users.Update(obj);
            return obj;
        }
    }
}