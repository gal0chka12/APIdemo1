using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace JsonReaderDemo
{
    public class DataModel
    {
        public string Value { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Путь к файлу (должен быть в папке bin\Debug\netX.X)
            string filePath = "test.json";

            try
            {
                // Читаем содержимое файла
                string jsonContent = File.ReadAllText(filePath);

                // Десериализуем JSON
                DataModel data = JsonConvert.DeserializeObject<DataModel>(jsonContent);

                // Выводим значение поля "value"
                Console.WriteLine($"Значение: {data.Value}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
