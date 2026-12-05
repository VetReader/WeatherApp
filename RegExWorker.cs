using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WeatherApp
{
    public class RegExWorker
    {


        public  RegExWorker() {

            Regex regexWorker = new Regex("");
        }

        public static string GetCityName(string str) {

            try
            {
                var patterns = new[] {
                new {Pattern = @"^(?:(?:скажи|напиши|найди)\s+)?(?:(?:погода|какая\s+погода|погоду|ветер|какой\s+ветер|температура|температуру)\s+)?(?:(?:в|на)\s+)?([\w\s]+)$", CityGroup = 1},
                new {Pattern = @"^(?:(?:в|на)\s+)?([\w\s]+)\s+(?:(?:скажи|напиши|найди)\s+)?(?:(?:погода|какая\s+погода|погоду|ветер|какой\s+ветер|температура|температуру)\s+)?$", CityGroup = 1},
                new {Pattern = @"^([\w\s]+)\s+(?:(?:скажи|напиши|найди)\s+)?(?:(?:погода|какая\s+погода|погоду|ветер|какой\s+ветер|температура|температуру)\s+)?$", CityGroup = 1},
                new {Pattern = @"^([\w\s]+)$", CityGroup=1 }

            };

                foreach (var patternInfo in patterns)
                {
                    Match match = Regex.Match(str, patternInfo.Pattern, RegexOptions.IgnoreCase);

                    if (match.Success)
                    {
                        string cityName= match.Groups[1].Value.Trim();
                        return NormalizeCityName(cityName);
                    }
                }
                   
                       return "\nЛегитимная строка не обнаружена!";
                    
                
            }
            catch (Exception ex) { 
            throw new Exception($"Ошибка при обработке регулярных выражений: {ex.Message}");
            }
            

           
        }

        private static string NormalizeCityName(string input)
        {
            
            var replacements = new Dictionary<string, string>
    { // можно расширять 
        {"москве", "москва"},
        {"москвой", "москва"},
        {"питере", "санкт-петербург"},
        {"спб", "санкт-петербург"},
        {"красноярске", "красноярск"},
        {"новосибирске", "новосибирск"},
        {"омске", "омске"},
        {"тюмени", "тюмень"},
        {"абакане", "абакан"},
          
    };

            foreach (var replacement in replacements)
            {
                if (input.ToLower().Contains(replacement.Key))
                    return replacement.Value;
            }

            return input;
        }



    }
}
