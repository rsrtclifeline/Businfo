#nullable enable
using Businfo.Helper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Businfo.AddEdit
{
    public partial class AddEditBus : Window
    {
        public ObservableCollection<string> Vendors { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> CitiesFROM { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> CitiesTO { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> BusType { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> Depot { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<StopData> Stops { get; set; } = new ObservableCollection<StopData>();

        private BusData? currentBus;
        private bool isNew = true;
        private bool reUse = false;

        private DataGridRow? draggedRow;
        private Point startPoint;

        public AddEditBus()
        {
            InitializeComponent();
            SetupBindings();
            _ = InitializeNewBusAsync();
        }

        private async Task InitializeNewBusAsync()
        {
            await LoadMetadataAsync();
#if DEBUG
            FillDummyData();
#endif
        }

        public AddEditBus(string id)
        {
            InitializeComponent();
            SetupBindings();
            isNew = false;
            _ = InitializeEditBusByIdAsync(id);
        }

        private async Task InitializeEditBusByIdAsync(string id)
        {
            await LoadMetadataAsync();
            await LoadBusDataAsync(id);
        }

        public AddEditBus(BusData bus)
        {
            InitializeComponent();
            SetupBindings();

            currentBus = bus;
            isNew = false;
            reUse = true;

            _ = InitializeDirectBusAsync(bus);
        }

        private async Task InitializeDirectBusAsync(BusData bus)
        {
            await LoadMetadataAsync();
            ApplyBusDataToForm(bus);
        }

        private void SetupBindings()
        {
            StopsDataGrid.ItemsSource = Stops;
            combo_From.ItemsSource = CitiesFROM;
            combo_To.ItemsSource = CitiesTO;
            combo_Vendor.ItemsSource = Vendors;
            combo_BusType.ItemsSource = BusType;
            combo_Depot.ItemsSource = Depot;
        }

        private void ApplyBusDataToForm(BusData bus)
        {
            combo_line.Text = bus.Line ?? string.Empty;
            combo_From.Text = bus.From ?? string.Empty;
            combo_To.Text = bus.To ?? string.Empty;
            route.Text = bus.Route ?? string.Empty;
            combo_Vendor.Text = bus.Vendor ?? string.Empty;
            combo_BusType.Text = bus.BusType ?? string.Empty;
            combo_Depot.Text = bus.Depot ?? string.Empty;

            Stops.Clear();
            if (bus.Stops != null)
            {
                foreach (var stop in bus.Stops)
                {
                    Stops.Add(stop.Clone());
                }
            }
        }

#if DEBUG
        private void FillDummyData()
        {
            var rnd = new Random().Next(10, 99);
            combo_line.Text = $"Express Line {rnd}";
            combo_From.Text = "Jaipur";
            combo_To.Text = "Delhi";
            route.Text = "Jaipur - Kotputli - Behror - Gurgaon - Delhi";
            combo_Vendor.Text = "Sharma Travels";
            combo_BusType.Text = "Express";
            combo_Depot.Text = "Central Depot";

            Stops.Clear();
            Stops.Add(new StopData { Station = "Jaipur", Arrival = "06:00 AM", Departure = "06:15 AM", Distance = "0 km", Day = "Day 1", GUID = Guid.NewGuid().ToString() });
            Stops.Add(new StopData { Station = "Kotputli", Arrival = "08:00 AM", Departure = "08:10 AM", Distance = "105 km", Day = "Day 1", GUID = Guid.NewGuid().ToString() });
            Stops.Add(new StopData { Station = "Delhi", Arrival = "11:30 AM", Departure = "11:45 AM", Distance = "270 km", Day = "Day 1", GUID = Guid.NewGuid().ToString() });
        }
#endif

        private async Task LoadMetadataAsync()
        {
            try
            {
                var meta = await ApiClient.GetMetadataAsync();
                if (meta != null)
                {
                    CitiesFROM.Clear();
                    CitiesTO.Clear();
                    Vendors.Clear();
                    BusType.Clear();
                    Depot.Clear();

                    if (meta.cities != null)
                    {
                        foreach (var c in meta.cities) { CitiesFROM.Add(c); CitiesTO.Add(c); }
                    }
                    if (meta.vendors != null)
                    {
                        foreach (var v in meta.vendors) Vendors.Add(v);
                    }
                    if (meta.busTypes != null)
                    {
                        foreach (var bt in meta.busTypes) BusType.Add(bt);
                    }
                    if (meta.depots != null)
                    {
                        foreach (var d in meta.depots) Depot.Add(d);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Metadata load karne me error: {ex.Message}", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async Task LoadBusDataAsync(string id)
        {
            try
            {
                currentBus = await ApiClient.GetBusByIdAsync(id);
                if (currentBus == null)
                {
                    MessageBox.Show("Bus data nahi mila.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                ApplyBusDataToForm(currentBus);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching bus: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        // Smart Paste Import
        private void Button_Click_SmartPasteImport(object sender, RoutedEventArgs e)
        {
            var rawText = txtSmartPaste.Text;
            if (string.IsNullOrWhiteSpace(rawText))
            {
                MessageBox.Show("Pehle copied bus data paste karein.", "Smart Paste", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var parsed = ParseSmartPasteData(rawText);
                if (parsed.Stops.Count == 0)
                {
                    MessageBox.Show(
                        "Bus Stations ki rows identify nahi hui. Copied data ka format check karein.",
                        "Import Verify",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var warnings = new List<string>();

                SetComboValue(combo_line, parsed.Line, "Line", warnings);
                SetComboValue(combo_From, parsed.From, "From Station", warnings);
                SetComboValue(combo_To, parsed.To, "To Destination", warnings);
                route.Text = parsed.Route ?? string.Empty;
                SetComboValue(combo_Vendor, parsed.Vendor, "Vendor", warnings);
                SetComboValue(combo_Depot, parsed.Depot, "Operational Depot (Depot/Seats)", warnings);
                SetComboValue(combo_BusType, parsed.BusType, "Bus Type", warnings);

                Stops.Clear();
                foreach (var stop in parsed.Stops)
                {
                    Stops.Add(new StopData
                    {
                        Station = stop.Station,
                        Arrival = stop.Arrival,
                        Departure = stop.Departure,
                        Distance = stop.Distance,
                        Day = stop.Day,
                        GUID = Guid.NewGuid().ToString()
                    });
                }

                var missing = new List<string>();
                if (string.IsNullOrWhiteSpace(parsed.Line)) missing.Add("Line");
                if (string.IsNullOrWhiteSpace(parsed.From)) missing.Add("From");
                if (string.IsNullOrWhiteSpace(parsed.To)) missing.Add("To");
                if (string.IsNullOrWhiteSpace(parsed.Route)) missing.Add("Route");
                if (string.IsNullOrWhiteSpace(parsed.Vendor)) missing.Add("Vendor");
                if (string.IsNullOrWhiteSpace(parsed.Depot)) missing.Add("Depot/Seats");
                if (string.IsNullOrWhiteSpace(parsed.BusType)) missing.Add("Bus Types");

                var summary = $"Detected: {Stops.Count} bus stations.";
                if (missing.Count > 0)
                    summary += "\nMissing fields: " + string.Join(", ", missing) + ".";
                if (warnings.Count > 0)
                    summary += "\n\nDropdown match warnings:\n• " + string.Join("\n• ", warnings);
                summary += "\n\nPlease review all fields and stoppages before clicking Save Bus.";

                MessageBox.Show(
                    summary,
                    missing.Count > 0 || warnings.Count > 0 ? "Import completed – review required" : "Import verified",
                    MessageBoxButton.OK,
                    missing.Count > 0 || warnings.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Paste data parse karte waqt error aaya:\n{ex.Message}",
                    "Smart Paste Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Button_Click_ClearSmartPaste(object sender, RoutedEventArgs e)
        {
            txtSmartPaste.Clear();
        }

        private sealed class SmartPasteStop
        {
            public string Station { get; set; } = string.Empty;
            public string Arrival { get; set; } = string.Empty;
            public string Departure { get; set; } = string.Empty;
            public string Distance { get; set; } = string.Empty;
            public string Day { get; set; } = string.Empty;
        }

        private sealed class SmartPasteBus
        {
            public string? Line { get; set; }
            public string? From { get; set; }
            public string? To { get; set; }
            public string? Route { get; set; }
            public string? Vendor { get; set; }
            public string? Depot { get; set; }
            public string? BusType { get; set; }
            public List<SmartPasteStop> Stops { get; } = new List<SmartPasteStop>();
        }

        private static string[] GetNonEmptyLines(string text)
        {
            return text.Replace("\r\n", "\n")
                       .Replace('\r', '\n')
                       .Split('\n')
                       .Select(line => line.Trim())
                       .Where(line => !string.IsNullOrWhiteSpace(line))
                       .ToArray();
        }

        private static string? ReadValueAfterLabel(string[] lines, string label)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.Equals(lines[i].Trim().TrimEnd(':'), label, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i + 1; j < lines.Length; j++)
                    {
                        var value = lines[j].Trim();
                        if (value.Length > 0 && !IsKnownSectionOrField(value))
                            return value;
                    }
                }
            }
            return null;
        }

        private static bool IsKnownSectionOrField(string value)
        {
            string[] labels =
            {
                "General Info", "Line", "From", "To", "Route", "Vendor",
                "Depot/Seats", "Bus Stations", "Station", "Arrival",
                "Departure", "KM", "Day", "X", "Bus Types"
            };
            return labels.Any(x => string.Equals(value.Trim().TrimEnd(':'), x, StringComparison.OrdinalIgnoreCase));
        }

        private static SmartPasteBus ParseSmartPasteData(string text)
        {
            var lines = GetNonEmptyLines(text);
            var result = new SmartPasteBus
            {
                Line = ReadValueAfterLabel(lines, "Line"),
                From = ReadValueAfterLabel(lines, "From"),
                To = ReadValueAfterLabel(lines, "To"),
                Route = ReadValueAfterLabel(lines, "Route"),
                Vendor = ReadValueAfterLabel(lines, "Vendor"),
                Depot = ReadValueAfterLabel(lines, "Depot/Seats"),
                BusType = ReadValueAfterLabel(lines, "Bus Types")
            };

            int stationsHeader = Array.FindIndex(lines, x =>
                string.Equals(x.Trim(), "Bus Stations", StringComparison.OrdinalIgnoreCase));

            if (stationsHeader < 0)
                return result;

            int busTypesHeader = Array.FindIndex(lines, stationsHeader + 1, x =>
                string.Equals(x.Trim(), "Bus Types", StringComparison.OrdinalIgnoreCase));
            int end = busTypesHeader >= 0 ? busTypesHeader : lines.Length;
            var stationLines = lines.Skip(stationsHeader + 1).Take(end - stationsHeader - 1).ToArray();

            foreach (var line in stationLines.Where(x => x.Contains('\t')))
            {
                var cells = line.Split('\t').Select(x => x.Trim()).ToArray();
                if (cells.Length < 4 || cells[0].Equals("Station", StringComparison.OrdinalIgnoreCase))
                    continue;

                var nonEmpty = cells.Where(x => !string.IsNullOrWhiteSpace(x) && !x.Equals("X", StringComparison.OrdinalIgnoreCase)).ToArray();
                if (nonEmpty.Length >= 4 && LooksLikeTimeOrStop(nonEmpty[1]) &&
                    LooksLikeTimeOrStop(nonEmpty[2]) && LooksLikeDistance(nonEmpty[3]))
                {
                    result.Stops.Add(new SmartPasteStop
                    {
                        Station = nonEmpty[0],
                        Arrival = nonEmpty[1],
                        Departure = nonEmpty[2],
                        Distance = nonEmpty[3],
                        Day = nonEmpty.Length > 4 ? nonEmpty[4] : string.Empty
                    });
                }
            }

            if (result.Stops.Count > 0)
                return result;

            var cellsAsLines = stationLines
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Where(x => !x.Equals("X", StringComparison.OrdinalIgnoreCase))
                .Where(x => !x.Equals("Station", StringComparison.OrdinalIgnoreCase))
                .Where(x => !x.Equals("Arrival", StringComparison.OrdinalIgnoreCase))
                .Where(x => !x.Equals("Departure", StringComparison.OrdinalIgnoreCase))
                .Where(x => !x.Equals("KM", StringComparison.OrdinalIgnoreCase))
                .Where(x => !x.Equals("Day", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            int index = 0;
            while (index + 3 < cellsAsLines.Length)
            {
                string station = cellsAsLines[index];
                string arrival = cellsAsLines[index + 1];
                string departure = cellsAsLines[index + 2];
                string distance = cellsAsLines[index + 3];

                if (LooksLikeTimeOrStop(arrival) &&
                    LooksLikeTimeOrStop(departure) &&
                    LooksLikeDistance(distance))
                {
                    string day = string.Empty;
                    int consumed = 4;
                    if (index + 4 < cellsAsLines.Length && Regex.IsMatch(cellsAsLines[index + 4], @"^Day\s*\d+$", RegexOptions.IgnoreCase))
                    {
                        day = cellsAsLines[index + 4];
                        consumed++;
                    }

                    result.Stops.Add(new SmartPasteStop
                    {
                        Station = station,
                        Arrival = arrival,
                        Departure = departure,
                        Distance = distance,
                        Day = day
                    });
                    index += consumed;
                }
                else
                {
                    index++;
                }
            }

            return result;
        }

        private static bool LooksLikeTimeOrStop(string value)
        {
            return string.Equals(value, "STOP", StringComparison.OrdinalIgnoreCase) ||
                   Regex.IsMatch(value.Trim(), @"^\d{1,2}:\d{2}(\s*[AP]M)?$", RegexOptions.IgnoreCase);
        }

        private static bool LooksLikeDistance(string value)
        {
            return Regex.IsMatch(value.Trim(), @"^\d+(\.\d+)?(\s*KM)?$", RegexOptions.IgnoreCase);
        }

        private static string NormalizeForMatch(string value)
        {
            return Regex.Replace(value.Trim(), @"\s+", " ").ToUpperInvariant();
        }

        private static void SetComboValue(ComboBox combo, string? value, string fieldName, List<string> warnings)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                combo.Text = string.Empty;
                return;
            }

            string wanted = NormalizeForMatch(value);
            string? matchedItem = null;

            if (combo.ItemsSource is IEnumerable<string> source)
            {
                matchedItem = source.FirstOrDefault(x => NormalizeForMatch(x) == wanted);
            }
            else
            {
                matchedItem = combo.Items.OfType<ComboBoxItem>()
                    .Select(x => x.Content?.ToString() ?? string.Empty)
                    .FirstOrDefault(x => NormalizeForMatch(x) == wanted);
            }

            if (matchedItem != null)
            {
                if (combo.ItemsSource is not null)
                    combo.SelectedItem = matchedItem;
                else
                    combo.SelectedItem = combo.Items.OfType<ComboBoxItem>()
                        .FirstOrDefault(x => NormalizeForMatch(x.Content?.ToString() ?? string.Empty) == wanted);
                combo.Text = matchedItem;
            }
            else
            {
                combo.SelectedIndex = -1;
                combo.Text = value.Trim();
                warnings.Add($"{fieldName}: '{value}' dropdown metadata me match nahi hua. Save se pehle verify karein.");
            }
        }

        // Inline Add Stop at End (No Popup)
        private void Button_Click_AddStop(object sender, RoutedEventArgs e)
        {
            var defaultDay = Stops.LastOrDefault()?.Day;
            var newStop = new StopData
            {
                Station = "",
                Arrival = "",
                Departure = "",
                Distance = Stops.Count == 0 ? "0 km" : "",
                Day = string.IsNullOrWhiteSpace(defaultDay) ? "Day 1" : defaultDay,
                GUID = Guid.NewGuid().ToString()
            };

            Stops.Add(newStop);
            FocusStopRow(newStop);
        }

        private void FocusStopRow(StopData targetStop)
        {
            StopsDataGrid.SelectedItem = targetStop;
            StopsDataGrid.ScrollIntoView(targetStop);
            StopsDataGrid.UpdateLayout();

            if (StopsDataGrid.ItemContainerGenerator.ContainerFromItem(targetStop) is DataGridRow row)
            {
                row.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            }
        }

        private void Button_Click_SaveBus(object sender, RoutedEventArgs e)
        {
            StopsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
            SaveBusAsync();
        }

        private async void SaveBusAsync()
        {
            if (string.IsNullOrWhiteSpace(combo_line.Text) ||
                string.IsNullOrWhiteSpace(combo_From.Text) ||
                string.IsNullOrWhiteSpace(combo_To.Text) ||
                string.IsNullOrWhiteSpace(route.Text) ||
                string.IsNullOrWhiteSpace(combo_Vendor.Text) ||
                string.IsNullOrWhiteSpace(combo_BusType.Text) ||
                string.IsNullOrWhiteSpace(combo_Depot.Text))
            {
                MessageBox.Show("Sabhi fields bharna zaroori hai.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var busPayload = new BusData
            {
                id = isNew ? "0" : currentBus?.id,
                Line = combo_line.Text.Trim(),
                From = combo_From.Text.Trim(),
                To = combo_To.Text.Trim(),
                Route = route.Text.Trim(),
                Vendor = combo_Vendor.Text.Trim(),
                BusType = combo_BusType.Text.Trim(),
                Depot = combo_Depot.Text.Trim(),
                GUID = isNew ? Guid.NewGuid().ToString() : (currentBus?.GUID ?? Guid.NewGuid().ToString()),
                Stops = Stops.ToList()
            };

            var (success, errorMsg) = await ApiClient.SaveBusAsync(busPayload, isNew);
            if (success)
            {
                MessageBox.Show(isNew ? "Bus successfully add ho gayi!" : "Bus successfully update ho gayi!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                if (isNew && !reUse)
                {
                    Button_Click_1(sender: this, e: new RoutedEventArgs());
                }
                else
                {
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show($"Server par data save nahi ho paya:\n{errorMsg}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Reverse Bus Route, Swap Times, & Recalculate Distance Starting From 0
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StopsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
            if (Stops.Count == 0)
                return;

            var parsedDistances = Stops.Select(s => ExtractDistanceValue(s.Distance)).ToList();
            double maxKm = parsedDistances.Max();
            bool hasKmSuffix = Stops.Any(s => !string.IsNullOrWhiteSpace(s.Distance) &&
                                                 s.Distance.Trim().EndsWith("km", StringComparison.OrdinalIgnoreCase));

            var reversedList = new List<StopData>();
            for (int i = Stops.Count - 1; i >= 0; i--)
            {
                var original = Stops[i].Clone();
                var tempArrival = original.Arrival;
                original.Arrival = original.Departure;
                original.Departure = tempArrival;

                double newKm = Math.Max(0, maxKm - parsedDistances[i]);
                original.Distance = FormatDistanceValue(newKm, hasKmSuffix);
                reversedList.Add(original);
            }

            Stops.Clear();
            foreach (var stop in reversedList)
            {
                Stops.Add(stop);
            }

            var tempFrom = combo_From.Text;
            combo_From.Text = combo_To.Text;
            combo_To.Text = tempFrom;
        }

        private static double ExtractDistanceValue(string? rawDistance)
        {
            if (string.IsNullOrWhiteSpace(rawDistance))
                return 0;

            var match = Regex.Match(rawDistance.Trim(), @"-?\d+(\.\d+)?");
            if (match.Success && double.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                return val;

            return 0;
        }

        private static string FormatDistanceValue(double km, bool includeKmSuffix)
        {
            string numStr = Math.Abs(km % 1) < 0.0001
                ? ((long)Math.Round(km)).ToString(CultureInfo.InvariantCulture)
                : km.ToString("0.##", CultureInfo.InvariantCulture);

            return includeKmSuffix ? $"{numStr} km" : numStr;
        }

        // Reset Form
        private void Button_Click_1(object? sender, RoutedEventArgs? e)
        {
            combo_line.Text = string.Empty;
            combo_From.Text = string.Empty;
            combo_To.Text = string.Empty;
            route.Text = string.Empty;
            combo_Vendor.Text = string.Empty;
            combo_BusType.Text = string.Empty;
            combo_Depot.Text = string.Empty;
            Stops.Clear();
            currentBus = null;
            isNew = true;
        }

        // Delete Selected / Clicked Stop Row
        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            StopData? targetStop = null;
            if (sender is FrameworkElement fe && fe.DataContext is StopData rowStop)
                targetStop = rowStop;
            else if (StopsDataGrid.SelectedItem is StopData selectedStop)
                targetStop = selectedStop;

            if (targetStop != null)
            {
                Stops.Remove(targetStop);
            }
        }

        // Insert Stop Below (Between 2 Stops Inline)
        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            int insertIndex = Stops.Count;

            if (sender is FrameworkElement fe && fe.DataContext is StopData rowStop)
            {
                int idx = Stops.IndexOf(rowStop);
                if (idx >= 0)
                    insertIndex = idx + 1;
            }
            else if (StopsDataGrid.SelectedIndex >= 0)
            {
                insertIndex = StopsDataGrid.SelectedIndex + 1;
            }

            var contextDay = (insertIndex > 0 && insertIndex <= Stops.Count)
                ? Stops[insertIndex - 1].Day
                : Stops.FirstOrDefault()?.Day;

            var newStop = new StopData
            {
                Station = "",
                Arrival = "",
                Departure = "",
                Distance = "",
                Day = string.IsNullOrWhiteSpace(contextDay) ? "Day 1" : contextDay,
                GUID = Guid.NewGuid().ToString()
            };

            if (insertIndex >= 0 && insertIndex <= Stops.Count)
                Stops.Insert(insertIndex, newStop);
            else
                Stops.Add(newStop);

            FocusStopRow(newStop);
        }

        // Drag and Drop
        private void StopsDataGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(null);
            var row = FindAncestor<DataGridRow>((DependencyObject)e.OriginalSource);
            if (row != null)
                draggedRow = row;
        }

        public static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current != null && !(current is T))
                current = VisualTreeHelper.GetParent(current);
            return current as T;
        }

        private void StopsDataGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && draggedRow != null)
            {
                Point currentPos = e.GetPosition(null);
                Vector diff = startPoint - currentPos;

                if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    DragDrop.DoDragDrop(draggedRow, draggedRow.Item, DragDropEffects.Move);
                }
            }
        }

        private void StopsDataGrid_Drop(object sender, DragEventArgs e)
        {
            var droppedData = e.Data.GetData(typeof(StopData)) as StopData;
            var target = FindAncestor<DataGridRow>((DependencyObject)e.OriginalSource)?.Item as StopData;

            if (droppedData == null || target == null || droppedData == target)
                return;

            int removedIdx = Stops.IndexOf(droppedData);
            int targetIdx = Stops.IndexOf(target);

            if (removedIdx == -1 || targetIdx == -1)
                return;

            if (removedIdx < targetIdx)
            {
                Stops.Insert(targetIdx + 1, droppedData);
                Stops.RemoveAt(removedIdx);
            }
            else
            {
                Stops.RemoveAt(removedIdx);
                Stops.Insert(targetIdx, droppedData);
            }
        }
    }
}
