using Avalon.Shared.Packets;
using System;
using System.IO;

namespace Avalon.Shared.Utils
{
    public class PacketHelpers
    {
        public static T FromBinary<T>(byte[] payload, Func<BinaryReader, T> deserialization) where T : AvalonPacket
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);
            return deserialization(reader);
        }
    }
}
