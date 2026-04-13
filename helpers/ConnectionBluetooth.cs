using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InTheHand.Net.Bluetooth;
using InTheHand.Net;
using InTheHand.Net.Sockets;
using System.Globalization;

namespace RobotAppBluetooth.helpers
{
    public class ConenctionBluetooth
    {
        #region PrivateVariables
        private BluetoothClient? _bluetoothClient;
        private Stream? _bluetoothStream;
        private bool connectionResult;
        #endregion

        #region EstablishConnection
        public async Task<bool> EnsureConnectionAsync(string deviceAddress) 
        {
            try
            {
                _bluetoothClient = new BluetoothClient();
                var address = BluetoothAddress.Parse(deviceAddress);

                var serviceClass = BluetoothService.SerialPort;

                await Task.Run(() =>
                {
                    _bluetoothClient.Connect(address, serviceClass);

                });

                _bluetoothStream = _bluetoothClient.GetStream();

                //Validar conexiones
                if (_bluetoothStream == null || !_bluetoothStream.CanWrite || !_bluetoothStream.CanRead)
                {
                    connectionResult = false;
                    return false;
                }


                connectionResult =true;
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }



        }
        #endregion

        #region SendInformation
        public async Task sendInformationAsync(String? data) 
        {
            try
            {

                if (_bluetoothStream == null || !connectionResult)
                {
                    //throw new InvalidOperationException("¡¡ There is no Bluetooth connection !!");
                    await App.Current.MainPage.DisplayAlert("Bluetooth", "¡¡ No existe conexión, intenta másn tarde !!", "Ok");

                    return;
                }

                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(data ?? "");

                await _bluetoothStream.WriteAsync(buffer, 0, buffer.Length);

                await _bluetoothStream.FlushAsync();
            }
            catch (Exception err) 
            {
                await App.Current.MainPage.DisplayAlert("Bluetooth", $"Error al enviar datos: {err.Message}", "Ok");
            }
        }

        #endregion

        #region CloseConnection
        public void CloseConnection() 
        {
            _bluetoothStream?.Close();
            _bluetoothClient?.Close();
        }

        #endregion


    }
}
