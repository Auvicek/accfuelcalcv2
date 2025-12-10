using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace ACCfuelcalc
{
    public partial class MainWindow : Window
    {
        private List<Car> _cars;
        private List<Track> _tracks;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var app = (App)Application.Current;
            _cars = app.GetCars();
            _tracks = app.GetTracks();

            CarComboBox.ItemsSource = _cars;
            TrackComboBox.ItemsSource = _tracks;
        }

        private void CarComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarComboBox.SelectedItem is Car) ConsumptionTextBox.Clear();
        }

        private void TrackComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TrackComboBox.SelectedItem is Track track)
            {
                TrackLengthTextBlock.Text = $"Délka tratě: {track.LapLength:0.000} km";
                TrackTimeTextBlock.Text = track.LapTimeSeconds > 0 ? $"Typický čas: {FormatSeconds(track.LapTimeSeconds)}" : string.Empty;
            }
            else
            {
                TrackLengthTextBlock.Text = string.Empty;
                TrackTimeTextBlock.Text = string.Empty;
            }
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(TrackComboBox.SelectedItem is Track track))
            {
                ResultTextBlock.Text = "Choose circuit.";
                return;
            }

            // spotřeba přímo v litrech na kolo
            if (!double.TryParse(ConsumptionTextBox.Text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double litersPerLap) || litersPerLap <= 0)
            {
                ResultTextBlock.Text = "Zadejte platnou spotřebu v litrech na kolo (např. 2.5).";
                return;
            }

            // průměrný čas na kolo uživatele
            if (!TryParseTimeToSeconds(AvgLapTimeTextBox.Text?.Trim(), out double avgLapSec) || avgLapSec <= 0)
            {
                ResultTextBlock.Text = "Zadejte platný průměrný čas na kolo (mm:ss nebo sekundy).";
                return;
            }

            // délka závodu v sekundách
            if (!TryParseTimeToSeconds(RaceDurationTextBox.Text?.Trim(), out double raceSec) || raceSec <= 0)
            {
                ResultTextBlock.Text = "Enter race lenght in right format (h:mm).";
                return;
            }

            // počet kol (celé kola)
            int laps = (int)Math.Floor(raceSec / avgLapSec);
            if (laps <= 0)
            {
                ResultTextBlock.Text = "Race lenght is smaller than laptime.";
                return;
            }

            double totalFuel = litersPerLap * laps;

            double reserveLiters = 0.0;
            if (ReserveCheckBox.IsChecked == true)
            {
                if (!double.TryParse(ReserveValueTextBox.Text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out reserveLiters) || reserveLiters < 0)
                {
                    ResultTextBlock.Text = "Enter reserve in litres (use dot instead of column.";
                    return;
                }
            }

            double totalWithReserve = totalFuel + reserveLiters;

            ResultTextBlock.Text =
                $"Your average Laptime: {FormatSeconds(avgLapSec)}\n" +
                $"Race lenght: {FormatSeconds(raceSec)}\n" +
                $"Expected laps: {laps}\n\n" +
                $"Consumption: {litersPerLap:0.00} l / kolo\n" +
                $"Circuit Lenght: {track.LapLength:0.000} km\n" +
                $"Without reserve: {totalFuel:0.00} l\n" +
                (reserveLiters > 0 ? $"Reserve: {reserveLiters:0.00} l\nWith reserve: {totalWithReserve:0.00} l" : string.Empty);
        }

        private void EstimateFromTimeButton_Click(object sender, RoutedEventArgs e)
        {
            if (TrackComboBox.SelectedItem is Track track && track.LapTimeSeconds > 0)
            {
                AvgLapTimeTextBox.Text = FormatSeconds(track.LapTimeSeconds);
                ResultTextBlock.Text = $"Fill lap time: {FormatSeconds(track.LapTimeSeconds)}";
            }
            else
            {
                ResultTextBlock.Text = "Choose average laptime.";
            }
        }

        private void ReserveCheckBox_Checked(object sender, RoutedEventArgs e) => ReserveValueTextBox.IsEnabled = true;
        private void ReserveCheckBox_Unchecked(object sender, RoutedEventArgs e) => ReserveValueTextBox.IsEnabled = false;

        private static bool TryParseTimeToSeconds(string input, out double seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            input = input.Trim();

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double numeric))
            {
                // čisté číslo: považovat za minuty pokud větší než 20, jinak za sekundy
                if (numeric < 20)
                {
                    seconds = numeric;
                    return true;
                }
                else
                {
                    seconds = numeric * 60.0;
                    return true;
                }
            }

            var parts = input.Split(':');
            if (parts.Length == 2)
            {
                if (int.TryParse(parts[0], out int a) && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double b))
                {
                    seconds = a * 60 + b;
                    return true;
                }
            }
            if (parts.Length == 3)
            {
                if (int.TryParse(parts[0], out int h) && int.TryParse(parts[1], out int m) && double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double s))
                {
                    seconds = h * 3600 + m * 60 + s;
                    return true;
                }
            }

            return false;
        }

        private static string FormatSeconds(double sec)
        {
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            if (ts.Hours > 0) return ts.ToString(@"h\:mm\:ss");
            return ts.ToString(@"m\:ss");
        }
    }
}