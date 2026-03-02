using orm2.DataAccess;
using orm2.Entities;
using orm2.Repository.Abstract;
using orm2.Repository.Concrete;

namespace orm2
{
    public class Program
    {
        static void Start(OneToOneDbContext context)
        {
            IRepository<User> userRepository = new UserRepository(context);
            IRepository<Profile> profileRepository = new ProfileRepository(context);

            User user = new User
            {
                Email = "test@gmail.com"
            };

            userRepository.Add(user);
            userRepository.SaveChanges();

            Profile profile = new Profile
            {
                Bio = "My first profile",
                UserId = user.Id
            };

            profileRepository.Add(profile);
            profileRepository.SaveChanges();

            var users = userRepository.GetAll();

            foreach (var item in users)
            {
                Console.WriteLine(item.Email);
            }
        }

        static void Main(string[] args)
        {
            using (var context = new OneToOneDbContext())
            {
                Start(context);
            }
        }
    }
}