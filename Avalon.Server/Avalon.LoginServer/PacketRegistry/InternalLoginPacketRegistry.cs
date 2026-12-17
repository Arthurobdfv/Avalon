using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;

namespace Avalon.LoginServer.PacketRegistry
{
    internal class InternalLoginPacketRegistry
    {
        public static LocalPacketRegistry GetInternalLoginServerPacketRegistry()
        {
            var internalRegistry = new LocalPacketRegistry();
            internalRegistry.RegisterPacket<VerifySessionRequest>();
            internalRegistry.RegisterPacket<VerifySessionResponse>();

            return internalRegistry;
        }
    }
}
