using orm2.DataAccess;
using orm2.Entities;
using orm2.Repository.Abstract;

namespace orm2.Repository.Concrete
{
    public class ProfileRepository : IRepository<Profile>
    {
        private readonly OneToOneDbContext _context;

        public ProfileRepository(OneToOneDbContext context)
        {
            _context = context;
        }

        public Profile Add(Profile obj)
        {
            _context.Profiles.Add(obj);
            return obj;
        }

        public bool Delete(Profile obj)
        {
            _context.Profiles.Remove(obj);
            return true;
        }

        public Profile? Get(int id)
        {
            return _context.Profiles.Find(id);
        }

        public Profile? Get(System.Linq.Expressions.Expression<Func<Profile, bool>> exp)
        {
            return _context.Profiles.FirstOrDefault(exp);
        }

        public IEnumerable<Profile> GetAll()
        {
            return _context.Profiles.ToList();
        }

        public IEnumerable<Profile> GetByFilter(System.Linq.Expressions.Expression<Func<Profile, bool>> exp)
        {
            return _context.Profiles.Where(exp).ToList();
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }

        public Profile Update(Profile obj)
        {
            _context.Profiles.Update(obj);
            return obj;
        }
    }
}