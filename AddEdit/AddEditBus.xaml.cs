using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Businfo.AddEdit
{
    public class BusStopRow : INotifyPropertyChanged
    {
        private string _stationName = string.Empty;
        private string _arrival = string.Empty;
        private string _departure = string.Empty;
        private double _distanceKm;
        private string _day = "Day 1";

        public string StationName
        {
            get => _stationName;
            set { _stationName = value; OnPropertyChanged(nameof(StationName)); }
        }

        public string Arrival
        {
            get => _arrival;
            set { _arrival = value; OnPropertyChanged(nameof(Arrival)); }
        }

        public string Departure
        {
            get => _departure;
            set { _departure = value; OnPropertyChanged(nameof(Departure)); }
        }

        public double DistanceKm
        {
            get => _distanceKm;
            set { _distanceKm = value; OnPropertyChanged(nameof(DistanceKm)); }
        }

        public string Day
        {
            get => _day;
            set { _day = value; OnPropertyChanged(nameof(Day)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public partial class AddEditBus : Window
    {
        public ObservableCollection<BusStopRow> BusStops { get; } = new();
        public ObservableCollection<string> Stations { get; } = new();
        private readonly object? _editingBus;

        public AddEditBus()
        {
            InitializeComponent();
            DataContext = this;
            InitializeDefaultStops();
        }

        // 1 argument constructor taaki Manage Bus aur AddEditCity mein error na aaye
        public AddEditBus(object? busItem) : this()
        {
            _editingBus = busItem;
        }

        private void InitializeDefaultStops()
        {
            BusStops.Clear();
            BusStops.Add(new BusStopRow { DistanceKm = 0, Day = "Day 1" });
            BusStops.Add(new BusStopRow { DistanceKm = 0, Day = "Day 1" });
            BusStops.Add(new BusStopRow { DistanceKm = 0, Day = "Day 1" });
        }

        private void AddStopAtEnd_Click(object sender, RoutedEventArgs e)
        {
            double lastKm = BusStops.LastOrDefault()?.DistanceKm ?? 0;
            string lastDay = BusStops.LastOrDefault()?.Day ?? "Day 1";

            BusStops.Add(new BusStopRow
            {
                DistanceKm = lastKm,
                Day = lastDay
            });
        }

        private void InsertRowBelow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not BusStopRow currentRow)
                return;

            int index = BusStops.IndexOf(currentRow);
            if (index < 0) return;

            double prevKm = currentRow.DistanceKm;
            double nextKm = (index + 1 < BusStops.Count) ? BusStops[index + 1].DistanceKm : prevKm;
            double suggestedKm = nextKm > prevKm
                ? Math.Round((prevKm + nextKm) / 2.0, 1)
                : prevKm;

            BusStops.Insert(index + 1, new BusStopRow
            {
                DistanceKm = suggestedKm,
                Day = currentRow.Day
            });
        }

        private void RemoveRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not BusStopRow row)
                return;

            if (BusStops.Count <= 1)
            {
                MessageBox.Show("Kam se kam 1 stop row zaroori hai.");
                return;
            }

            BusStops.Remove(row);
            if (BusStops.Count > 0)
                BusStops[0].DistanceKm = 0;
        }

        private void ReverseRoute_Click(object sender, RoutedEventArgs e)
        {
            if (BusStops.Count == 0) return;

            List<double> originalDistances = BusStops
                .Select(s => Math.Max(0, s.DistanceKm))
                .ToList();

            double totalDistance = originalDistances.Last();
            List<BusStopRow> reversed = BusStops.Reverse().ToList();

            BusStops.Clear();
            for (int i = 0; i < reversed.Count; i++)
            {
                int origIndex = originalDistances.Count - 1 - i;
                double newKm = Math.Round(Math.Max(0, totalDistance - originalDistances[origIndex]), 2);

                string tempTime = reversed[i].Arrival;
                reversed[i].Arrival = reversed[i].Departure;
                reversed[i].Departure = tempTime;
                reversed[i].DistanceKm = newKm;

                BusStops.Add(reversed[i]);
            }

            if (BusStops.Count > 0)
                BusStops[0].DistanceKm = 0;

            string tempFrom = FromCityCombo.Text;
            FromCityCombo.Text = ToCityCombo.Text;
            ToCityCombo.Text = tempFrom;
        }

        private void SaveAndPost_Click(object sender, RoutedEventArgs e)
        {
            var validStops = BusStops
                .Where(s => !string.IsNullOrWhiteSpace(s.StationName))
                .ToList();

            if (validStops.Count < 2)
            {
                MessageBox.Show("Kam se kam 2 stops ka naam bhariye.");
                return;
            }

            MessageBox.Show($"Total {validStops.Count} stops ready hain!");
            DialogResult = true;
            Close();
        }

        private void Discard_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
