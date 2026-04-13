using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.ApplicationModel;
using RobotAppBluetooth.helpers;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;


namespace RobotAppBluetooth
{

    public partial class MainPage : ContentPage,INotifyPropertyChanged
    {
        #region PrivateVariables
        private ConenctionBluetooth _conn;
        private bool? connectionResult;
        HttpClient client = new HttpClient();
        string temperatureText = "--°C";
        string url = "http://192.168.0.10:5126/api/Temperature/latest";
        string macAddress = "00:20:08:00:18:7E";
        //private Color? backGroundColor;

        public string TemperatureText
        {
            get => temperatureText;
            set
            {
                temperatureText = value;
                OnPropertyChanged();
            }
        }

        #endregion


        #region Initialize
        public MainPage()
        {
            InitializeComponent();
            _conn = new ConenctionBluetooth();

            //Binding del temperature
            BindingContext = this;
            StartTemperatureUpdater();

        }
        #endregion

        #region JoyStickRegion
        private void MovementClicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            var movement = (TypeOfMovement)boton.CommandParameter;

            switch (movement)
            {
                case TypeOfMovement.Forward:
                    Console.WriteLine("¡¡ Moving Robot Forward !!");
                    sendInformation("0");
                    break;

                case TypeOfMovement.Backward:
                    Console.WriteLine("!! Moving Robot Backward");
                    sendInformation("2");
                    break;

                case TypeOfMovement.Left:
                    Console.WriteLine("!! Moving Robot to Left ¡¡");
                    sendInformation("1");
                    break;

                case TypeOfMovement.Right:
                    Console.WriteLine("!! Moving Robot to Right ¡¡");
                    sendInformation("3");
                    break;

                default:
                    Console.WriteLine("¡¡ Error Try Again !!");
                    break;
            }


        }


        #endregion

        #region BluetoothConnection
        private async void ConnectionClicked(object? sender, EventArgs e)
        {

            try
            {
                //Se comprueba permisos de bluetooth
                bool permision = await CheckBluetoothPermission();

                if (!permision)
                {
                    await DisplayAlert("Bluetooth", "¡¡ Bluetooth is not authorized !!", "Ok");
                    return;
                }


                //Se comprueba que no exista conexion actual
                if (connectionResult ?? false)
                {
                    await DisplayAlert("Bluetooth", "¡¡ Proceeding to disconnect robot !!", "Ok");
                    _conn.CloseConnection();

                    //Se cambia texto al original del boton
                    buttonStatus.Text = "Connect";

                    //Se cambia texto de la label de estatus
                    StatusLabel.Text = "Disconnected";
                    StatusLabel.SetAppThemeColor(
                           Label.TextColorProperty,
                           Color.FromArgb("#6B7280"),
                           Color.FromArgb("#9CA3AF")
                       );

                    //Se limpia el estatusResult
                    connectionResult = false;

                    //Se quita el texto de la MacAddress
                    AddressLabel.Text = "";
                    AddressLabel.IsVisible = false;

                }
                else
                {

                    //Se cambia color del background grid
                    //backGroundColor = this.BackgroundColor;
                    //ContentBackGround.BackgroundColor = Color.FromArgb("#80000000");

                    //Se carga animacion de espera mientas da respuesta el await
                    LoadingOverlay.IsVisible = true;
                    buttonStatus.IsEnabled = false;

                    //Se bloque botones del joystick
                    Backward.IsEnabled = false;
                    Forward.IsEnabled=false;
                    Left.IsEnabled = false;
                    Right.IsEnabled = false;

                    string deviceAddress = macAddress;
                    bool connected = await _conn.EnsureConnectionAsync(deviceAddress);

                    connectionResult = connected;

                    if (connected)
                    {
                        await DisplayAlert("Bluetooth", "Bluetooth connected", "Ok");

                        //Se cambia texto de la label de estatus
                        StatusLabel.Text = "Connected";
                        StatusLabel.TextColor = Color.FromArgb("#22C55E");


                        //Se cambia el texto del boton de estatus
                        buttonStatus.Text = "Disconnect";

                        //Se coloca la MacAddress de la conexion
                        AddressLabel.Text=deviceAddress;
                        AddressLabel.IsVisible = true;
                        
                    }
                    else
                    {
                        await DisplayAlert("Bluetooth", "Error try again", "Ok");
                    }

                }

            }
            catch (Exception ex)
            {
                StatusLabel.Text = "Error !!";
                StatusLabel.TextColor = Color.FromArgb("#EF4444");
                await DisplayAlert("Bluetooth",$"Error: {ex}","Ok");

            }
            finally 
            {
                LoadingOverlay.IsVisible = false;
                buttonStatus.IsEnabled = true;
                /*ContentBackGround.SetAppThemeColor(
                    VisualElement.BackgroundColorProperty,
                    Color.FromArgb("#F3F4F6"),
                    Color.FromArgb("#1C1C1E")
                );*/


                Backward.IsEnabled = true;
                Forward.IsEnabled = true;
                Left.IsEnabled = true;
                Right.IsEnabled = true;
            }
            

        }




