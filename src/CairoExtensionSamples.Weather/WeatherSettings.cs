using System;
using System.IO;
using System.Text.Json;

namespace Weather
{
    /// <summary>
    /// The chosen location, stored as JSON in the user's Cairo folder
    /// </summary>
    public class WeatherSettings
    {
        private static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cairo Desktop", "CairoExtensionSamples.Weather", "settings.json");

        public Place Place { get; set; }

        public static WeatherSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    return JsonSerializer.Deserialize<WeatherSettings>(File.ReadAllText(FilePath)) ?? new WeatherSettings();
                }
            }
            catch (Exception e) when (e is JsonException || e is IOException || e is UnauthorizedAccessException) { }

            return new WeatherSettings();
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
        }
    }
}
