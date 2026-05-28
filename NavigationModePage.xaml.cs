namespace NavigationApp;

public partial class NavigationModePage : ContentPage
{
    private double _targetLatitude;
    private double _targetLongitude;
    private double _currentLatitude;
    private double _currentLongitude;
    private double _currentHeading;
    private IDispatcherTimer? _updateTimer;

    public NavigationModePage(double targetLat, double targetLon)
    {
        InitializeComponent();
        _targetLatitude = targetLat;
        _targetLongitude = targetLon;

        DestinationLabel.Text = $"{targetLat:F6} deg, {targetLon:F6} deg";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        StartNavigation();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopNavigation();
    }

    private void StartNavigation()
    {
        try
        {
            if (Compass.Default.IsSupported)
            {
                Compass.Default.ReadingChanged += Compass_ReadingChanged;
                Compass.Default.Start(SensorSpeed.UI);
            }
        }
        catch { }

        _updateTimer = Dispatcher.CreateTimer();
        _updateTimer.Interval = TimeSpan.FromSeconds(1);
        _updateTimer.Tick += async (s, e) => await UpdateNavigationAsync();
        _updateTimer.Start();
    }

    private void StopNavigation()
    {
        _updateTimer?.Stop();
        
        try
        {
            if (Compass.Default.IsSupported)
            {
                Compass.Default.Stop();
                Compass.Default.ReadingChanged -= Compass_ReadingChanged;
            }
        }
        catch { }
    }

    private void Compass_ReadingChanged(object? sender, CompassChangedEventArgs e)
    {
        _currentHeading = e.Reading.HeadingMagneticNorth;
        UpdateArrowRotation();
    }

    private async Task UpdateNavigationAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(5));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location != null)
            {
                _currentLatitude = location.Latitude;
                _currentLongitude = location.Longitude;

                // Calculate distance
                double distance = CalculateDistance(_currentLatitude, _currentLongitude, _targetLatitude, _targetLongitude);
                
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (distance >= 1000)
                    {
                        DistanceLabel.Text = $"{distance / 1000:F2}";
                        DistanceUnitLabel.Text = "km";
                    }
                    else
                    {
                        DistanceLabel.Text = $"{distance:F0}";
                        DistanceUnitLabel.Text = "m";
                    }

                    double bearing = CalculateBearing(_currentLatitude, _currentLongitude, _targetLatitude, _targetLongitude);
                    BearingLabel.Text = $"{bearing:F0} deg";

                    if (location.Speed.HasValue && location.Speed.Value >= 0)
                    {
                        double speedKmh = location.Speed.Value * 3.6;
                        SpeedLabel.Text = $"{speedKmh:F1} km/h";
                    }
                    else
                    {
                        SpeedLabel.Text = "0.0 km/h";
                    }

                    UpdateArrowRotation();
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Navigation update error: {ex.Message}");
        }
    }

    private void UpdateArrowRotation()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            double bearing = CalculateBearing(_currentLatitude, _currentLongitude, _targetLatitude, _targetLongitude);
            double arrowRotation = bearing - _currentHeading;
            DirectionArrow.Rotation = arrowRotation;
        });
    }

    /// <summary>Haversine distance calculation</summary>
    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double EarthRadiusMeters = 6371000;

        double lat1Rad = lat1 * Math.PI / 180;
        double lat2Rad = lat2 * Math.PI / 180;
        double deltaLat = (lat2 - lat1) * Math.PI / 180;
        double deltaLon = (lon2 - lon1) * Math.PI / 180;

        double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusMeters * c;
    }

    /// <summary>Bearing from point 1 to point 2</summary>
    private double CalculateBearing(double lat1, double lon1, double lat2, double lon2)
    {
        double lat1Rad = lat1 * Math.PI / 180;
        double lat2Rad = lat2 * Math.PI / 180;
        double deltaLon = (lon2 - lon1) * Math.PI / 180;

        double y = Math.Sin(deltaLon) * Math.Cos(lat2Rad);
        double x = Math.Cos(lat1Rad) * Math.Sin(lat2Rad) -
                   Math.Sin(lat1Rad) * Math.Cos(lat2Rad) * Math.Cos(deltaLon);

        double bearingRad = Math.Atan2(y, x);
        double bearingDeg = bearingRad * 180 / Math.PI;

        // Normalize to 0-360
        return (bearingDeg + 360) % 360;
    }

    private async void OnStopNavigationClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
