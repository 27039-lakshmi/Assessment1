using ToDoApp.Models;
using ToDoApp.Service;
using ToDoApp.Helper;
using System.Threading.Channels;
using System.Runtime;
using ToDoApp.Models.Enums;
namespace ToDoApp.View
{
    public class UserViewer
    {
        private readonly UserService userService;
        private readonly TodoService todoService;
        public UserViewer(TodoService todoService, UserService userService)
        {
            this.userService = userService;
            this.todoService = todoService;
        }

        public void Start()
        {
            int userChoice;
            do
            {
                Clear();
                Console.WriteLine("[1] Login\n" +
                                  "[2] SignUp\n" +
                                  "[3] Exit");
                if(!int.TryParse(Console.ReadLine(),out userChoice))
                {
                    Console.WriteLine("Choice should be a integer");
                    continue;
                }
                switch (userChoice)
                {
                    case 1:
                        LoginPage();
                        break;
                    case 2:
                        SignupPage();
                        break;
                    case 3:
                        break;
                }
            }
                while (userChoice != 3) ;
        }

        public void LoginPage()
        {
            Clear();
            Console.WriteLine("_______________________________\n\n" +
                              "              LOGIN\n" +
                              "_______________________________\n\n");
            string userName = GetUserName(out bool isValidUserName, "login");
            if (!isValidUserName) return;
            if (!userService.DoesUsernameExist(userName))
            {
                Console.WriteLine("Username does not exist");
                return;
            }
            string password = GetPassword(out bool isValidPassword);
            if (!isValidPassword) return;
            if (userService.IsPasswordValid(userName, password))
            {
                DisplayDashboard(userName);
            }
            else
            {
                Console.WriteLine("Incorrect password");
            }
        }

        public void DisplayDashboard(string username)
        {
            Clear();
            var user = userService.GetUserByUsername(username);
            if (user != null)
            {
                DisplayRecentTasks(user);

                Console.WriteLine("_______________________________\n\n" +
                                  "           DASHBOARD\n" +
                                  "_______________________________\n");
                Console.WriteLine("Welcome " + user.EmployeeName);
                int userChoice;
                do
                {
                    Console.WriteLine("Enter your choice\n" +
                                      "[1] add To-Do\n" +
                                      "[2] edit To-Do\n" +
                                      "[3] delete To-Do\n" +
                                      "[4] view\n" +
                                      "[5] calender\n" +
                                      "[6] logout");
                    if (!int.TryParse(Console.ReadLine(), out userChoice))
                    {
                        Console.WriteLine("Choice should be a integer");
                        continue;
                    }
                    switch (userChoice)
                    {
                        case 1:
                            AddTodo(user);
                            break;
                        case 2:
                            var todoList = todoService.GetUserTodos(user.UserId);
                            DisplayTodo(todoList);
                            Console.WriteLine("Enter your task number");
                            if (int.TryParse(Console.ReadLine(), out int index) && index != 0 && index <= todoList.Count)
                            {
                                var todo = GetTodoDetails(user);
                                if (todo != null)
                                {
                                    todoService.UpdateTodo(todoList[index - 1].TaskId, todo, out bool isUpdateSuccess);
                                    if (isUpdateSuccess)
                                    {
                                        Console.WriteLine("Updated successfully");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Update failed");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Enter valid task number");
                            }
                            break;
                        case 3:
                            todoList = todoService.GetUserTodos(user.UserId);
                            DisplayTodo(todoList);
                            Console.WriteLine("Enter your task number");
                            if (int.TryParse(Console.ReadLine(), out index) && index != 0 && index <= todoList.Count)
                            {
                                todoService.DeleteTodo(todoList[index - 1].TaskId, out bool isDeletesuccess);
                                if (isDeletesuccess)
                                {
                                    Console.WriteLine("Deleted successfully");
                                }
                                else
                                {
                                    Console.WriteLine("Delete failed");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Enter valid task number");
                            }
                            break;
                        case 4:
                            todoList = todoService.GetUserTodos(user.UserId);
                            DisplayTodo(todoList);
                            Clear();
                            break;
                        case 5:
                            DisplayCalender(user);
                            break;
                        case 6:
                            return;
                    }
                } while (userChoice != 6);
            }
        }
        public void DisplayCalender(User user)
        {
            Console.WriteLine("Choose how you want to select your range\n" +
                              "[1] Day\n" +
                              "[2] Month\n" +
                              "[3] Year\n");
            if (!int.TryParse(Console.ReadLine(), out int userChoice))
            {
                Console.WriteLine("Enter valid integer");
                return;
            }
            switch (userChoice)
            {
                case 1:
                    Console.WriteLine("Enter start date");
                    if(!DateTime.TryParse(Console.ReadLine(),out DateTime startDate))
                    {
                        return;
                    }
                    Console.WriteLine("Enter end date");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime endDate))
                    {
                        return;
                    }
                    var filteredTodo = todoService.GetFilteredTodoByDay(startDate, endDate);
                    DisplayTodo(filteredTodo);
                    break;
                case 2:

                    break;
                case 3:
                    break;
            }
        }
        public void DisplayRecentTasks(User user)
        {
            var userTodoList = todoService.GetUserTodos(user.UserId);
            var recentTasks = todoService.GetRecentTasks(userTodoList).Take(2).ToList();
            Console.WriteLine("Recently added tasks");
            DisplayTodo(recentTasks);
        }
        public void DisplayTodo(List<Todo> todos)
        {
            if(!todos.Any())
            {
                Console.WriteLine("List is empty");
            }
            for(int i=0;i< todos.Count;i++)
            {
                Console.WriteLine("Task: "+(i+1));
                Console.WriteLine("Task Heading: " + todos[i].Heading);
                Console.WriteLine("Task Description: " + todos[i].Description);
                Console.WriteLine("Target Date: " + todos[i].TargetDate);
                Console.WriteLine("Task Recurrence: " + todos[i].Recurrence.ToString());
                Console.WriteLine("Task status: " + todos[i].Status.ToString());
            }
        }
        public void AddTodo(User user)
        {
            var todo = GetTodoDetails(user);
            if (todo == null)
            {
                Console.WriteLine("Adding todo failed");
                return;
            }
            todoService.AddTodo(todo);
            Console.WriteLine("Todo added successfully");
        }