        #endregion

        #region BluetoothPermission
        private async Task<bool> CheckBluetoothPermission()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();

            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.Bluetooth>();

            return status == PermissionStatus.Granted;
        }

        #endregion

        #region SendData
        private async void sendInformation(string param)
        {
            if (connectionResult ?? false)
                await _conn.sendInformationAsync(param);

        }



        #endregion

        #region GetTemperature
        async Task GetLatestTemperature()
        {
            try
            {
                var response = await client.GetStringAsync(url);

                if (decimal.TryParse(response, out decimal value))
                {
                    TemperatureText = $"{value:F1} °C";
                }
            }
            catch(Exception err)
            {
                TemperatureText = "-- °C";
                Console.WriteLine(err);
            }
        }

        #endregion

        #region UpdateTemperature
        void StartTemperatureUpdater()
        {
            Device.StartTimer(TimeSpan.FromSeconds(3), () =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await GetLatestTemperature();
                });

                return true;
            });
        }

        #endregion

        #region Settings
        private async void SettingsClicked(object sender, EventArgs e)
        {
            SettingsResult result = null;

            // Caso 1: conexión activa
            if (connectionResult == true)
            {
                await DisplayAlert("Settings",
                    "It is required to disconnect the actual bluetooth connection",
                    "Ok");
                return;
            }

            // Caso 2 y 3: false o null → se abre popup
            var popup = new SettingsPopup();
            popup.SetAppThemeColor(
                    VisualElement.BackgroundColorProperty,
                    Color.FromArgb("#FFFFFF"),
                    Color.FromArgb("#2C2C2E"));

            result = await this.ShowPopupAsync(popup) as SettingsResult;


            if (result != null)
            {
                bool macChanged = !string.IsNullOrWhiteSpace(result.MacAddress)
                                  && result.MacAddress != macAddress;

                bool urlChanged = !string.IsNullOrWhiteSpace(result.ApiUrl)
                                  && result.ApiUrl != url;

                if (macChanged)
                    macAddress = result.MacAddress;

                if (urlChanged)
                    url = result.ApiUrl;

                if (macChanged || urlChanged)
                    await DisplayAlert("Settings", "Configuration updated", "OK");
                else
                    await DisplayAlert("Settings", "No changes were made", "OK");
            }
        }


        #endregion

        #region Dashboard
        private async void DashboardClicked(object sender, EventArgs e)
        {
            var popup = new DashboardPopup();
            await this.ShowPopupAsync(popup);
        }

        #endregion


    }



    #region Movements

    public enum TypeOfMovement
    {
        Forward = 1,
        Backward = 2,
        Left = 3,
        Right = 4,
        Default=6

    }

    #endregion


}
