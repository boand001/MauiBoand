namespace MauiBoand.Services
{
    public interface IBluetoothPrinterService
    {
        Task<List<string>> GetPairedDevicesAsync();
        Task<bool> ConnectToPrinterAsync(string deviceName);
        Task<bool> PrintAsync(string content);
        Task DisconnectAsync();
        bool IsConnected { get; }
        string ConnectedDeviceName { get; }
    }
}