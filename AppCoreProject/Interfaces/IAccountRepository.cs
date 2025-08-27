using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Entities;
namespace AppCoreProject.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account> GetAccountByUsernameAsync(string username);
        Task<Account> GetAccountByIdAsync(int id);
        Task<IEnumerable<Account>> GetAllAccountsAsync();
        Task AddAccountAsync(Account account);
        Task UpdateAccountAsync(Account account);
        Task DeleteAccountAsync(int id);

        
    }
}
