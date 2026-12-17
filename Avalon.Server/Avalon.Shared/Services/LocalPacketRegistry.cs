using Avalon.Shared.Packets;
using Avalon.Shared.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalon.Shared.Services
{
    public class LocalPacketRegistry
    {
        public readonly Dictionary<ushort, int> PacketLengths = new Dictionary<ushort, int>();
        private readonly Dictionary<ushort, Func<byte[], AvalonPacket>> PacketFactories = new Dictionary<ushort, Func<byte[], AvalonPacket>>();


        public void RegisterPacket<T>() where T : AvalonPacket, new()
        {
            var template = new T();
            ushort packetId = template.PacketId;

            PacketFactories[packetId] = (payloadBytes) =>
            {
                var packet = new T();
                packet.Deserialize(payloadBytes);
                return packet;
            };

            if (template.ExpectedLength > 0)
            {
                PacketLengths[packetId] = template.ExpectedLength;
            }
        }

        public bool TryCreatePacket(ushort packetId, byte[] payloadBytes, out AvalonPacket packet)
        {
            return PacketFactories.TryCreatePacket(packetId, payloadBytes, out packet);
        }
    }
}
