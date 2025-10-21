using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Repository;

namespace StudentNameMVC.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryRepository _repo;
        public CategoriesController(ICategoryRepository repo) => _repo = repo;

        private bool IsStaff() => "Staff".Equals(HttpContext.Session.GetString("Role"));

        // GET: /Categories
        public IActionResult Index(string searchTerm)
        {
            if (!IsStaff()) return Forbid();
            var categories = string.IsNullOrEmpty(searchTerm) ? _repo.GetCategories() : _repo.SearchCategories(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View(categories);
        }

        // GET: /Categories/Create
        public IActionResult Create()
        {
            if (!IsStaff()) return Forbid();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CategoryName,CategoryDesciption,IsActive")] Category category)
        {
            if (!IsStaff()) return Forbid();
           
            if (ModelState.IsValid)
            {
                _repo.AddCategory(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: /Categories/Edit/5
        public IActionResult Edit(short id)
        {
            if (!IsStaff()) return Forbid();
            var category = _repo.GetCategoryById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: /Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(short id, [Bind("CategoryId,CategoryName,CategoryDesciption,IsActive")] Category category)
        {
            if (id != category.CategoryId || !IsStaff()) return BadRequest();

            if (ModelState.IsValid)
            {
                _repo.UpdateCategory(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: /Categories/Delete/5
        public IActionResult Delete(short id)
        {
            if (!IsStaff()) return Forbid();
            if (_repo.IsCategoryInUse(id))
            {
                TempData["DeleteError"] = "This category is currently in use and cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }
            var category = _repo.GetCategoryById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(short id)
        {
            if (!IsStaff()) return Forbid();
            if (_repo.IsCategoryInUse(id))
            {
                TempData["DeleteError"] = "This category is currently in use and cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }
            _repo.DeleteCategory(id);
            return RedirectToAction(nameof(Index));
        }
    }
}