using System.Security.Claims;
using france.Data;
using france.Models;
using france.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace france.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Страница входа.
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // Обработка данных формы входа.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Ищем пользователя по логину и паролю.
            //var test = _context.Authors.ToList();
            //Console.WriteLine(test);

            var user = _context.Authors
               .FirstOrDefault(u => u.Login == model.Login && u.Password == model.Password);
            
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return View(model);
            }

            // Формируем набор утверждений (claims), которые будут храниться в cookie.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.AuthorId.ToString()),
                new Claim(ClaimTypes.Name, user.Login ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // Страница регистрации нового пользователя.
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // Обработка данных формы регистрации.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Проверяем уникальность логина среди авторов.
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(a => a.Login == model.Login);
            if (existingAuthor != null)
            {
                ModelState.AddModelError(nameof(model.Login), "Автор с таким логином уже существует");
                return View(model);
            }

            // Создаём нового автора. По умолчанию даём роль "User".
            var author = new Authors
            {
                AuthorName = model.Name,
                Login = model.Login,
                Password = model.Password,
                Role = "User"
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            // После регистрации сразу выполняем вход под созданным автором.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, author.AuthorId.ToString()),
                new Claim(ClaimTypes.Name, author.Login ?? string.Empty),
                new Claim(ClaimTypes.Role, author.Role ?? "User")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        // Выход пользователя из системы.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // Страница для случаев, когда у пользователя нет прав на доступ.
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

