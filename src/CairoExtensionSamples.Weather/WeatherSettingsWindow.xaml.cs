using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Weather
{
    /// <summary>
    /// Interaction logic for WeatherSettingsWindow.xaml
    /// </summary>
    public partial class WeatherSettingsWindow : Window
    {
        private readonly WeatherService _weatherService;

        public WeatherSettingsWindow(WeatherService weatherService)
        {
            _weatherService = weatherService;

            InitializeComponent();
            ShowCurrentPlace();
        }

        private void ShowCurrentPlace()
        {
            StatusTextBlock.Text = _weatherService.Place == null
                ? "Search for your city, and then select it from the list."
                : $"Current location: {_weatherService.Place}";
        }

        private async void SearchButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                return;
            }

            SearchButton.IsEnabled = false;

            try
            {
                IReadOnlyList<Place> places = await _weatherService.FindPlacesAsync(SearchTextBox.Text.Trim());
                PlacesListBox.ItemsSource = places;

                if (places.Count == 0)
                {
                    StatusTextBlock.Text = "No places were found.";
                }
                else
                {
                    ShowCurrentPlace();
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Unable to search: {ex.Message}";
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        private async void PlacesListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(PlacesListBox.SelectedItem is Place place))
            {
                return;
            }

            try
            {
                await _weatherService.SetPlaceAsync(place);
                ShowCurrentPlace();
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Unable to save: {ex.Message}";
            }
        }
    }
}
