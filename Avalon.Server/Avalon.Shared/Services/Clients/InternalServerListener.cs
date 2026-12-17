using Avalon.Shared.Packets;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Avalon.Shared.Services.Clients
{
    public class InternalServerListener
    {
        private readonly TcpListener _listener;
        private readonly int _port;
        private readonly LocalPacketRegistry _registry;
        private readonly Func<AvalonPacket, Task<AvalonPacket?>> _packetHandler;

        public InternalServerListener(
            int port,
            LocalPacketRegistry registry,
            Func<AvalonPacket, Task<AvalonPacket?>> packetHandler)
        {
            _port = port;
            _registry = registry;
            _packetHandler = packetHandler;
            _listener = new TcpListener(IPAddress.Loopback, port);
        }

        public void Start()
        {
            _listener.Start();
            Console.WriteLine($"[{nameof(InternalServerListener)}] Listening on 127.0.0.1:{_port}");
            _ = AcceptPeersAsync();
        }

        private async Task AcceptPeersAsync()
        {
            while (true)
            {
                TcpClient peer = await _listener.AcceptTcpClientAsync();
                Console.WriteLine($"[{nameof(InternalServerListener)}] Peer connected: {peer.Client.RemoteEndPoint}");
                _ = HandlePeerAsync(peer);
            }
        }

        private async Task HandlePeerAsync(TcpClient peer)
        {
            using (peer)
            using (NetworkStream stream = peer.GetStream())
            using (var writeLock = new SemaphoreSlim(1, 1))
            {
                var buffer = new PacketStreamBuffer(_registry);
                byte[] chunk = new byte[1024];

                try
                {
                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(chunk, 0, chunk.Length);
                        if (bytesRead == 0) break;

                        buffer.PushBytes(chunk, bytesRead);

                        while (buffer.TryReadPacket(out AvalonPacket incomingPacket))
                        {
                            // Delegate the decision to whatever server owns this listener
                            AvalonPacket? replyPacket = await _packetHandler(incomingPacket);

                            if (replyPacket != null)
                            {
                                byte[] replyBytes = replyPacket.ToBytes();
                                await writeLock.WaitAsync();
                                try
                                {
                                    await stream.WriteAsync(replyBytes, 0, replyBytes.Length);
                                }
                                finally
                                {
                                    writeLock.Release();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{nameof(InternalServerListener)}] Peer error: {ex.Message}");
                }
            }
        }
    }
}