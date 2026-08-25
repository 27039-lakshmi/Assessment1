using System.Text.Json;

namespace ToDoApp.Helper
{
    public class FileHelper
    {
        public void Write<T>(List<T> data, string filepath)
        {
            //if (!Directory.Exists(filepath))
            //{
            //    Directory.CreateDirectory(filepath);
            //}
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
        }

        public List<T>? Read<T>(string filepath)
        {
            if (!File.Exists(filepath))
            {
                return new List<T>();
            }
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<List<T>>(json);
        }
    }
}
