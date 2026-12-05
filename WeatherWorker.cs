using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WeatherApp
{
    public class WeatherWorker
   
    {
        private readonly HttpClient httpClient;
        private const string ApiKey = "Вставьте_ваш_API-ключ"; 
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";
    

        public WeatherWorker(HttpClient _httpClient)
        {
            httpClient = _httpClient;
        }

        public async Task<WeatherResponse> GetWeather(string cityName)
        {
            try
            {
               
                string url = $"{BaseUrl}?q={cityName}&appid={ApiKey}&units=metric&lang=ru";
                               
                HttpResponseMessage responseAPI = await httpClient.GetAsync(url); // запрос к API

                responseAPI.EnsureSuccessStatusCode();

                string json = await responseAPI.Content.ReadAsStringAsync();

                var settings = new JsonSerializerOptions { PropertyNameCaseInsensitive = true }; // нечувствительность к регистру
                WeatherResponse weatherData = JsonSerializer.Deserialize<WeatherResponse>(json, settings);

                return weatherData;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Ошибка при запросе к API: {ex.Message}");
            }
            catch (JsonException ex)
            {
                throw new Exception($"Ошибка при чтении JSON: {ex.Message}");
            }
        }
    }
}

