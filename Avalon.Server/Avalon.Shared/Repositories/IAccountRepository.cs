using Avalon.Shared.Models;
using System.Threading.Tasks;

namespace Avalon.Shared.Repositories
{
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(uint accountId);
        Task<Account?> GetByUsernameAsync(string username);
        Task<Account> SaveAccountAsync(Account account);
        Task<bool> DeleteAccountAsync(uint accountId);
    }
}