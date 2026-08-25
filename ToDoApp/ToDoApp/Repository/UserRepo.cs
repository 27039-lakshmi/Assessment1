using ToDoApp.Models;
using ToDoApp.Helper;
namespace ToDoApp.Repository
{
    public class UserRepo
    {
        string filepath = "users.json";
        FileHelper fileHelper = new FileHelper();

        public void Add(User user)
        {
            var users = fileHelper.Read<User>(filepath);
            if (users != null)
            {
                users.Add(user);
                fileHelper.Write(users, filepath);
            }
        }

        public List<User>? GetAllUsers()
        {
            return fileHelper.Read<User>(filepath);
        }
    }
}
