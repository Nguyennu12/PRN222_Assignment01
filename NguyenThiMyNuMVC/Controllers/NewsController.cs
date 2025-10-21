using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsArticleRepository _newsRepo;

        public NewsController(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        // GET: /News 
        public IActionResult Index()
        {
            
            var activeArticles = _newsRepo.GetNewsArticles().Where(a => a.NewsStatus == true).ToList();
            return View(activeArticles);
        }

        // GET: /News/Details/
        public IActionResult Details(string id)
        {
            var article = _newsRepo.GetNewsArticleById(id);

            
            if (article == null || article.NewsStatus != true)
            {
                return NotFound();
            }
            return View(article);
        }
    }
}