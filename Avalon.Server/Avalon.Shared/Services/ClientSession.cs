using Avalon.Shared.Packets;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Avalon.Shared.Services
{
    public class ClientSession
    {
        private readonly TcpClient _client;
        private readonly NetworkStream _stream;

        public int? AccountId { get; set; }
        public bool IsAuthenticated => AccountId.HasValue;

        public ClientSession(TcpClient client)
        {
            _client = client;
            _stream = client.GetStream();
        }

        public async Task SendAsync(AvalonPacket packet)
        {
            byte[] data = packet.ToBytes();
            await _stream.WriteAsync(data, 0, data.Length);
        }

        public void Disconnect() => _client.Close();
    }
}
