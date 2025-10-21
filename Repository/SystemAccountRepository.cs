
using DataAccess.Context;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        
        private readonly FunewsManagementContext _context;
        public SystemAccountRepository(FunewsManagementContext context) => _context = context;

        public void AddAccount(SystemAccount account)
        {
           
            short maxId = _context.SystemAccounts.Any() ? _context.SystemAccounts.Max(a => a.AccountId) : (short)0;

            
            account.AccountId = (short)(maxId + 1);

            _context.SystemAccounts.Add(account);
            _context.SaveChanges();
        }

        public void DeleteAccount(short accountId)
        {
            var account = _context.SystemAccounts.Find(accountId);
            if (account != null)
            {
                _context.SystemAccounts.Remove(account);
                _context.SaveChanges();
            }
        }

        public SystemAccount? GetAccountByEmail(string email)
        {
            return _context.SystemAccounts.FirstOrDefault(a => a.AccountEmail == email);
        }

        public SystemAccount? GetAccountById(short id)
        {
            return _context.SystemAccounts.Find(id);
        }

        public List<SystemAccount> GetAccounts()
        {
            return _context.SystemAccounts.ToList();
        }

        public void UpdateAccount(SystemAccount account)
        {
            _context.Entry(account).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public List<SystemAccount> SearchAccounts(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return GetAccounts(); 
            }
            return _context.SystemAccounts
                           .Where(a => a.AccountName.Contains(searchTerm) || a.AccountEmail.Contains(searchTerm))
                           .ToList();
        }
    }
}