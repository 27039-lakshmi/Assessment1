using ToDoApp.Models.Enums;

namespace ToDoApp.Models
{
    public class Todo
    {
        public int UserId { get; set; }
        public string Heading { get; set; }
        public string Description { get; set; }
        public DateTime TargetDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public RecurrenceType Recurrence {  get; set; }



    }
}
