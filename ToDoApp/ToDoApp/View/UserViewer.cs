using ToDoApp.Models;
using ToDoApp.Service;
using ToDoApp.Helper;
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
            string userName = GetUserName(out bool isValidUserName, "login");
            if (!isValidUserName) return;
            if (!userService.DoesUsernameExist(userName))
            {
                Console.WriteLine("Username does not exist");
                return;
            }
            string password = GetPassword(out bool isValidPassword);
            if (!isValidPassword) return;
            if (userService.IsPasswordValid(userName,password))
            {
                DisplayDashboard(userName);
            }
        }

        public void DisplayDashboard(string username)
        {
            Clear();
            var user = userService.GetUserByUsername(username);
            Console.WriteLine(user.EmployeeName);
        }
        public void SignupPage()
        {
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
