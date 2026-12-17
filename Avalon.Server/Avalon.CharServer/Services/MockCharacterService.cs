using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;

namespace Avalon.CharServer.Services
{
    public class MockCharacterService : ICharacterService
    {
        public Task<List<CharSlotInfo?>> GetCharacterSlotsAsync(int accountId)
        {
            var slots = new List<CharSlotInfo?>(9);

            for (int i = 0; i < 9; i++)
            {
                if (i == 4)
                {
                    slots.Add(new CharSlotInfo
                    {
                        CharData = new CharacterSummaryDto { CharId = 1, Name = "Jaiminho", BaseLevel = 1, JobId = 1, LastMap = "Tutorial" }
                    });
                }
                else if (i == 5)
                {
                    slots.Add(new CharSlotInfo
                    {
                        CharData = new CharacterSummaryDto { CharId = 2, Name = "Jaiminho2", BaseLevel = 99, JobId = 2, LastMap = "Tutorial" }
                    });
                } 
                else
                {
                    slots.Add(new CharSlotInfo { CharData = null });
                }
            }

            return Task.FromResult(slots);
        }

        public Task<CharOperationStatusEnum> RegisterCharacter(uint accountId, CreateCharacterRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
