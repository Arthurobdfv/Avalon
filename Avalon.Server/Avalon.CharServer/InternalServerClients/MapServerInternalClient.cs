using Avalon.CharServer.PacketRegistry;
using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using Avalon.Shared.Services.Clients;

namespace Avalon.CharServer.InternalServerClients
{
    public class MapServerInternalClient : InternalServerClient
    {
        private readonly IMapSessionVerificationTracker _mapSessionVerificationTracker;

        public MapServerInternalClient(IMapSessionVerificationTracker mapSessionverificationTracker)
            : base(
                  ServerConstants.MapServerInternalPort,
                  InternalCharPacketRegistry.GetInternalMapServerPacketRegistry(),
                  packet => HandleIncomingPacket(packet, mapSessionverificationTracker))
        {
            _mapSessionVerificationTracker = mapSessionverificationTracker;
        }

        private static void HandleIncomingPacket(AvalonPacket packet, IMapSessionVerificationTracker mapSessionverificationTracker)
        {
            if (packet is CharSessionMapResponse charSessionResponse)
            {
                Console.WriteLine($"[CharServer] Received CharSessionMapResponse from Map Server");
                mapSessionverificationTracker.CompleteVerification(Convert.ToInt32(charSessionResponse.AccountId), charSessionResponse.IsSessionCreated);
            }
            else
            {
                var packetType = packet.GetType();
                Console.WriteLine($"[CharServer] Received PACKET from MapServer with type ={packetType}");
            }
        }

        public async Task<bool> SendCharToMap(int accountId, int loginId1, int charId, TimeSpan timeout)
        {
            var verificationTask = _mapSessionVerificationTracker.RegisterPendingVerification(accountId);
            try
            {
                await SendAsync(new CharSessionMapRequest
                {
                    AccountId = Convert.ToUInt32(accountId),
                    LoginId1 = loginId1.ToString(),
                    
                });

                return await verificationTask.WaitAsync(timeout);
            }
            finally
            {
                _mapSessionVerificationTracker.CancelPendingVerification(accountId);
            }
        }
    }
}