        public Todo? GetTodoDetails(User user)
        {
            string heading = GetStringInput("heading",out bool isHeadingValid);
            if (!isHeadingValid) return null;
            string description = GetStringInput("description",out bool isDescriptionValid);
            if (!isDescriptionValid) return null;
            DateTime targetDate = GetDateInput(out bool isDateValid);
            if (!isDateValid) return null;
            RecurrenceType recurrence = GetRecurrenceType(out bool isRecurrenceTypeValid);
            if (!isRecurrenceTypeValid) return null;
            TodoStatus status = GetStatus(out bool isStatusValid);
            if (!isStatusValid) return null;
            return new Todo(user.UserId, heading, description, targetDate, recurrence, status,DateTime.Now);
        }

        public RecurrenceType GetRecurrenceType(out bool isValid)
        {
            Console.WriteLine("Enter your recurrence type\n" +
                              "[0] None\n" +
                              "[1] Daily\n" +
                              "[2] Weekly\n" +
                              "[3] Monthly\n" +
                              "[4] Yearly\n");
            RecurrenceType userInput;
            if(!int.TryParse(Console.ReadLine(),out int userChoice))
            {
                Console.WriteLine("Choice must be a integer");
                isValid = false;
                return RecurrenceType.Invalid;
            }
            isValid = true;
            userInput = (RecurrenceType)userChoice;
            switch (userInput)
            {
                case RecurrenceType.None:
                    return RecurrenceType.None;
                case RecurrenceType.Daily:
                    return RecurrenceType.Daily;
                case RecurrenceType.Weekly:
                    return RecurrenceType.Weekly;
                case RecurrenceType.Monthly:
                    return RecurrenceType.Monthly;
                case RecurrenceType.Yearly:
                    return RecurrenceType.Yearly;
                default:
                    return RecurrenceType.Invalid;
            }
        }

