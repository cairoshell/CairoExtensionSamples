using ManagedShell.Common.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Weather
{
    /// <summary>
    /// Keeps the forecast up to date for the menu bar on every display. Only use from the UI thread.
    /// </summary>
    public class WeatherService
    {
        private static readonly TimeSpan UpdateInterval = TimeSpan.FromMinutes(15);

        private readonly OpenMeteoClient _client = new OpenMeteoClient();
        private readonly WeatherSettings _settings = WeatherSettings.Load();
        private DispatcherTimer _timer;

        public Place Place => _settings.Place;

        /// <summary>
        /// The latest forecast, or null if there isn't one for the current place
        /// </summary>
        public Forecast Forecast { get; private set; }

        public bool HasError { get; private set; }

        public event EventHandler Changed;

        public void Start()
        {
            _timer = new DispatcherTimer { Interval = UpdateInterval };
            _timer.Tick += async (sender, e) => await UpdateAsync();
            _timer.Start();

            _ = UpdateAsync();
        }

        public void Stop()
        {
            _timer?.Stop();
        }

        public Task<IReadOnlyList<Place>> FindPlacesAsync(string name) => _client.FindPlacesAsync(name);

        public async Task SetPlaceAsync(Place place)
        {
            _settings.Place = place;
            _settings.Save();

            Forecast = null;
            await UpdateAsync();
        }

        private async Task UpdateAsync()
        {
            Place place = Place;
            HasError = false;
            Changed?.Invoke(this, EventArgs.Empty);

            if (place == null)
            {
                return;
            }

            Forecast forecast = null;

            try
            {
                forecast = await _client.GetForecastAsync(place);
            }
            catch (Exception e)
            {
                ShellLogger.Warning($"Weather: Unable to get the forecast: {e.Message}");
            }

            if (place != Place)
            {
                // The place was changed while waiting
                return;
            }

            // Keep showing the previous forecast if there was an error
            Forecast = forecast ?? Forecast;
            HasError = forecast == null;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
