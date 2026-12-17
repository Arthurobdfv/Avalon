using Avalon.Shared.Packets;
using Avalon.Shared.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalon.Shared.Services
{
    public class PacketDispatcher
    {
        private readonly Dictionary<ushort, IPacketHandler> _handlers;

        public PacketDispatcher(IEnumerable<IPacketHandler> handlers)
        {
            _handlers = new Dictionary<ushort, IPacketHandler>();

            Console.WriteLine("[PacketDispatcher] --- Registering Packet Handlers ---");

            foreach (var handler in handlers)
            {
                if (_handlers.TryGetValue(handler.PacketId, out var existing))
                {
                    Console.WriteLine($"[PacketDispatcher][WARN] Duplicate PacketId 0x{handler.PacketId:X4}: replacing {existing.GetType().Name} with {handler.GetType().Name}");
                }

                _handlers[handler.PacketId] = handler;
                Console.WriteLine($"[PacketDispatcher] Registered PacketId=0x{handler.PacketId:X4} ({handler.PacketId,3}) -> {handler.GetType().Name}");
            }

            Console.WriteLine($"[PacketDispatcher] Total handlers registered: {_handlers.Count}");
            Console.WriteLine("[PacketDispatcher] -----------------------------------");
        }

        public async Task DispatchAsync(AvalonPacket packet, ClientSession session)
        {
            if (_handlers.TryGetValue(packet.PacketId, out var handler))
            {
                await handler.HandleAsync(packet, session);
            }
            else
            {
                Console.WriteLine($"[Warning] No handler registered for PacketId: 0x{packet.PacketId:X4}");
            }
        }
    }
}
