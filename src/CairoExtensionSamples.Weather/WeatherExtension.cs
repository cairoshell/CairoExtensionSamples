using CairoDesktop.Application.Interfaces;

namespace Weather
{
    public sealed class WeatherExtension : IShellExtension
    {
        private readonly ICairoApplication _cairoApplication;
        private readonly WeatherService _weatherService;
        private readonly WeatherMenuBarExtension _menuBarExtension;

        public WeatherExtension(ICairoApplication cairoApplication, ICommandService commandService, WeatherService weatherService)
        {
            _cairoApplication = cairoApplication;
            _weatherService = weatherService;
            _menuBarExtension = new WeatherMenuBarExtension(commandService, weatherService);
        }

        public void Start()
        {
            _cairoApplication.MenuBarExtensions.Add(_menuBarExtension);
            _weatherService.Start();
        }

        public void Stop()
        {
            _cairoApplication.MenuBarExtensions.Remove(_menuBarExtension);
            _weatherService.Stop();
        }
    }
}
