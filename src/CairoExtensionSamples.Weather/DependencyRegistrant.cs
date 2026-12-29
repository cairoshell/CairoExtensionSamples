using CairoDesktop.Application.Interfaces;
using System.ComponentModel.Composition;

namespace Weather
{
    [Export(typeof(IDependencyRegistrant))]
    public class DependencyRegistrant : IDependencyRegistrant
    {
        public void Register(IDependencyRegistrar registrar)
        {
            registrar.AddSingleton<WeatherService, WeatherService>();
            registrar.AddSingleton<IShellExtension, WeatherExtension>();
            registrar.AddSingleton<ICairoCommand, WeatherSettingsCommand>();
        }
    }
}
