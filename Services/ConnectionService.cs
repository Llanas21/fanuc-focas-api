
namespace FanucFocas18iAPI.Services
{
    public class ConnectionService
    {
        public string Ip { get; private set; } = "";
        public ushort Port { get; private set; } = 0;
        public int Timeout { get; private set; } = 0;
        public ushort Handle { get; private set; } = 0;

        public static readonly object @lock = new();

        public ConnectionService() { }

        public void Connect(string ip, ushort port, int timeout)
        {
            lock (@lock)
            {
                Ip = ip;
                Port = port;
                Timeout = timeout;

                if (Handle != 0)
                {
                    Console.WriteLine($"There is already a connection. Thread Id: {Environment.CurrentManagedThreadId}. Handle: {Handle}");
                    return;
                }

                short _ret = Focas1.cnc_allclibhndl3(ip, port, timeout, out ushort handle);
                Handle = handle;

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret} connecting to {ip}. Thread Id: {Environment.CurrentManagedThreadId}");

                Console.WriteLine($"Connection to {ip} established. Thread Id: {Environment.CurrentManagedThreadId}. Handle: {Handle}");
            }
        }

        public void Disconnect()
        {
            lock (@lock)
            {
                if (Handle == 0)
                {
                    return;
                }

                short _ret = Focas1.cnc_freelibhndl(Handle);

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Handle has already been freed. Thread Id: {Environment.CurrentManagedThreadId}");
                    Handle = 0;
                    return;
                }
                else if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't free handle {Handle}. Thread Id: {Environment.CurrentManagedThreadId}.");
                    return;
                }

                Console.WriteLine($"Connection closed. Thread Id: {Environment.CurrentManagedThreadId}.");
                Handle = 0;
            }
        }
    }
}