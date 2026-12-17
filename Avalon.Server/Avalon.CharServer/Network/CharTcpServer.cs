using Avalon.Shared.Packets;
using Avalon.Shared.Services;
using System.Net;
using System.Net.Sockets;

namespace Avalon.CharServer.Network
{
    public class CharTcpServer
    {
        private readonly PacketDispatcher _dispatcher;
        private readonly LocalPacketRegistry _publicRegistry;

        public CharTcpServer(PacketDispatcher dispatcher, LocalPacketRegistry publicRegistry)
        {
            _dispatcher = dispatcher;
            _publicRegistry = publicRegistry;
        }

        public async Task StartAsync(int port)
        {
            var listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"[CharServer] Listening for player connections on port {port}...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }


        private async Task HandleClientAsync(TcpClient client)
        {
            var session = new ClientSession(client);

            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                var buffer = new PacketStreamBuffer(_publicRegistry);
                byte[] chunk = new byte[1024];

                try
                {
                    while (client.Connected)
                    {
                        int bytesRead = await stream.ReadAsync(chunk, 0, chunk.Length);
                        if (bytesRead == 0) break;

                        buffer.PushBytes(chunk, bytesRead);

                        while (buffer.TryReadPacket(out AvalonPacket packet))
                        {
                            await _dispatcher.DispatchAsync(packet, session);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CharServer] Client session error: {ex.Message}");
                }
            }
        }
    }

}
