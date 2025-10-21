using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly ISystemAccountRepository _accountRepo;
        private readonly IConfiguration _config;

       
        public LoginController(ISystemAccountRepository accountRepo, IConfiguration config)
        {
            _accountRepo = accountRepo;
            _config = config;
        }

        
        public IActionResult Index() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string email, string password)
        {
            
            var adminEmail = _config["AdminAccount:Email"];
            var adminPassword = _config["AdminAccount:Password"];

            
            if (email.Equals(adminEmail) && password.Equals(adminPassword))
            {
                HttpContext.Session.SetString("UserEmail", adminEmail);
                HttpContext.Session.SetString("Role", "Admin");
                
                HttpContext.Session.SetInt32("UserID", 0);
                return RedirectToAction("Index", "Home");
            }

            
            var account = _accountRepo.GetAccountByEmail(email);


            if (account != null && account.AccountPassword == password)
            {
               
                string role = account.AccountRole == 1 ? "Staff" : "Lecturer";
                HttpContext.Session.SetString("Role", role);
                HttpContext.Session.SetString("UserEmail", account.AccountEmail);
                HttpContext.Session.SetInt32("UserID", account.AccountId);
                if (role == "Lecturer")
                {
                    
                    return RedirectToAction("Index", "News");
                }

                
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Email hoặc mật khẩu không chính xác!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Index");
        }
    }
}