using System.Net.Http.Headers;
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
            if (users == null)
            {
                return false;
            }
            return users.Where(user => user.UserName == username).Any();
        }

        public bool DoesEmployeeIdExist(string employeeId)
        {
            var users = GetUsers();
            if (users == null)
            {
                return false;
            }
            return users.Where(user => user.EmployeeID == employeeId).Any();
        }

        public List<User> GetUsers()
        {
            return userRepo.GetAllUsers() ?? new List<User>();
        }

        public bool IsPasswordValid(string username, string password)
        {
            var matchedUser = GetUserByUsername(username);
            if (matchedUser == null)
            {
                return false;
            }
            return matchedUser.Password.Equals(password);
        }

        public User? GetUserByUsername(string username)
        {
            return GetUsers().FirstOrDefault(user => user.UserName == username);
        }
    }
}
