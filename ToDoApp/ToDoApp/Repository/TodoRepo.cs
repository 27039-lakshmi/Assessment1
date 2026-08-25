using ToDoApp.Models;
using ToDoApp.Helper;
namespace ToDoApp.Repository
{
    public class TodoRepo
    {
        string filepath = "todos.json";
        FileHelper fileHelper = new FileHelper();

        public void Add(Todo item)
        {
            var todoList = GetTodos();
            if (todoList != null)
            {
                todoList.Add(item);
                fileHelper.Write(todoList, filepath);
            }
        }

        public void Update(Guid taskId,Todo newTodo, out bool isSuccess)
        {
            var todoList = GetTodos();
            if (todoList != null)
            {
                var matchedTodo = todoList.FirstOrDefault(item => item.TaskId == taskId);
                if (matchedTodo != null)
                {
                    matchedTodo.Heading = newTodo.Heading;
                    matchedTodo.Description = newTodo.Description;
                    matchedTodo.Status = newTodo.Status;
                    matchedTodo.Recurrence = newTodo.Recurrence;
                    matchedTodo.TargetDate = newTodo.TargetDate;
                    fileHelper.Write(todoList, filepath);
                    isSuccess = true;
                }
                else
                {
                    isSuccess = false;
                }
            }
            else
            {
                isSuccess = false;
            }
        }

        public void Delete(Guid taskId,out bool isSuccess)
        {
            var todoList = GetTodos();
            if (todoList == null)
            {
                isSuccess = false;
                return; 
            }
            var matchedTodo = todoList.FirstOrDefault(item => item.TaskId == taskId);
            if (matchedTodo != null)
            {
                todoList.Remove(matchedTodo);
                fileHelper.Write(todoList, filepath);
                isSuccess = true;
            }
            else
            {
                isSuccess = false;
            }
        }
        public List<Todo>? GetTodos()
        {
            return fileHelper.Read<Todo>(filepath);
        }
    }
}
