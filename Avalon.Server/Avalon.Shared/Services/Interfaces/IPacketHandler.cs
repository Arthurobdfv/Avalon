using Avalon.Shared.Packets;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Avalon.Shared.Services.Interfaces
{
    public interface IPacketHandler
    {
        ushort PacketId { get; }
        Task HandleAsync(AvalonPacket packet, ClientSession session);
    }

    public interface IPacketHandler<in TPacket> : IPacketHandler
        where TPacket : AvalonPacket
    {
        Task HandleAsync(TPacket packet, ClientSession session);
    }
}
