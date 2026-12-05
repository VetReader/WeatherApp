using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WeatherApp
{
    public static class Logger
    {
        
            private const string LogFilePath = "weather_log.txt";

            public static void Log(string msg)
            {
                try
                {
                    File.AppendAllText(LogFilePath, $"{DateTime.Now:dd.MM.yyyy, HH:mm:ss} : {msg}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось записать лог в файл: {ex.Message}");
                }
            }

        public static void SaveToFile(WeatherResponse weatherReport, string filePath)
        {
            try
            {
                List<WeatherResponse> reports = new List<WeatherResponse>();

              
                if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
                {
                    
                        string existingJson = File.ReadAllText(filePath);
                        reports = JsonSerializer.Deserialize<List<WeatherResponse>>(existingJson)
                                 ?? new List<WeatherResponse>();
                   
                }

                reports.Add(weatherReport);

               // форматирование по строкам
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
                };

                string json = JsonSerializer.Serialize(reports, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи: {ex.Message}");
                throw;
            }
        }

      

    }
    }

