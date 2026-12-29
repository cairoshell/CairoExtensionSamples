using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Weather
{
    public class Place
    {
        public string Name { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public override string ToString() => Name;
    }

    public class Forecast
    {
        public double Temperature { get; set; }

        public double FeelsLike { get; set; }

        public double Humidity { get; set; }

        public double WindSpeed { get; set; }

        public string WindSpeedUnit { get; set; }

        public string Conditions { get; set; }

        public List<ForecastDay> Days { get; } = new List<ForecastDay>();
    }

    public class ForecastDay
    {
        public DateTime Date { get; set; }

        public double High { get; set; }

        public double Low { get; set; }

        public string Conditions { get; set; }
    }

    /// <summary>
    /// Gets weather from https://open-meteo.com, which doesn't need an API key
    /// </summary>
    public class OpenMeteoClient
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };

        public async Task<IReadOnlyList<Place>> FindPlacesAsync(string name)
        {
            string json = await Client.GetStringAsync("https://geocoding-api.open-meteo.com/v1/search?count=10&name=" + Uri.EscapeDataString(name));

            using (JsonDocument document = JsonDocument.Parse(json))
            {
                if (!document.RootElement.TryGetProperty("results", out JsonElement results))
                {
                    return new List<Place>();
                }

                return results.EnumerateArray().Select(result => new Place
                {
                    Name = string.Join(", ", new[] { "name", "admin1", "country" }
                        .Select(p => result.TryGetProperty(p, out JsonElement value) ? value.GetString() : null)
                        .Where(p => !string.IsNullOrEmpty(p))),
                    Latitude = result.GetProperty("latitude").GetDouble(),
                    Longitude = result.GetProperty("longitude").GetDouble()
                }).ToList();
            }
        }

        public async Task<Forecast> GetForecastAsync(Place place)
        {
            string url = string.Format(CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&timezone=auto&forecast_days=5" +
                "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code" +
                "&daily=temperature_2m_max,temperature_2m_min,weather_code",
                place.Latitude, place.Longitude);

            if (!RegionInfo.CurrentRegion.IsMetric)
            {
                url += "&temperature_unit=fahrenheit&wind_speed_unit=mph";
            }

            using (JsonDocument document = JsonDocument.Parse(await Client.GetStringAsync(url)))
            {
                JsonElement current = document.RootElement.GetProperty("current");
                JsonElement daily = document.RootElement.GetProperty("daily");

                var forecast = new Forecast
                {
                    Temperature = current.GetProperty("temperature_2m").GetDouble(),
                    FeelsLike = current.GetProperty("apparent_temperature").GetDouble(),
                    Humidity = current.GetProperty("relative_humidity_2m").GetDouble(),
                    WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                    WindSpeedUnit = RegionInfo.CurrentRegion.IsMetric ? "km/h" : "mph",
                    Conditions = Describe(current.GetProperty("weather_code").GetInt32())
                };

                for (int i = 0; i < daily.GetProperty("time").GetArrayLength(); i++)
                {
                    forecast.Days.Add(new ForecastDay
                    {
                        Date = DateTime.Parse(daily.GetProperty("time")[i].GetString(), CultureInfo.InvariantCulture),
                        High = daily.GetProperty("temperature_2m_max")[i].GetDouble(),
                        Low = daily.GetProperty("temperature_2m_min")[i].GetDouble(),
                        Conditions = Describe(daily.GetProperty("weather_code")[i].GetInt32())
                    });
                }

                return forecast;
            }
        }

        /// <param name="code">WMO weather interpretation code</param>
        private static string Describe(int code)
        {
            switch (code)
            {
                case 0:
                case 1:
                    return "Clear";
                case 2:
                    return "Partly cloudy";
                case 3:
                    return "Cloudy";
                case 45:
                case 48:
                    return "Fog";
                case 51:
                case 53:
                case 55:
                case 56:
                case 57:
                    return "Drizzle";
                case 71:
                case 73:
                case 75:
                case 77:
                case 85:
                case 86:
                    return "Snow";
                case 95:
                case 96:
                case 99:
                    return "Thunderstorm";
                default:
                    return "Rain";
            }
        }
    }
}
