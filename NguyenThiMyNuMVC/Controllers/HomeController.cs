using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace StudentNameMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
           
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}