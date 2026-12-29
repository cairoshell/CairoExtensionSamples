using CairoDesktop.Application.Interfaces;
using CairoDesktop.Infrastructure.ObjectModel;
using System.Windows.Controls;

namespace Weather
{
    internal class WeatherMenuBarExtension : UserControlMenuBarExtension
    {
        private readonly ICommandService _commandService;
        private readonly WeatherService _weatherService;

        public WeatherMenuBarExtension(ICommandService commandService, WeatherService weatherService)
        {
            _commandService = commandService;
            _weatherService = weatherService;
        }

        // Called for the menu bar on each display
        public override UserControl StartControl(IMenuBar menuBar)
        {
            return new WeatherMenu(_commandService, _weatherService);
        }
    }
}
