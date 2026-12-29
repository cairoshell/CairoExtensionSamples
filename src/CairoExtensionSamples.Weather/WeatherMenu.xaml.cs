using CairoDesktop.Application.Interfaces;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Weather
{
    /// <summary>
    /// Interaction logic for WeatherMenu.xaml
    /// </summary>
    public partial class WeatherMenu : UserControl
    {
        private readonly ICommandService _commandService;
        private readonly WeatherService _weatherService;

        public WeatherMenu(ICommandService commandService, WeatherService weatherService)
        {
            _commandService = commandService;
            _weatherService = weatherService;

            InitializeComponent();
        }

        private void WeatherMenu_OnLoaded(object sender, RoutedEventArgs e)
        {
            // Loaded can be raised more than once
            _weatherService.Changed -= WeatherService_OnChanged;
            _weatherService.Changed += WeatherService_OnChanged;
            Update();
        }

        private void WeatherMenu_OnUnloaded(object sender, RoutedEventArgs e)
        {
            _weatherService.Changed -= WeatherService_OnChanged;
        }

        private void WeatherService_OnChanged(object sender, EventArgs e) => Update();

        private void Update()
        {
            Forecast forecast = _weatherService.Forecast;
            Visibility detailsVisibility = forecast != null ? Visibility.Visible : Visibility.Collapsed;

            DetailsMenuItem.Visibility = detailsVisibility;
            DaysMenuItem.Visibility = detailsVisibility;
            DetailsSeparator.Visibility = detailsVisibility;

            if (forecast == null)
            {
                RootMenuItem.Header = _weatherService.Place == null ? "Weather location needed"
                    : _weatherService.HasError ? "Weather unavailable"
                    : "Weather loading";
                return;
            }

            RootMenuItem.Header = $"{forecast.Conditions}, {forecast.Temperature:0}°";

            DetailsMenuItem.Header = string.Join(Environment.NewLine,
                _weatherService.Place.Name,
                $"Feels like: {forecast.FeelsLike:0}°",
                $"Humidity: {forecast.Humidity:0}%",
                $"Wind: {forecast.WindSpeed:0} {forecast.WindSpeedUnit}");

            DaysMenuItem.Header = string.Join(Environment.NewLine,
                forecast.Days.Select(day => $"{day.Date:ddd}: {day.Conditions}, {day.High:0}° / {day.Low:0}°"));
        }

        private void SettingsMenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            _commandService.InvokeCommand("CairoExtensionSamples.WeatherSettings");
        }
    }
}
