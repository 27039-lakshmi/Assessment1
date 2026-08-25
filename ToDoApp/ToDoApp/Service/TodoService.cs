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
            if (item.Recurrence == Models.Enums.RecurrenceType.None)
            {
                todoRepo.Add(item);
            }
            else
            {
                AddRecurrence(item);
            }
        }

        public void AddRecurrence(Todo item)
        {
            if (item.Recurrence == Models.Enums.RecurrenceType.Daily)
            {
                TimeSpan difference = item.TargetDate - DateTime.Now;
                for (int i = 1; i <= difference.Days; i++)
                {
                    AddTodo(new Todo(item.UserId,item.Heading,item.Description,item.TargetDate,Models.Enums.RecurrenceType.None,item.Status, item.CreatedAt.AddDays(i)));
                }
            }
            else if(item.Recurrence == Models.Enums.RecurrenceType.Monthly)
            {
                int numberOfMonths = (item.TargetDate.Year - DateTime.Now.Year) * 12 + item.TargetDate.Month - DateTime.Now.Month;
                for (int i = 1; i <= numberOfMonths; i++)
                {
                    AddTodo(new Todo(item.UserId, item.Heading, item.Description, item.TargetDate, Models.Enums.RecurrenceType.None, item.Status, item.CreatedAt.AddDays(i*30)));
                }
            }
            else if(item.Recurrence == Models.Enums.RecurrenceType.Monthly)
            {
                int numberOfYears = (item.TargetDate.Year - DateTime.Now.Year);
                for (int i = 1; i <= numberOfYears; i++)
                {
                    AddTodo(new Todo(item.UserId, item.Heading, item.Description, item.TargetDate, Models.Enums.RecurrenceType.None, item.Status, item.CreatedAt.AddDays(i * 365)));
                }
            }
        }

        public void UpdateTodo(Guid taskId,Todo newTodo, out bool isSuccess)
        {
            todoRepo.Update(taskId,newTodo,out isSuccess);
        }

        public void DeleteTodo(Guid taskId, out bool isSuccess)
        {
            todoRepo.Delete(taskId, out isSuccess);
        }

        public List<Todo> GetFilteredTodoByDay(DateTime startDate, DateTime endDate)
        {
            return GetAllTodos().Where(item => item.TargetDate <= endDate && item.TargetDate >=startDate).ToList();
        }
        public List<Todo> GetRecentTasks(List<Todo> todos)
        {
            return todos.OrderByDescending(item => item.CreatedAt).ToList();
        }
        public List<Todo> GetAllTodos()
        {
            return todoRepo.GetTodos() ?? new List<Todo>();
        }

        public List<Todo> GetUserTodos(Guid userId)
        {
            return GetAllTodos().Where(todo => todo.UserId == userId).ToList();
        }
    }
}
