using Avalon.Shared.Packets;
using System;
using System.Collections.Generic;

namespace Avalon.Shared.Utils
{
    public static class PacketRegistryHelper
    {
        public static bool TryCreatePacket(this Dictionary<ushort, Func<byte[], AvalonPacket>> packetFactories, ushort packetId, byte[] payloadBytes, out AvalonPacket packet)
        {
            if (packetFactories.TryGetValue(packetId, out var factory))
            {
                packet = factory(payloadBytes);
                return true;
            }

            packet = null;
            return false;
        }

        public static void RegisterPacket<T>(this Dictionary<ushort, Func<byte[], AvalonPacket>> packetFactories, Dictionary<ushort, int> packetLengths) where T : AvalonPacket, new()
        {
            var template = new T();
            ushort packetId = template.PacketId;

            packetFactories[packetId] = (payloadBytes) =>
            {
                var packet = new T();
                packet.Deserialize(payloadBytes);
                return packet;
            };

            if (template.ExpectedLength > 0)
            {
                packetLengths[packetId] = template.ExpectedLength;
            }
        }
    }
}
