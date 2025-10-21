using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Repository;
using System.Diagnostics;

namespace StudentNameMVC.Controllers
{
    public class NewsArticlesController : Controller
    {
        private readonly INewsArticleRepository _newsRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITagRepository _tagRepo;

        
        public NewsArticlesController(INewsArticleRepository newsRepo, ICategoryRepository categoryRepo, ITagRepository tagRepo)
        {
            _newsRepo = newsRepo;
            _categoryRepo = categoryRepo;
            _tagRepo = tagRepo;
        }

        private bool IsStaff() => "Staff".Equals(HttpContext.Session.GetString("Role"));
        private short? GetCurrentUserId() => (short?)HttpContext.Session.GetInt32("UserID");

        private void PopulateDropdowns(NewsArticle? article = null, List<int>? selectedTags = null)
        {
            if (article != null)
            {
                ViewBag.Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryId", "CategoryName", article.CategoryId);
                ViewBag.Tags = new MultiSelectList(_tagRepo.GetAllTags(), "TagId", "TagName", selectedTags);
            }
            else
            {
                ViewBag.Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryId", "CategoryName");
                ViewBag.Tags = new MultiSelectList(_tagRepo.GetAllTags(), "TagId", "TagName");
            }
        }

        

        // GET: /NewsArticles (Quản lý chung)
        public IActionResult Index()
        {
            if (!IsStaff()) return Forbid();
            var articles = _newsRepo.GetNewsArticles();
            return View(articles);
        }

        // GET: /NewsArticles/MyArticles 
        public IActionResult MyArticles()
        {
            if (!IsStaff()) return Forbid();
            var accountId = GetCurrentUserId();
            if (accountId == null) return Unauthorized();

            var articles = _newsRepo.GetNewsArticlesByAccountId(accountId.Value);
            return View("Index", articles); 
        }

       

        // GET: /NewsArticles/Details/5 (Partial View for Modal)
        public IActionResult Details(string id)
        {
            if (!IsStaff()) return Forbid();
            var article = _newsRepo.GetNewsArticleById(id);
            if (article == null) return NotFound();
            return PartialView("_DetailsPartial", article);
        }

        // GET: /NewsArticles/Create (Partial View for Modal)
        public IActionResult Create()
        {
            if (!IsStaff()) return Forbid();
            PopulateDropdowns();

            return PartialView("_CreatePartial", new NewsArticle { NewsStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NewsArticle article, List<int> tagIds)
        {
            if (!IsStaff()) return Json(new { success = false, message = "Forbidden" });

            ModelState.Remove("CreatedBy");
            ModelState.Remove("Category");
            ModelState.Remove("NewsArticleId");

            //  Kiểm tra session user id
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                Console.WriteLine("[Error] Session lost or UserID null!");
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            
            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"[ModelError] {entry.Key}: {error.ErrorMessage}");
                    }
                }
                return Json(new { success = false, message = "Invalid data provided." });
            }

         
            article.CreatedById = userId;
            article.CreatedDate = DateTime.Now;
            article.ModifiedDate = DateTime.Now;
            article.NewsArticleId = Guid.NewGuid().ToString("N").Substring(0, 20);


            try
            {
                _newsRepo.CreateNewsArticle(article, tagIds);
                Console.WriteLine($"[Success] Article created by {userId}, title={article.NewsTitle}");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EXCEPTION] {ex.Message}");
                return Json(new { success = false, message = "Server error while saving article." });
            }
        }


        // GET: /NewsArticles/Edit/5 (Partial View for Modal)
        public IActionResult Edit(string id)
        {
            if (!IsStaff()) return Forbid();
            var article = _newsRepo.GetNewsArticleById(id);
            if (article == null) return NotFound();

            var selectedTags = article.Tags.Select(t => t.TagId).ToList();
            PopulateDropdowns(article, selectedTags);
            return PartialView("_EditPartial", article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, NewsArticle article, List<int> tagIds)
        {
            if (id != article.NewsArticleId || !IsStaff())
                return Json(new { success = false, message = "Bad Request" });

            ModelState.Remove("CreatedBy");
            ModelState.Remove("Category");
            ModelState.Remove("Tags");

            if (ModelState.IsValid)
            {
                article.UpdatedById = GetCurrentUserId();
                article.ModifiedDate = DateTime.Now;
                _newsRepo.UpdateNewsArticle(article, tagIds);
                return Json(new { success = true });
            }

            // Debug: ghi lỗi ra console nếu còn invalid
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    Console.WriteLine($"[ModelError] {entry.Key}: {error.ErrorMessage}");
                }
            }

            return Json(new { success = false, message = "Invalid data provided." });
        }



        // GET: /NewsArticles/Delete/5 (Partial View for Modal)
        public IActionResult Delete(string id)
        {
            if (!IsStaff()) return Forbid();
            var article = _newsRepo.GetNewsArticleById(id);
            if (article == null) return NotFound();
            return PartialView("_DeletePartial", article);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            if (!IsStaff()) return Json(new { success = false, message = "Forbidden" });
            _newsRepo.DeleteNewsArticle(id);
            return Json(new { success = true });
        }
    }
}