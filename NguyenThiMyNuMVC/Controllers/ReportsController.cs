using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class ReportsController : Controller
    {
        private readonly INewsArticleRepository _newsRepo;
        public ReportsController(INewsArticleRepository newsRepo) => _newsRepo = newsRepo;

        private bool IsAdmin() => "Admin".Equals(HttpContext.Session.GetString("Role"));

        public IActionResult Index(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin()) return Forbid();

           
            if (startDate == null || endDate == null)
            {
                return View();
            }

           
            var articles = _newsRepo.GetNewsArticlesByPeriod(startDate.Value, endDate.Value);
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            return View(articles);
        }
    }
}