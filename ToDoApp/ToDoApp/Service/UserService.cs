using ToDoApp.Models;
using ToDoApp.Repository;
namespace ToDoApp.Service
{
    public class UserService
    {
        private readonly UserRepo userRepo;
        public UserService(UserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public void AddUser(User user)
        {
            userRepo.Add(user);
        }

        public bool DoesUsernameExist(string username)
        {
            var users = GetUsers();
            return users.Where(user => user.UserName == username).Any();
        }

        public bool DoesEmployeeIdExist(string employeeId)
        {
            var users = GetUsers();
            return users.Where(user => user.EmployeeID == employeeId).Any();
        }

        public List<User> GetUsers()
        {
            return userRepo.GetAllUsers();
        }

        public bool IsPasswordValid(string username, string password)
        {
            var matchedUser = GetUserByUsername(username);
            return matchedUser.Password.Equals(password);
        }

        public User GetUserByUsername(string username)
        {
            return GetUsers().FirstOrDefault(user => user.UserName == username);
        }
    }
}
