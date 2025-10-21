using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class AccountsController : Controller
    {
        private readonly ISystemAccountRepository _repo;

        public AccountsController(ISystemAccountRepository repo) => _repo = repo;

      
        private bool IsAdmin() => "Admin".Equals(HttpContext.Session.GetString("Role"));

        // GET: /Accounts
        public IActionResult Index(string searchTerm)
        {
            if (!IsAdmin()) return Forbid();
            var accounts = string.IsNullOrEmpty(searchTerm) ? _repo.GetAccounts() : _repo.SearchAccounts(searchTerm);
            ViewBag.SearchTerm = searchTerm; 
            return View(accounts);
        }

        // GET: /Accounts/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return Forbid();
            return View();
        }

        // POST: /Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("AccountId,AccountName,AccountEmail,AccountRole,AccountPassword")] SystemAccount account)
        {
            if (!IsAdmin()) return Forbid();
            if (ModelState.IsValid)
            {
                _repo.AddAccount(account);
                return RedirectToAction(nameof(Index));
            }
            return View(account);
        }

        // GET: /Accounts/Edit/5
        public IActionResult Edit(short id)
        {
            if (!IsAdmin()) return Forbid();
            var account = _repo.GetAccountById(id);
            if (account == null) return NotFound();
            return View(account);
        }

        // POST: /Accounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(short id, [Bind("AccountId,AccountName,AccountEmail,AccountRole,AccountPassword")] SystemAccount account)
        {
            if (id != account.AccountId || !IsAdmin()) return BadRequest();

            if (ModelState.IsValid)
            {
                _repo.UpdateAccount(account);
                return RedirectToAction(nameof(Index));
            }
            return View(account);
        }

        // GET: /Accounts/Delete/5
        public IActionResult Delete(short id)
        {
            if (!IsAdmin()) return Forbid();
            var account = _repo.GetAccountById(id);
            if (account == null) return NotFound();
            return View(account);
        }

        // POST: /Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(short id)
        {
            if (!IsAdmin()) return Forbid();
            _repo.DeleteAccount(id);
            return RedirectToAction(nameof(Index));
        }
    }
}