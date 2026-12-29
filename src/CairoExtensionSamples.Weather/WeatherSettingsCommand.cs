using CairoDesktop.Application.Interfaces;
using CairoDesktop.Application.Structs;
using System.Collections.Generic;

namespace Weather
{
    public sealed class WeatherSettingsCommand : ICairoCommand
    {
        private readonly WeatherService _weatherService;
        private WeatherSettingsWindow _window;

        public ICairoCommandInfo Info { get; } = new WeatherSettingsCommandInfo();

        public WeatherSettingsCommand(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public bool Execute(params (string name, object value)[] parameters)
        {
            if (_window == null)
            {
                _window = new WeatherSettingsWindow(_weatherService);
                _window.Closed += (sender, e) => _window = null;
                _window.Show();
            }

            _window.Activate();
            return true;
        }
    }

    public class WeatherSettingsCommandInfo : ICairoCommandInfo
    {
        public string Identifier => "CairoExtensionSamples.WeatherSettings";

        public string Description => "Opens the weather settings window.";

        public string Label => "Weather settings";

        public bool IsAvailable => true;

        public IReadOnlyCollection<CairoCommandParameter> Parameters => null;
    }
}
