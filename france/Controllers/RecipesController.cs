using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using france.Data;
using france.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace france.Controllers
{
    // По умолчанию доступ к рецептам только у авторизованных пользователей.
    [Authorize]
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public RecipesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Recipes
        // Общая таблица с возможностью поиска, фильтрации и сортировки.
        public async Task<IActionResult> Index(string? sortOrder, string? searchString, int? categoryId)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["TimeSortParm"] = sortOrder == "time" ? "time_desc" : "time";

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;

            var recipes = _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .AsQueryable();

            // Поиск по названию и описанию.
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                if (searchString.Length > 50)
                {
                    ViewData["SearchError"] = "Строка поиска не должна превышать 50 символов.";
                }
                else
                {
                    recipes = recipes.Where(r =>
                        r.RecipeName!.Contains(searchString) ||
                        r.Description!.Contains(searchString));
                }
            }

            // Фильтрация по категории.
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                recipes = recipes.Where(r => r.CategoryId == categoryId.Value);
            }

            // Сортировка.
            recipes = sortOrder switch
            {
                "name_desc" => recipes.OrderByDescending(r => r.RecipeName),
                "time" => recipes.OrderBy(r => r.CookingTime),
                "time_desc" => recipes.OrderByDescending(r => r.CookingTime),
                _ => recipes.OrderBy(r => r.RecipeName)
            };

            ViewData["CategoryId"] = new SelectList(_context.Categories.OrderBy(c => c.CategoryName),
                "CategoryId",
                "CategoryName");

            return View(await recipes.ToListAsync());
        }

        // GET: Recipes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipes = await _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .FirstOrDefaultAsync(m => m.RecipeId == id);
            if (recipes == null)
            {
                return NotFound();
            }

            return View(recipes);
        }

        // GET: Recipes/Create
        [Authorize(Roles = "Admin,admin,root")]
        public IActionResult Create()
        {
            ViewData["AuthorId"] = new SelectList(_context.Authors, "AuthorId", "AuthorName");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Recipes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,admin,root")]
        public async Task<IActionResult> Create([Bind("RecipeId,RecipeName,Description,CategoryId,AuthorId,CookingTime,Image")] Recipes recipes, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "recipes");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    recipes.Image = "/images/recipes/" + fileName;
                }

                _context.Add(recipes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "AuthorId", "AuthorName", recipes.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", recipes.CategoryId);
            return View(recipes);
        }

        // GET: Recipes/Edit/5
        [Authorize(Roles = "Admin,admin,root")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipes = await _context.Recipes.FindAsync(id);
            if (recipes == null)
            {
                return NotFound();
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "AuthorId", "AuthorName", recipes.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", recipes.CategoryId);
            return View(recipes);
        }

        // POST: Recipes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,admin,root")]
        public async Task<IActionResult> Edit(int id, [Bind("RecipeId,RecipeName,Description,CategoryId,AuthorId,CookingTime,Image")] Recipes recipes, IFormFile? imageFile)
        {
            if (id != recipes.RecipeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "recipes");
                        Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        recipes.Image = "/images/recipes/" + fileName;
                    }

                    _context.Update(recipes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipesExists(recipes.RecipeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorId"] = new SelectList(_context.Authors, "AuthorId", "AuthorName", recipes.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", recipes.CategoryId);
            return View(recipes);
        }

        // GET: Recipes/Delete/5
        [Authorize(Roles = "Admin,admin,root")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipes = await _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .FirstOrDefaultAsync(m => m.RecipeId == id);
            if (recipes == null)
            {
                return NotFound();
            }

            return View(recipes);
        }

        // POST: Recipes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,admin,root")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipes = await _context.Recipes.FindAsync(id);
            if (recipes != null)
            {
                _context.Recipes.Remove(recipes);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecipesExists(int id)
        {
            return _context.Recipes.Any(e => e.RecipeId == id);
        }
    }
}
