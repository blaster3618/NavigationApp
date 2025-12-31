using NavigationApp.Models;
using NavigationApp.Services;
using System.Globalization;

namespace NavigationApp;

/// <summary>
/// True if string not empty.
/// </summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return !string.IsNullOrWhiteSpace(value as string);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// True if string empty.
/// </summary>
public class StringEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return string.IsNullOrWhiteSpace(value as string);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public partial class ManageTripsPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private List<TripRecord> _records = new();

    public ManageTripsPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRecordsAsync();
    }

    private async Task LoadRecordsAsync()
    {
        await _databaseService.Init();
        _records = await _databaseService.GetTripsAsync();
        TripsCollectionView.ItemsSource = _records;
        RecordCountLabel.Text = $"{_records.Count} point(s) captured";
    }

    private async void OnImageTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is TripRecord record && !string.IsNullOrEmpty(record.ImagePath))
        {
            // Image viewer
            var closeButton = new Button
            {
                Text = "Close",
                BackgroundColor = Color.FromArgb("#2979FF"),
                TextColor = Colors.White,
                CornerRadius = 8,
                Margin = new Thickness(0, 12, 0, 0)
            };

            var imageViewerPage = new ContentPage
            {
                BackgroundColor = Color.FromArgb("#000000"),
                Content = new Grid
                {
                    Children =
                    {
                        new Image
                        {
                            Source = record.ImagePath,
                            Aspect = Aspect.AspectFit,
                            VerticalOptions = LayoutOptions.Center,
                            HorizontalOptions = LayoutOptions.Center
                        },
                        new VerticalStackLayout
                        {
                            VerticalOptions = LayoutOptions.End,
                            Padding = new Thickness(20),
                            BackgroundColor = Color.FromArgb("#80000000"),
                            Children =
                            {
                                new Label { Text = $"Point: {record.TripId}", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                                new Label { Text = $"Lat: {record.Latitude:F6}° | Long: {record.Longitude:F6}°", FontSize = 14, TextColor = Colors.White },
                                new Label { Text = $"{record.Timestamp:MMM dd, yyyy HH:mm} ({record.TimeZone})", FontSize = 12, TextColor = Color.FromArgb("#9E9E9E") },
                                closeButton
                            }
                        }
                    }
                }
            };

            closeButton.Clicked += async (s, args) => await Navigation.PopModalAsync();
            await Navigation.PushModalAsync(imageViewerPage);
        }
    }

    private async void OnNavigateClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: TripRecord record })
        {
            var navPage = new NavigationModePage(record.Latitude, record.Longitude);
            await Navigation.PushAsync(navPage);
        }
    }

    private async void OnMapClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: TripRecord record })
        {
            try
            {
                var location = new Location(record.Latitude, record.Longitude);
                var options = new MapLaunchOptions { Name = record.TripId };
                await Map.Default.OpenAsync(location, options);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Could not open map: {ex.Message}", "OK");
            }
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: TripRecord record })
        {
            bool confirm = await DisplayAlert(
                "Delete Point",
                $"Delete point '{record.TripId}'?\nThis action cannot be undone.",
                "Delete",
                "Cancel");

            if (confirm)
            {
                // Remove image if exists
                if (!string.IsNullOrEmpty(record.ImagePath) && File.Exists(record.ImagePath))
                {
                    try { File.Delete(record.ImagePath); }
                    catch { /* ignore */ }
                }

                await _databaseService.DeleteTripAsync(record);
                await LoadRecordsAsync();
            }
        }
    }

    private static string Csv(string? s) => (s ?? string.Empty).Replace("\"", "\"\"");

    private async void OnExportClicked(object? sender, EventArgs e)
    {
        if (_records.Count == 0)
        {
            await DisplayAlert("No Data", "No points to export.", "OK");
            return;
        }

        try
        {
            // Build CSV
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("PointID,Latitude,Longitude,Timestamp,TimeZone,Description");

            foreach (var record in _records)
            {
                var lat = record.Latitude.ToString("G", CultureInfo.InvariantCulture);
                var lon = record.Longitude.ToString("G", CultureInfo.InvariantCulture);
                csv.AppendLine($"\"{Csv(record.TripId)}\",{lat},{lon},\"{record.Timestamp:yyyy-MM-dd HH:mm:ss}\",\"{Csv(record.TimeZone)}\",\"{Csv(record.Description)}\"");
            }

            // Save file
            string fileName = $"survey_points_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
            await File.WriteAllTextAsync(filePath, csv.ToString());

            // Share file
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Export Survey Points",
                File = new ShareFile(filePath)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Export Error", ex.Message, "OK");
        }
    }
}
