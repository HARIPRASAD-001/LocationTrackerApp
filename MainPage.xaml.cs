using LocationTrackerApp.Models;
using LocationTrackerApp.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;

namespace LocationTrackerApp;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly LocationService _location;

    public MainPage()
    {
        InitializeComponent();

        _db = new DatabaseService();
        _location = new LocationService();

        // STEP 12: AUTO TRACKING TIMER (every 30 seconds)
        Dispatcher.StartTimer(
            TimeSpan.FromSeconds(30),
            () =>
            {
                MainThread.BeginInvokeOnMainThread(
                    async () =>
                    {
                        var loc = await _location.GetCurrentLocation();

                        if (loc != null)
                        {
                            await _db.SaveLocation(
                                new LocationRecord
                                {
                                    Latitude = loc.Latitude,
                                    Longitude = loc.Longitude,
                                    Timestamp = DateTime.Now
                                });
                        }
                    });

                return true; // keeps timer running
            });
    }

    // BUTTON 1: MANUAL LOCATION TRACKING
    private async void TrackLocation_Clicked(object sender, EventArgs e)
    {
        var location = await _location.GetCurrentLocation();

        if (location == null)
            return;

        await _db.SaveLocation(new LocationRecord
        {
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            Timestamp = DateTime.Now
        });

        await DisplayAlert("Saved", "Location stored successfully", "OK");
    }

    // BUTTON 2: SHOW HEAT MAP
    private async void ShowHeatMap_Clicked(object sender, EventArgs e)
    {
        var locations = await _db.GetLocations();

        map.Pins.Clear();

        foreach (var item in locations)
        {
            DrawHeatPoint(item.Latitude, item.Longitude);
        }
    }

    // STEP 11: HEAT MAP IMPLEMENTATION
    private void DrawHeatPoint(double lat, double lon)
		{
			for (int i = 0; i < 5; i++)
			{
				var pin = new Pin
				{
					Label = "Heat Point",
					Location = new Location(
						lat + (i * 0.00005),
						lon + (i * 0.00005))
				};

				map.Pins.Add(pin);
			}
		}
}
