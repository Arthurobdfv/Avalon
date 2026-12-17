using Avalon.Shared.Packets;
using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Avalon.Shared.Services.Clients
{
    public class InternalServerClient
    {
        private readonly string _host;
        private readonly int _port;
        private readonly LocalPacketRegistry _registry;
        private readonly Action<AvalonPacket> _onPacketReceived;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

        private NetworkStream? _activeStream;

        public bool IsConnected => _activeStream != null;

        public InternalServerClient(
            int port,
            LocalPacketRegistry registry,
            Action<AvalonPacket> onPacketReceived,
            string host = "127.0.0.1")
        {
            _host = host;
            _port = port;
            _registry = registry;
            _onPacketReceived = onPacketReceived;
        }

        public void Start()
        {
            _ = MaintainConnectionLoopAsync();
        }

        public async Task SendAsync(AvalonPacket packet)
        {
            NetworkStream? stream = _activeStream;
            if (stream == null)
            {
                throw new InvalidOperationException("Cannot send packet: InternalServerClient is not connected.");
            }

            byte[] bytes = packet.ToBytes();
            await _writeLock.WaitAsync();
            try
            {
                await stream.WriteAsync(bytes, 0, bytes.Length);
            }
            finally
            {
                _writeLock.Release();
            }
        }

        private async Task MaintainConnectionLoopAsync()
        {
            while (true)
            {
                try
                {
                    using var client = new TcpClient();
                    Console.WriteLine($"[{nameof(InternalServerClient)}] Connecting to {_host}:{_port}...");
                    await client.ConnectAsync(_host, _port);
                    Console.WriteLine($"[{nameof(InternalServerClient)}] Connected to {_host}:{_port}!");

                    using NetworkStream stream = client.GetStream();
                    _activeStream = stream;

                    var buffer = new PacketStreamBuffer(_registry);
                    byte[] chunk = new byte[1024];

                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(chunk, 0, chunk.Length);
                        if (bytesRead == 0)
                        {
                            Console.WriteLine($"[{nameof(InternalServerClient)}] Peer closed connection.");
                            break;
                        }

                        buffer.PushBytes(chunk, bytesRead);

                        while (buffer.TryReadPacket(out AvalonPacket packet))
                        {
                            _onPacketReceived(packet);
                        }
                    }
                }
                catch (SocketException)
                {
                    // Peer not online yet; wait and retry
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{nameof(InternalServerClient)}] Connection error: {ex.Message}");
                }
                finally
                {
                    _activeStream = null;
                }

                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}