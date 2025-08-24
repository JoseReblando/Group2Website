using Microsoft.AspNetCore.Mvc;
using SimpleUserApp.Data;
using SimpleUserApp.Models;
using System.Linq;

namespace SimpleUserApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // Register Page
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // Login Page
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string name, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Name == name && u.Password == password);
            if (user != null)
            {
                return RedirectToAction("Welcome");
            }

            ViewBag.Error = "Invalid login credentials";
            return View();
        }

        // Welcome Page
        public IActionResult Welcome()
        {
            var users = _context.Users.ToList();
            return View(users);
        }
    }
}
