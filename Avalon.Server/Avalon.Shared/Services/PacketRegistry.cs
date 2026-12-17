using Avalon.Shared.Packets;
using Avalon.Shared.Utils;
using System;
using System.Collections.Generic;

namespace Avalon.Shared.Services
{
    public static class PacketRegistry
    {
        public static readonly Dictionary<ushort, int> PacketLengths = new Dictionary<ushort, int>();
        private static readonly Dictionary<ushort, Func<byte[], AvalonPacket>> PacketFactories = new Dictionary<ushort, Func<byte[], AvalonPacket>>();

        public static void RegisterPacket<T>() where T : AvalonPacket, new()
        {
            PacketFactories.RegisterPacket<T>(PacketLengths);
        }

        public static bool TryCreatePacket(ushort packetId, byte[] payloadBytes, out AvalonPacket packet)
        {
            return PacketFactories.TryCreatePacket(packetId, payloadBytes, out packet);
        }
    }
}
