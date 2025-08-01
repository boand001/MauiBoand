using Microsoft.Maui.Networking;
using System.Text;
using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions;

namespace MauiBoand.Services
{
    public class BluetoothPrinterService : IBluetoothPrinterService
    {
        private IConnectivity _connectivity;
        private IBluetoothLE _bluetoothLE;
        private IAdapter _bluetoothAdapter;
        private IDevice? _connectedDevice;
        private bool _isConnected;

        public BluetoothPrinterService(IConnectivity connectivity)
        {
            _connectivity = connectivity;
            _bluetoothLE = CrossBluetoothLE.Current;
            _bluetoothAdapter = CrossBluetoothLE.Current.Adapter;
            _isConnected = false;
        }

        public bool IsConnected => _isConnected;
        public string ConnectedDeviceName => _connectedDevice?.Name ?? string.Empty;

        public async Task<List<string>> GetPairedDevicesAsync()
        {
            var devices = new List<string>();

            try
            {
                // Check permissions
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                        return devices;
                }

                // Check if Bluetooth is on
                if (!_bluetoothLE.IsOn)
                {
                    return devices;
                }

                // Get paired devices
                await _bluetoothAdapter.StartScanningForDevicesAsync();
                var scannedDevices = _bluetoothAdapter.DiscoveredDevices;
                devices.AddRange(scannedDevices.Select(d => d.Name));
                await _bluetoothAdapter.StopScanningForDevicesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPairedDevices Error: {ex.Message}");
            }

            return devices;
        }

        public async Task<bool> ConnectToPrinterAsync(string deviceName)
        {
            try
            {
                if (_isConnected)
                {
                    await DisconnectAsync();
                }

                await _bluetoothAdapter.StartScanningForDevicesAsync();
                var device = _bluetoothAdapter.DiscoveredDevices.FirstOrDefault(d => d.Name == deviceName);
                await _bluetoothAdapter.StopScanningForDevicesAsync();

                if (device == null)
                    return false;

                // Connect to device
                await _bluetoothAdapter.ConnectToDeviceAsync(device);
                _connectedDevice = device;
                _isConnected = true;

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connect Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> PrintAsync(string content)
        {
            if (!_isConnected || _connectedDevice == null)
                return false;

            try
            {
                // Find printer service and characteristic
                var services = await _connectedDevice.GetServicesAsync();
                var printerService = services.FirstOrDefault(); // You'll need to know your printer's specific service UUID
                if (printerService == null) return false;

                var characteristics = await printerService.GetCharacteristicsAsync();
                var writeCharacteristic = characteristics.FirstOrDefault(); // You'll need to know your printer's specific characteristic UUID
                if (writeCharacteristic == null) return false;

                // Convert text to bytes
                byte[] bytes = Encoding.UTF8.GetBytes(content);
                
                // Add printer control codes
                var printBytes = new List<byte>();
                printBytes.AddRange(new byte[] { 0x1B, 0x40 }); // Initialize printer
                printBytes.AddRange(bytes);
                printBytes.AddRange(new byte[] { 0x0A, 0x0A, 0x0A }); // Line feeds
                printBytes.Add(0x1D); // Cut paper command
                printBytes.Add(0x56);
                printBytes.Add(0x00);

                // Send to printer
                await writeCharacteristic.WriteAsync(printBytes.ToArray());

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Print Error: {ex.Message}");
                return false;
            }
        }

        public async Task DisconnectAsync()
        {
            if (_connectedDevice != null)
            {
                try
                {
                    await _bluetoothAdapter.DisconnectDeviceAsync(_connectedDevice);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Disconnect Error: {ex.Message}");
                }
                finally
                {
                    _connectedDevice = null;
                    _isConnected = false;
                }
            }
        }
    }
}

