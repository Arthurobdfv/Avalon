using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;

namespace Avalon.CharServer.PacketRegistry
{
    internal class InternalCharPacketRegistry
    {
        public static LocalPacketRegistry GetInternalCharServerPacketRegistry()
        {
            var internalRegistry = new LocalPacketRegistry();
            internalRegistry.RegisterPacket<VerifySessionRequest>();
            internalRegistry.RegisterPacket<VerifySessionResponse>();

            return internalRegistry;
        }

        public static LocalPacketRegistry GetInternalMapServerPacketRegistry()
        {
            var internalMapRegistry = new LocalPacketRegistry();
            internalMapRegistry.RegisterPacket<CharSessionMapResponse>();
            internalMapRegistry.RegisterPacket<CharSessionMapRequest>();
            return internalMapRegistry;
        }
    }
}
