using CommunityToolkit.Maui.Views;
using Microsoft.Maui;
using System.Formats.Tar;

namespace RobotAppBluetooth;

public partial class SettingsPopup : Popup
{
    public SettingsPopup()
    {
        InitializeComponent();

    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        // Retorna un objeto con los valores ingresados
        Close(new SettingsResult
        {
            MacAddress = string.IsNullOrWhiteSpace(MacEntry.Text) ? null : MacEntry.Text,
            ApiUrl = string.IsNullOrWhiteSpace(ApiEntry.Text) ? null : ApiEntry.Text
        });
    }
}

public class SettingsResult
{
    public string? MacAddress { get; set; }
    public string? ApiUrl { get; set; }
}

