using DataAccess.Models;

namespace Repository
{
    public interface ISystemAccountRepository
    {
        SystemAccount? GetAccountByEmail(string email);
        List<SystemAccount> GetAccounts();
        SystemAccount? GetAccountById(short id);
        void AddAccount(SystemAccount account);
        void UpdateAccount(SystemAccount account);
        void DeleteAccount(short accountId);
        List<SystemAccount> SearchAccounts(string searchTerm);
    }
}