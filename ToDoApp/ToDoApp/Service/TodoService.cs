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

        public void AddTodo(Todo item)
        {
            todoRepo.Add(item);
        }

        public void UpdateTodo(Guid taskId,Todo newTodo, out bool isSuccess)
        {
            todoRepo.Update(taskId,newTodo,out isSuccess);
        }

        public void DeleteTodo(Guid taskId, out bool isSuccess)
        {
            todoRepo.Delete(taskId, out isSuccess);
        }
        public List<Todo> GetAllTodos()
        {
            return todoRepo.GetTodos();
        }

        public List<Todo> GetUserTodos(Guid userId)
        {
            return GetAllTodos().Where(todo => todo.UserId == userId).ToList();
        }
    }
}
