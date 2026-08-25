using ToDoApp.Models.Enums;

namespace ToDoApp.Models
{
    public class Todo
    {
        public Todo(Guid userId, string heading, string description, DateTime targetDate,RecurrenceType recurrence, TodoStatus status,DateTime createdAt)
        {
            TaskId = Guid.NewGuid();
            UserId = userId;
            Heading = heading;
            Description = description;
            TargetDate = targetDate;
            CreatedAt = createdAt;
            Recurrence = recurrence;
            Status = status;
        }
        public Guid TaskId { get; set; }
        public Guid UserId { get; set; }
        public string Heading { get; set; }
        public string Description { get; set; }
        public DateTime TargetDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public RecurrenceType Recurrence {  get; set; }
        public TodoStatus Status { get; set; }

    }
}
