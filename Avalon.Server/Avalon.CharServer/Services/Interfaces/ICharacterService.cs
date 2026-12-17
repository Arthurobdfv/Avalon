using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;

namespace Avalon.CharServer.Services.Interfaces
{
    public interface ICharacterService
    {
        Task<List<CharSlotInfo?>> GetCharacterSlotsAsync(int accountId);
        Task<CharOperationStatusEnum> RegisterCharacter(uint accountId, CreateCharacterRequest request);
    }
}
