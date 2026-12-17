using Avalon.CharServer.InternalServerClients;
using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;

namespace Avalon.CharServer.PacketHandlers
{
    internal class CharacterSelectHandler : PacketHandler<SelectCharacterRequest>
    {
        private readonly MapServerInternalClient _mapClient;
        private readonly IMapSessionVerificationTracker _mapSessionVerificationTracker;

        public override ushort PacketId => (ushort)PacketIdEnum.SelectCharacterRequest;

        public CharacterSelectHandler(MapServerInternalClient mapClient, IMapSessionVerificationTracker mapSessionVerificationTracker)
        {
            _mapClient = mapClient;
            _mapSessionVerificationTracker = mapSessionVerificationTracker;
        }

        public override async Task HandleAsync(SelectCharacterRequest packet, ClientSession session)
        {
            Task<bool> verificationTask = _mapSessionVerificationTracker.RegisterPendingVerification(session.AccountId!.Value);
            try
            {
                await _mapClient.SendAsync(new CharSessionMapRequest()
                {
                    AccountId = Convert.ToUInt32(session.AccountId!.Value),
                    CharacterId = packet.CharacterId,
                    LoginId1 = packet.LoginId1
                });

                bool isValid = await verificationTask.WaitAsync(TimeSpan.FromSeconds(30));

                if (!isValid)
                {
                    Console.WriteLine($"[CharServer] Sessao invalida para conta {session.AccountId}");
                    session.Disconnect();
                    return;
                }

                var response = new SelectCharacterResponse()
                {
                    AccountId = session.AccountId.Value,
                    CharServerIp = "127.0.0.1",
                    LoginId1 = int.Parse(packet.LoginId1),
                    CharServerPort = ServerConstants.MapServerPort,
                    Success = isValid
                };

                await session.SendAsync(response);
                Console.WriteLine($"[CharServer] CharacterConnection Attempt for '{packet.CharacterId}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CharServer] Player socket error: {ex.Message}");
            }
        }
    }
}