        public TodoStatus GetStatus(out bool isValid)
        {
            Console.WriteLine("Enter your status\n" +
                              "[1] Inprogress\n" +
                              "[2] Completed\n" +
                              "[3] Failed\n");
            TodoStatus userInput;
            if (!int.TryParse(Console.ReadLine(), out int userChoice))
            {
                Console.WriteLine("Choice must be a integer");
                isValid = false;
                return TodoStatus.Invalid;
            }
            isValid = true;
            userInput = (TodoStatus)userChoice;
            switch (userInput)
            {
                case TodoStatus.Inprogress:
                    return TodoStatus.Inprogress;
                case TodoStatus.Completed:
                    return TodoStatus.Completed;
                case TodoStatus.Failed:
                    return TodoStatus.Failed;
                default:
                    return TodoStatus.Invalid;
            }
        }
        public DateTime GetDateInput(out bool isValid)
        {
            Console.WriteLine($"Enter target date");
            if(!DateTime.TryParse(Console.ReadLine(),out DateTime date) && date > DateTime.Now)
            {
                Console.WriteLine("Date should not be in past");
                isValid = false;
                return DateTime.MinValue; 
            }            
            isValid = true;
            return date;
        }
        public string GetStringInput(string inputType,out bool isValid)
        {
            Console.WriteLine($"Enter To Do {inputType}");
            string input = Console.ReadLine() ?? string.Empty;
            if(!Validator.IsValidText(input))
            {
                Console.WriteLine($"Invalid {inputType}");
                isValid = false;
                return string.Empty;
            }
            isValid = true;
            return input;
        }
        public void SignupPage()
        {
            Clear();
            Console.WriteLine("_______________________________\n\n" +
                              "            SIGNUP               \n" +
                              "_______________________________\n\n");
            User? user= GetUserDetails();
            if (user == null)
            {
                Console.WriteLine("Adding user failed");
            }
            else
            {
                userService.AddUser(user);
                Console.WriteLine("User added successfully");
            }

        }

        public User? GetUserDetails()
        {
            string userName = GetUserName(out bool isValidUserName,"signup");
            if (!isValidUserName) return null;
            string password = GetPassword(out bool isValidPassword);
            if (!isValidPassword) return null;
            string employeeId = GetEmployeeID(out bool isValidEmployeeId);
            if (!isValidEmployeeId) return null;
            string employeeName = GetEmployeeName(out bool isValidEmployeeName);
            if (!isValidEmployeeName) return null;
            return new User(userName,password, employeeId, employeeName);

        }

        public string GetUserName(out bool isValid,string action)
        {
            Console.WriteLine("Enter your user name");
            string userName = Console.ReadLine() ?? string.Empty;
            if (!Validator.IsValidUserName(userName))
            {
                Console.WriteLine("Enter valid username");
                isValid = false;
                return string.Empty;
            }
            if (action == "signup" && userService.DoesUsernameExist(userName))
            {
                Console.WriteLine("Username already exists");
                isValid = false;
                return string.Empty;
            }
            else if(action == "login" && !userService.DoesUsernameExist(userName))
            {
                Console.WriteLine("Username doesnt exists");
                isValid= false;
                return string.Empty;
            }
            isValid = true;
            return userName;
        }

        public string GetPassword(out bool isValid)
        {
            Console.WriteLine("Enter your password");
            string password = Console.ReadLine() ?? string.Empty;
            isValid = true;
            return password;
        }

        public string GetEmployeeID(out bool isValid)
        {
            Console.WriteLine("Enter Employee ID");
            string employeeID = Console.ReadLine() ?? string.Empty;
            if(userService.DoesEmployeeIdExist(employeeID))
            {
                Console.WriteLine("Employee ID already exists");
                isValid = false;
                return string.Empty;
            }
            isValid = true;
            return employeeID;
        }

        public string GetEmployeeName(out bool isValid)
        {
            Console.WriteLine("Enter full name");
            string employeeName = Console.ReadLine() ?? string.Empty;
            if(!Validator.IsValidName(employeeName))
            {
                Console.WriteLine("Enter valid name");
                isValid= false;
                return string.Empty;
            }
            isValid = true;
            return employeeName;
        }
        public void Clear()
        {
            Console.WriteLine("Press enter to continue");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
