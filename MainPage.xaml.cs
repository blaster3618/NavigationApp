using NavigationApp.Models;
using NavigationApp.Services;

namespace NavigationApp;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private IDispatcherTimer? _timestampTimer;
    private IDispatcherTimer? _locationRefreshTimer;
    private IDispatcherTimer? _pulsingTimer;
    private int _secondsUntilRefresh = 300; // 5 minutes
    private double? _currentLatitude;
    private double? _currentLongitude;
    private double? _currentAccuracy;
    private double? _currentAltitude;
    private double? _currentSpeed;
    private bool _pulseState = true;
    private double _currentHeading = 0;

    public MainPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await InitializeAsync();
        StartTimestampTimer();
        StartLocationRefreshTimer();
        StartPulsingAnimation();
        StartCompass();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timestampTimer?.Stop();
        _locationRefreshTimer?.Stop();
        _pulsingTimer?.Stop();
        StopCompass();
    }

    private async Task InitializeAsync()
    {
        await _databaseService.Init();
        await FetchGeolocationAsync();
        CheckNetworkConnectivity();
        UpdateTimestamp();
    }

    private void StartTimestampTimer()
    {
        _timestampTimer = Dispatcher.CreateTimer();
        _timestampTimer.Interval = TimeSpan.FromSeconds(1);
        _timestampTimer.Tick += (s, e) => UpdateTimestamp();
        _timestampTimer.Start();
    }

    private void StartPulsingAnimation()
    {
        _pulsingTimer = Dispatcher.CreateTimer();
        _pulsingTimer.Interval = TimeSpan.FromMilliseconds(800);
        _pulsingTimer.Tick += (s, e) => AnimatePulse();
        _pulsingTimer.Start();
    }

    private void AnimatePulse()
    {
        _pulseState = !_pulseState;
        double targetOpacity = _pulseState ? 1.0 : 0.3;

        GpsPulsingDot.FadeTo(targetOpacity, 400, Easing.SinInOut);

        if (NetworkStatusLabel.TextColor == Color.FromArgb("#00E676"))
        {
            NetworkPulsingDot.FadeTo(targetOpacity, 400, Easing.SinInOut);
        }
    }

    #region Compass/Magnetometer

    private void StartCompass()
    {
        try
        {
            if (Compass.Default.IsSupported)
            {
                Compass.Default.ReadingChanged += Compass_ReadingChanged;
                Compass.Default.Start(SensorSpeed.UI);
            }
            else
            {
                HeadingLabel.Text = "N/A";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Compass error: {ex.Message}");
            HeadingLabel.Text = "N/A";
        }
    }

    private void StopCompass()
    {
        try
        {
            if (Compass.Default.IsSupported)
            {
                Compass.Default.Stop();
                Compass.Default.ReadingChanged -= Compass_ReadingChanged;
            }
        }
        catch { /* Ignore errors when stopping */ }
    }

    private void Compass_ReadingChanged(object? sender, CompassChangedEventArgs e)
    {
        _currentHeading = e.Reading.HeadingMagneticNorth;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            HeadingLabel.Text = $"{_currentHeading:F0} deg";
            CompassNeedle.Rotation = -_currentHeading;
        });
    }

    #endregion

    private void StartLocationRefreshTimer()
    {
        _secondsUntilRefresh = 300;
        _locationRefreshTimer = Dispatcher.CreateTimer();
        _locationRefreshTimer.Interval = TimeSpan.FromSeconds(1);
        _locationRefreshTimer.Tick += async (s, e) => await OnLocationRefreshTick();
        _locationRefreshTimer.Start();
        UpdateRefreshStatusLabel();
    }

    private async Task OnLocationRefreshTick()
    {
        _secondsUntilRefresh--;

        if (_secondsUntilRefresh <= 0)
        {
            _secondsUntilRefresh = 300;
            await FetchGeolocationAsync();
            CheckNetworkConnectivity();
        }

        UpdateRefreshStatusLabel();
    }

    private void UpdateRefreshStatusLabel()
    {
        int minutes = _secondsUntilRefresh / 60;
        int seconds = _secondsUntilRefresh % 60;
        RefreshStatusLabel.Text = $"{minutes}:{seconds:D2}";
    }

    private async void OnManualRefreshClicked(object? sender, EventArgs e)
    {
        _secondsUntilRefresh = 300;
        RefreshStatusLabel.Text = "...";
        ManualRefreshButton.IsEnabled = false;

        await FetchGeolocationAsync();
        CheckNetworkConnectivity();

        ManualRefreshButton.IsEnabled = true;
        UpdateRefreshStatusLabel();
    }

    private string GetUtcOffsetString()
    {
        TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.Now);
        string sign = offset >= TimeSpan.Zero ? "+" : "-";
        return $"UTC{sign}{Math.Abs(offset.Hours):00}:{Math.Abs(offset.Minutes):00}";
    }

    private void UpdateTimestamp()
    {
        DateTime now = DateTime.Now;
        DateLabel.Text = now.ToString("dddd, MMMM dd, yyyy");
        TimeLabel.Text = now.ToString("hh:mm:ss tt");
        TimeZoneLabel.Text = GetUtcOffsetString();
    }

    private async Task FetchGeolocationAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location != null)
            {
                _currentLatitude = location.Latitude;
                _currentLongitude = location.Longitude;
                _currentAccuracy = location.Accuracy;
                _currentAltitude = location.Altitude;

                LatitudeLabel.Text = $"{location.Latitude:F6} deg";
                LongitudeLabel.Text = $"{location.Longitude:F6} deg";

                // Accuracy
                if (location.Accuracy.HasValue)
                {
                    AccuracyLabel.Text = $"+/- {location.Accuracy.Value:F1} m";
                    AccuracyLabel.TextColor = location.Accuracy.Value <= 5
                        ? Color.FromArgb("#00E676")
                        : Color.FromArgb("#FF9100");
                }
                else
                {
                    AccuracyLabel.Text = "+/- -- m";
                    AccuracyLabel.TextColor = Color.FromArgb("#9E9E9E");
                }

                // Elevation
                if (location.Altitude.HasValue)
                {
                    ElevationLabel.Text = $"{location.Altitude.Value:F0} m";
                }
                else
                {
                    ElevationLabel.Text = "--- m";
                }

                // Speed (m/s to km/h)
                if (location.Speed.HasValue && location.Speed.Value >= 0)
                {
                    _currentSpeed = location.Speed.Value * 3.6;
                    SpeedLabel.Text = $"{_currentSpeed:F1}";
                }
                else
                {
                    _currentSpeed = 0;
                    SpeedLabel.Text = "0.0";
                }
            }
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Error", "GPS is not supported on this device.", "OK");
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlert("Error", "Please enable GPS/Location services.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Permission Required", "Location permission is required.", "OK");
        }
        catch (Exception ex)
        {
            LatitudeLabel.Text = "Error";
            LongitudeLabel.Text = "Error";
            System.Diagnostics.Debug.WriteLine($"Geolocation Error: {ex.Message}");
        }
    }

    private void CheckNetworkConnectivity()
    {
        var current = Connectivity.Current.NetworkAccess;
        var profiles = Connectivity.Current.ConnectionProfiles;

        if (current == NetworkAccess.Internet)
        {
            if (profiles.Contains(ConnectionProfile.WiFi))
            {
                NetworkStatusLabel.Text = "WiFi";
                NetworkStatusLabel.TextColor = Color.FromArgb("#00E676");
            }
            else if (profiles.Contains(ConnectionProfile.Cellular))
            {
                NetworkStatusLabel.Text = "Cellular";
                NetworkStatusLabel.TextColor = Color.FromArgb("#00E676");
            }
            else
            {
                NetworkStatusLabel.Text = "Online";
                NetworkStatusLabel.TextColor = Color.FromArgb("#00E676");
            }
        }
        else
        {
            NetworkStatusLabel.Text = "No Signal";
            NetworkStatusLabel.TextColor = Color.FromArgb("#FF9100");
        }
    }

    private async void OnCapturePointClicked(object? sender, EventArgs e)
    {
        if (_currentLatitude == null || _currentLongitude == null)
        {
            await DisplayAlert("No Location", "Please wait for GPS coordinates before capturing.", "OK");
            return;
        }

        // Prompt for Site/Point ID
        string? pointId = await DisplayPromptAsync(
            "Capture Point",
            "Enter Point ID:",
            placeholder: "e.g., PT-001",
            maxLength: 20,
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(pointId))
        {
            await DisplayAlert("Cancelled", "Point capture cancelled.", "OK");
            return;
        }

        // Validate Point ID
        if (!System.Text.RegularExpressions.Regex.IsMatch(pointId, @"^[a-zA-Z0-9\-_]+$"))
        {
            await DisplayAlert("Invalid ID", "Point ID can only contain letters, numbers, hyphens, and underscores.", "OK");
            return;
        }

        // Prompt for Description
        string? description = await DisplayPromptAsync(
            "Point Description",
            "Enter description (optional):",
            placeholder: "e.g., Corner marker",
            maxLength: 200,
            keyboard: Keyboard.Text);

        // Optional Image Capture
        string imagePath = string.Empty;
        string imageChoice = await DisplayActionSheet(
            "Attach Photo?",
            "Skip",
            null,
            "Take Photo",
            "Choose from Gallery");

        if (imageChoice == "Take Photo" || imageChoice == "Choose from Gallery")
        {
            imagePath = await PickOrCaptureImageAsync(imageChoice == "Take Photo");
        }

        // Create and save the record
        var tripRecord = new TripRecord
        {
            TripId = pointId,
            Latitude = _currentLatitude.Value,
            Longitude = _currentLongitude.Value,
            Accuracy = _currentAccuracy,
            Altitude = _currentAltitude,
            Timestamp = DateTime.Now,
            Description = description ?? string.Empty,
            TimeZone = GetUtcOffsetString(),
            ImagePath = imagePath
        };

        try
        {
            await _databaseService.SaveTripAsync(tripRecord);
            await DisplayAlert("Point Captured",
                $"Point ID: {pointId}\nLat: {_currentLatitude:F6} deg\nLong: {_currentLongitude:F6} deg",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save: {ex.Message}", "OK");
        }
    }

    private async Task<string> PickOrCaptureImageAsync(bool useCamera)
    {
        try
        {
            FileResult? photo;

            if (useCamera)
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlert("Error", "Camera not supported on this device.", "OK");
                    return string.Empty;
                }
                photo = await MediaPicker.Default.CapturePhotoAsync();
            }
            else
            {
                photo = await MediaPicker.Default.PickPhotoAsync();
            }

            if (photo == null)
                return string.Empty;

            // Save to app data directory
            string fileName = $"point_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

            using var sourceStream = await photo.OpenReadAsync();
            using var destStream = File.OpenWrite(localPath);
            await sourceStream.CopyToAsync(destStream);

            return localPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Image capture error: {ex.Message}");
            return string.Empty;
        }
    }

    private async void OnManageSitesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ManageTripsPage());
    }
}
