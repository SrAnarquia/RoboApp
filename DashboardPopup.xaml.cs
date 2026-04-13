using CommunityToolkit.Maui.Views;
using Microcharts;
using System.Text.Json;
using SkiaSharp;
using System.Text.Json.Serialization;
using SkiaSharp.Views.Maui;

namespace RobotAppBluetooth;

public partial class DashboardPopup : Popup
{
    #region PrivateVariables

    private List<ChartEntry> _entries = new();
    private LineChart _chart;

    private HttpClient _client = new HttpClient();
    private DateTime? _lastDate;

    private bool _isRunning = true;

    string url = "http://192.168.0.10:5126/api/Temperature/trend";

    private bool IsDark =>
    App.Current?.RequestedTheme == AppTheme.Dark;

    private SKColor ChartBackground =>
        IsDark ? SKColor.Parse("#2C2C2E") : SKColors.White;

    private SKColor LabelColor =>
        IsDark ? SKColors.White : SKColors.Black;

    private SKColor LineColor =>
        IsDark ? SKColor.Parse("#60A5FA") : SKColor.Parse("#4F46E5");
    #endregion

    #region Initialize
    public DashboardPopup()
    {
        InitializeComponent();
        LoadTrend();
        StartDashBoardUpdater();
    }
    #endregion

    #region LoadTrend
    private async Task LoadTrend()
    {
        try
        {
            //HttpClient client = new HttpClient();

            var json = await _client.GetStringAsync(url);

            var data = JsonSerializer.Deserialize<List<SerieTrend>>(json);

            // Validate data
            if (data == null || data.Count == 0)
            {
                ShowError();
                return;
            }

            // Clear previous entries
            _entries.Clear();

            // Fill entries with ordered data

            foreach (var item in data.OrderBy(v => v.Date))
            {
                float value = (float)(item.Value ?? 0);

                _entries.Add(new ChartEntry(value)
                {
                    Label = item.Date?.ToString("hh:mm:ss") ?? "",
                    ValueLabel = $"{value:F2}°C",
                    Color = LineColor,
                    ValueLabelColor = LabelColor
                });
            }

            // Validate entries
            if (_entries.Count == 0)
            {
                ShowError();
                return;
            }

            // Calculate min and max values for scaling
            float min = _entries.Min(e => e.Value ?? 0f);
            float max = _entries.Max(e => e.Value ?? 0f);

            float margin = (max - min) * 0.2f;
            if (margin == 0)
                margin = 1f;

            // Create chart only once
            if (_chart == null)
            {
                _chart = new LineChart
                {
                    Entries = _entries,
                    LineMode = LineMode.Spline,
                    LineSize = 4,
                    PointMode = PointMode.Circle,
                    PointSize = 8,
                    LabelTextSize = 14,
                    ValueLabelOrientation = Orientation.Horizontal,
                    ValueLabelOption = ValueLabelOption.TopOfElement,
                    LabelColor = LabelColor,
                    BackgroundColor = ChartBackground,
                    MinValue = min - margin,
                    MaxValue = max + margin,
                    Margin = 30
                };

                TrendChart.Chart = _chart;
            }
            else
            {
                // Update existing chart without recreating it
                _chart.Entries = _entries;
                _chart.MinValue = min - margin;
                _chart.MaxValue = max + margin;

                TrendChart.InvalidateSurface();
            }
        }
        catch (Exception)
        {
            ShowError();
        }
    }
    #endregion

    #region ShowError
    private void ShowError()
    {
        TrendChart.IsVisible = false;
        ErrorLabel.IsVisible = true;
    }
    #endregion

    #region DashboardUpdate
    private void StartDashBoardUpdater()
    {
        Device.StartTimer(TimeSpan.FromSeconds(5), () =>
        {
            if (!_isRunning) return false;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await LoadTrend(); 
            });

            return true;
        });
    }

    /*
    private void StartDashBoardUpdater()
    {
        Device.StartTimer(TimeSpan.FromSeconds(5), () =>
        {
            if (!_isRunning) return false;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                //await AddLatestPoint(); 
                await LoadTrend();
            });

            return true;
        });
    
    }*/

    #endregion

    #region AddLatestPoint
    /*
    private async Task AddLatestPoint()
    {
        try
        {
            // Prevent crash if chart is not initialized yet
            if (_chart == null) return;

            var json = await _client.GetStringAsync(url);

            var data = JsonSerializer.Deserialize<List<SerieTrend>>(json);

            // Validate data
            if (data == null || data.Count == 0)
                return;

            // Get latest point
            var last = data.OrderBy(v => v.Date).Last();

            // Avoid duplicates
            if (_lastDate != null && last.Date <= _lastDate)
                return;

            _lastDate = last.Date;

            float value = (float)(last.Value ?? 0);

            var entry = new ChartEntry(value)
            {
                Label = last.Date?.ToString("hh:mm:ss") ?? "",
                ValueLabel = $"{value:F1}°C",
                Color = LineColor,
                ValueLabelColor = LabelColor
            };

            // Add new point
            _entries.Add(entry);

            // Keep only last 20 points (sliding window)
            if (_entries.Count > 20)
                _entries.RemoveAt(0);

            // Recalculate chart bounds dynamically
            float min = _entries.Min(e => e.Value ?? 0f);
            float max = _entries.Max(e => e.Value ?? 0f);

            float margin = (max - min) * 0.2f;
            if (margin == 0)
                margin = 1f;

            // Update chart without recreating
            _chart.Entries = _entries;
            _chart.MinValue = min - margin;
            _chart.MaxValue = max + margin;

            TrendChart.InvalidateSurface();
        }
        catch
        {
            // Silent fail (you can log if needed)
        }
    }
    */
    #endregion


}

#region SerieTrendClass
public class SerieTrend
{
    [JsonPropertyName("value")]
    public decimal? Value { get; set; }

    [JsonPropertyName("date")]
    public DateTime? Date { get; set; }
}
#endregion