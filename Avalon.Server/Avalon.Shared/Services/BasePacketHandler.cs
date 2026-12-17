using Avalon.Shared.Packets;
using Avalon.Shared.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Avalon.Shared.Services
{
    public abstract class PacketHandler<TPacket> : IPacketHandler<TPacket>
        where TPacket : AvalonPacket
    {
        public abstract ushort PacketId { get; }

        public Task HandleAsync(AvalonPacket packet, ClientSession session)
        {
            if (packet is TPacket typedPacket)
            {
                return HandleAsync(typedPacket, session);
            }

            throw new InvalidOperationException($"Expected packet {typeof(TPacket).Name}, but received {packet.GetType().Name}.");
        }

        public abstract Task HandleAsync(TPacket packet, ClientSession session);
    }
}
