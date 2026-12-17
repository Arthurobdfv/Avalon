using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Models;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Repositories;

namespace Avalon.CharServer.Services
{
    public class CharacterService : ICharacterService
    {
        private readonly ICharacterRepository _characterRepository;
        public static int MaxCharSlots = 12;
        public CharacterService(ICharacterRepository characterRepository)
        {
            _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        }

        public async Task<List<CharSlotInfo?>> GetCharacterSlotsAsync(int accountId)
        {
            Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)} called for accountId={accountId}");

            if (accountId <= 0)
            {
                Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)}: Invalid accountId={accountId}, returning null.");
                return null;
            }

            var chars = await _characterRepository.GetAccountCharactersAsync(Convert.ToUInt32(accountId));
            if (chars == null)
            {
                Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)}: Repository returned null for accountId={accountId}.");
                return null;
            }

            Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)}: Found {chars.Count} character(s) for accountId={accountId}.");

            CharSlotInfo[] charSlotInfo = new CharSlotInfo[12];

            foreach (var character in chars)
            {
                Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)}: Mapping CharacterId={character.CharacterId}, Name='{character.Name}', SlotNumber={character.SlotNumber}.");
                charSlotInfo[character.SlotNumber] = new CharSlotInfo() { CharData = CharacterSummaryDto.FromCharacter(character) };
            }

            Console.WriteLine($"[CharacterService] {nameof(GetCharacterSlotsAsync)}: Completed slot mapping for accountId={accountId}.");
            return charSlotInfo.Select((x, idx) => x ?? new CharSlotInfo()).ToList<CharSlotInfo?>();
        }

        public async Task<CharOperationStatusEnum> RegisterCharacter(uint accountId, CreateCharacterRequest request)
        {
            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)} called: accountId={accountId}, Name='{request?.CharacterName}', Slot={request?.CharacterSlot}, BodyType={request?.BodyType}, Hairstyle={request?.Hairstyle}, HairColor={request?.HairColor}");

            if (accountId <= 0)
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: AccountId is invalid! ({accountId})");
                return CharOperationStatusEnum.ERROR;
            }

            if (request!.CharacterSlot < 0 || request!.CharacterSlot >= MaxCharSlots)
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: AccountId is invalid! ({accountId})");
                return CharOperationStatusEnum.ERROR;
            }

            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Fetching existing slots for accountId={accountId}...");
            var accountCharacters = await GetCharacterSlotsAsync(Convert.ToInt32(accountId));
            if (accountCharacters == null)
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: AccountCharacter is null for accountId {accountId}!!");
                return CharOperationStatusEnum.ERROR;
            }

            var desiredSlot = request.CharacterSlot;
            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Checking desiredSlot={desiredSlot} for accountId={accountId}...");

            if (accountCharacters![desiredSlot] == null)
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: accountCharacters for desiredSlot {desiredSlot} is null!!");
                return CharOperationStatusEnum.ERROR;
            }
            if (!accountCharacters![desiredSlot]!.IsEmpty)
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Slot {desiredSlot} rejected -> {CharOperationStatusEnum.SLOT_ALREADY_OCCUPIED}");
                return CharOperationStatusEnum.SLOT_ALREADY_OCCUPIED;
            }

            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Checking if name '{request.CharacterName}' already exists...");
            if (await CharacterNameAlreadyExistsAsync(request.CharacterName))
            {
                Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Name '{request.CharacterName}' rejected -> {CharOperationStatusEnum.NAME_ALREADY_EXISTS}");
                return CharOperationStatusEnum.NAME_ALREADY_EXISTS;
            }

            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Saving new character '{request.CharacterName}' for accountId={accountId} on slot={desiredSlot}...");
            var savedCharacter = await _characterRepository.SaveCharacterAsync(new Character()
            {
                AccountId = accountId,
                BodyType = request.BodyType,
                HairColor = request.HairColor,
                Hairstyle = request.Hairstyle,
                Name = request.CharacterName,
                SlotNumber = Convert.ToByte(desiredSlot),
                Zeny = 0,
                JobLevel = 1,
                BaseLevel = 1,
                Job = 1,
                Map = "Tutorial",
            });

            Console.WriteLine($"[CharacterService] {nameof(RegisterCharacter)}: Character saved! CharacterId={savedCharacter?.CharacterId}, Name='{savedCharacter?.Name}', Status={CharOperationStatusEnum.SUCCESS}");
            return CharOperationStatusEnum.SUCCESS;
        }

        private async Task<bool> CharacterNameAlreadyExistsAsync(string name)
        {
            Console.WriteLine($"[CharacterService] {nameof(CharacterNameAlreadyExistsAsync)} called for name='{name}'");

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine($"[CharacterService] {nameof(CharacterNameAlreadyExistsAsync)}: Name is null or whitespace, returning true.");
                return true;
            }

            var nameToLower = name.ToLower();
            bool exists = await _characterRepository.IsNameTakenAsync(name);
            Console.WriteLine($"[CharacterService] {nameof(CharacterNameAlreadyExistsAsync)}: Result for '{name}' -> exists={exists}");
            return exists;
        }
    }
}