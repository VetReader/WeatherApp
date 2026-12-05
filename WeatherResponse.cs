using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

// пример ответа от API
//{
//    "coord": {
//        "lon": 7.367,
//      "lat": 45.133
//    },
//   "weather": [
//      {
//        "id": 501,
//         "main": "Rain",
//         "description": "moderate rain",
//         "icon": "10d"
//      }
//   ],
//   "base": "stations",
//   "main": {
//        "temp": 284.2,
//      "feels_like": 282.93,
//      "temp_min": 283.06,
//      "temp_max": 286.82,
//      "pressure": 1021,
//      "humidity": 60,
//      "sea_level": 1021,
//      "grnd_level": 910
//   },
//   "visibility": 10000,
//   "wind": {
//        "speed": 4.09,
//      "deg": 121,
//      "gust": 3.47
//   },
//   "rain": {
//        "1h": 2.73
//   },
//   "clouds": {
//        "all": 83
//   },
//   "dt": 1726660758,
//   "sys": {
//        "type": 1,
//      "id": 6736,
//      "country": "IT",
//      "sunrise": 1726636384,
//      "sunset": 1726680975
//   },
//   "timezone": 7200,
//   "id": 3165523,
//   "name": "Province of Turin",
//   "cod": 200
//}


namespace WeatherApp
{
    public class WeatherResponse
    {
        [JsonPropertyName("coord")]
        public Coordinates Coordinates { get; set; }

        [JsonPropertyName("weather")]
        public List<WeatherContains> WeatherContains { get; set; } 

        [JsonPropertyName("base")]
        public string Base { get; set; }

        [JsonPropertyName("main")]
        public MainData Main { get; set; }

        [JsonPropertyName("visibility")]
        public int Visibility { get; set; }

        [JsonPropertyName("wind")]
        public Wind Wind { get; set; }

        [JsonPropertyName("rain")]
        public Rain Rain { get; set; } 

        [JsonPropertyName("clouds")]
        public Clouds Clouds { get; set; }

        [JsonPropertyName("dt")]
        public long DataCalculationTime { get; set; }

        [JsonPropertyName("sys")]
        public SystemData System { get; set; }

        [JsonPropertyName("timezone")]
        public int Timezone { get; set; }

        [JsonPropertyName("id")]
        public int CityId { get; set; }

        [JsonPropertyName("name")]
        public string CityName { get; set; }

        [JsonPropertyName("cod")]
        public int ResponseCode { get; set; }
    }

    public class Coordinates
    {
        [JsonPropertyName("lon")]
        public double Longitude { get; set; }

        [JsonPropertyName("lat")]
        public double Latitude { get; set; }
    }

    public class WeatherContains
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("main")]
        public string Main { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("icon")]
        public string Icon { get; set; }
    }

    public class MainData
    {
        [JsonPropertyName("temp")]
        public double Temperature { get; set; }

        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }

        [JsonPropertyName("temp_min")]
        public double TemperatureMin { get; set; }

        [JsonPropertyName("temp_max")]
        public double TemperatureMax { get; set; }

        [JsonPropertyName("pressure")]
        public int Pressure { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }

        [JsonPropertyName("sea_level")]
        public int SeaLevel { get; set; }

        [JsonPropertyName("grnd_level")]
        public int GroundLevel { get; set; }
    }

    public class Wind
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }

        [JsonPropertyName("deg")]
        public int Direction { get; set; }

        [JsonPropertyName("gust")]
        public double Gust { get; set; }
    }

    public class Rain
    {
        [JsonPropertyName("1h")]
        public double VolumeLast1Hour { get; set; } = 0.0;
    }

    public class Clouds
    {
        [JsonPropertyName("all")]
        public int Cloudiness { get; set; }
    }

    public class SystemData
    {
        [JsonPropertyName("type")]
        public int Type { get; set; }

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("sunrise")]
        public long Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public long Sunset { get; set; }
    }

}
