namespace ToDoApp.Helper
{
    public static class Validator
    {
        public static bool IsValidUserName(string userName)
        {
            return userName.All(c => !char.IsWhiteSpace(c));
        }

        public static bool IsValidName(string name)
        {
            return name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        public static bool IsValidText(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }
    }
}
