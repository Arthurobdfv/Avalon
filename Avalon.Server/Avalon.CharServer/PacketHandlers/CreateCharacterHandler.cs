using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Services;

namespace Avalon.CharServer.PacketHandlers
{
    public class CreateCharacterHandler : PacketHandler<CreateCharacterRequest>
    {
        private readonly ICharacterService _characterService;

        public override ushort PacketId => (ushort)PacketIdEnum.CreateCharacterRequest;

        public CreateCharacterHandler(ICharacterService characterService)
        {
            _characterService = characterService;
        }

        public override async Task HandleAsync(CreateCharacterRequest packet, ClientSession session)
        {
            var result = await _characterService.RegisterCharacter(Convert.ToUInt32(session.AccountId!), packet);
            await session.SendAsync(new CreateCharacterResponse()
            {
                ResultStatus = result
            });
        }
    }
}
