using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ISystemAccountRepository _accountRepo;
        public ProfileController(ISystemAccountRepository accountRepo) => _accountRepo = accountRepo;

        private bool IsStaff() => "Staff".Equals(HttpContext.Session.GetString("Role"));
        private short? GetCurrentUserId() => (short?)HttpContext.Session.GetInt32("UserID");

        // GET: /Profile
        public IActionResult Index()
        {
            if (!IsStaff()) return Forbid();
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var account = _accountRepo.GetAccountById(userId.Value);
            if (account == null) return NotFound();

            return View(account);
        }

        // POST: /Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index([Bind("AccountId,AccountName,AccountPassword")] SystemAccount account)
        {
            if (!IsStaff()) return Forbid();
            var userId = GetCurrentUserId();
            if (userId == null || userId != account.AccountId) return BadRequest();

            
            var existingAccount = _accountRepo.GetAccountById(userId.Value);
            if (existingAccount == null) return NotFound();

            existingAccount.AccountName = account.AccountName;
            existingAccount.AccountPassword = account.AccountPassword;

            _accountRepo.UpdateAccount(existingAccount);

            TempData["SuccessMessage"] = "Your profile has been updated successfully!";
            return RedirectToAction("Index");
        }
    }
}