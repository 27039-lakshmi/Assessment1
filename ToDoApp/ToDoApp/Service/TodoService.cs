using ToDoApp.Models;
using ToDoApp.Repository;
namespace ToDoApp.Service
{
    public class TodoService
    {
        private readonly TodoRepo todoRepo;
        public TodoService(TodoRepo todoRepo)
        {
            this.todoRepo = todoRepo;
        }
    }
}
