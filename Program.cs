using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WeatherApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
          
          var weatherWorker = new WeatherWorker(new HttpClient());
            do
            {
                try
                {
                    Console.WriteLine("Введите запрос:");

                    string input = Console.ReadLine();

                    string cityName = RegExWorker.GetCityName(input);

                    WeatherResponse weatherData = await weatherWorker.GetWeather(cityName);
                    weatherData.WeatherContains = weatherData.WeatherContains.Where(weather => !string.IsNullOrWhiteSpace(weather.Description)).ToList();

                    Console.WriteLine($"\nПогода в {weatherData.CityName}:");
                    Console.WriteLine($"Температура: {weatherData.Main.Temperature} °C");
                    Console.WriteLine($"Ветер: {weatherData.Wind.Speed} м/с");
                    Console.WriteLine($"Ощущается как: {weatherData.Main.FeelsLike} °C");
                    Console.WriteLine($"Влажность: {weatherData.Main.Humidity} %");
                    Console.WriteLine($"Описание: {weatherData.WeatherContains[0].Description}.");

                    Logger.Log($"Запрос погоды для {cityName}. Температура: {weatherData.Main.Temperature}°C");

                    Console.WriteLine("\nСохранить полный отчет в файл? y/n. Для выхода введите \"exit\"");
                    string answer = Console.ReadLine()?.ToLower() ?? "";

                    if (answer == "y" || answer == "yes" || answer == "д" || answer == "да")
                    {
                        try
                        {
                            Logger.SaveToFile(weatherData, "weather_report.txt");
                            Console.WriteLine("Отчет сохранен в weather_report.txt");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Произошла ошибка: {ex.Message}");
                            Logger.Log($"ОШИБКА: {ex.Message}");
                        }
                    }
                    else if (answer == "exit" || answer == "выход") {
                        break;
                    }

                    else
                    {
                        Console.WriteLine("Отчет не сохранен");
                    }

                   
                    await Task.Delay(2000);
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                    Logger.Log($"ОШИБКА: {ex.Message}");
                    
                }
            }
            while (true);

           
        }
    }
}

