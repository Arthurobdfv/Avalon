using Avalon.CharServer.Network;
using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using Avalon.Shared.Services.Clients;
using Avalon.Shared.Utils;

namespace Avalon.CharServer.PacketHandlers
{
    public class CharConnectHandler : PacketHandler<CharConnectRequest>
    {
        private readonly InternalServerClient _loginServerClient;
        private readonly ISessionVerificationTracker _verificationTracker;
        private readonly ICharacterService _characterService;

        public override ushort PacketId => (ushort)PacketIdEnum.CharConnectRequest;

        public CharConnectHandler(
            LoginServerInternalClient loginServerClient,
            ISessionVerificationTracker verificationTracker,
            ICharacterService characterService)
        {
            _loginServerClient = loginServerClient;
            _verificationTracker = verificationTracker;
            _characterService = characterService;
        }

        public override async Task HandleAsync(CharConnectRequest packet, ClientSession session)
        {
            // 1. Registra a espera ANTES de enviar o pacote (evita race condition)
            Task<bool> verificationTask = _verificationTracker.RegisterPendingVerification(packet.AccountId);

            try
            {
                // 2. Solicita ao LoginServer que valide os tokens da sessão
                await _loginServerClient.SendAsync(new VerifySessionRequest
                {
                    AccountId = packet.AccountId,
                    LoginId1 = packet.LoginId1,
                    LoginId2 = packet.LoginId2
                });

                // 3. Aguarda no máximo 5 segundos pela resposta
                bool isValid = await verificationTask.WaitAsync(TimeSpan.FromSeconds(5));

                if (!isValid)
                {
                    Console.WriteLine($"[CharServer] Sessão inválida para AccountId={packet.AccountId}.");
                    session.Disconnect();
                    return;
                }

                // 4. Marca a sessão como autenticada e busca os personagens
                session.AccountId = packet.AccountId;
                var slots = await _characterService.GetCharacterSlotsAsync(packet.AccountId);

                var response = new CharConnectResponse
                {
                    CharacterSlots = new BinarySerializableCollection<CharSlotInfo> { Items = slots }
                };

                await session.SendAsync(response);
            }
            catch (TimeoutException)
            {
                Console.WriteLine($"[CharServer] Timeout ao verificar sessão de AccountId={packet.AccountId}.");
                session.Disconnect();
            }
            finally
            {
                // 5. Garante que qualquer pendência seja removida da memória
                _verificationTracker.CancelPendingVerification(packet.AccountId);
            }
        }
    }
}
