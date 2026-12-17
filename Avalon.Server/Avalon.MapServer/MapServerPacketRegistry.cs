using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Services;

namespace Avalon.MapServer
{
    public static class MapServerPacketRegistry
    {
        public static LocalPacketRegistry GetInternalMapServerPacketRegistry()
        {
            var internalRegistry = new LocalPacketRegistry();
            internalRegistry.RegisterPacket<CharSessionMapRequest>();
            internalRegistry.RegisterPacket<CharSessionMapResponse>();

            return internalRegistry;
        }
    }
}
