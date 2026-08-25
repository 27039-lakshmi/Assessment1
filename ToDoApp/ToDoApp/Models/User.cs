namespace ToDoApp.Models
{
    public class User
    {
        public User(string userName, string password, string employeeId, string employeeName)
        {
            UserId = Guid.NewGuid();
            UserName = userName;
            Password = password;
            EmployeeID = employeeId;
            EmployeeName = employeeName;
        }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }

    }
}
