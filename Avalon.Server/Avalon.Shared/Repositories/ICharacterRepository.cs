using Avalon.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalon.Shared.Repositories
{
    public interface ICharacterRepository
    {
        Task<bool> DeleteCharacterAsync(uint characterId);
        Task<List<Character>> GetAccountCharactersAsync(uint accountId);
        Task<List<Character>> GetCharactersAsync();
        Task<bool> IsNameTakenAsync(string name);
        Task<Character> SaveCharacterAsync(Character character);
    }
}
