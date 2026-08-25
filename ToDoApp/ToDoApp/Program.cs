using ToDoApp.Repository;
using ToDoApp.Models;
using ToDoApp.Service;
using ToDoApp.View;
namespace ToDoApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            UserRepo userRepo = new();
            TodoRepo todoRepo = new();
            TodoService todoService = new TodoService(todoRepo);
            UserService userService = new UserService(userRepo);
            UserViewer userViewer = new UserViewer(todoService, userService);
            try
            {
                userViewer.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
