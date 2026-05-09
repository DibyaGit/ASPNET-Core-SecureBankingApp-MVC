using Microsoft.AspNetCore.Mvc;
using OnlineBankingApp.Models;
using OnlineBankingApp.Filters;

namespace OnlineBankingApp.Controllers
{
    [LogActionFilter]
    public class AccountController : Controller
    {
        private static readonly List<Account> _accounts = new()
        {
            new Account { Id = 1, Username = "Alice", Role = "Admin", Balance = 1500.50m },
            new Account { Id = 2, Username = "Bob", Role = "Customer", Balance = 250.00m }
        };

        // 1. WE STACKED THE BOUNCERS! 
        // First, AuthFilter makes sure they have a name tag.
        // Second, RoleAuthFilter makes sure their role is exactly "Admin".
        [AuthFilter]
        [RoleAuthFilter("Admin")]
        public IActionResult Index()
        {
            return View(_accounts);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username)
        {
            if (!string.IsNullOrEmpty(username))
            {
                var existingUser = _accounts.FirstOrDefault(account =>
                    string.Equals(account.Username, username, StringComparison.OrdinalIgnoreCase));

                if (existingUser != null)
                {
                    HttpContext.Session.SetString("Username", existingUser.Username ?? "");
                    HttpContext.Session.SetString("Role", existingUser.Role ?? "");

                    return RedirectToAction("Index");
                }
            }

            return View();
        }

        // 2. We added this new door! This is where the Admin Bouncer sends rule-breakers.
        public IActionResult AccessDenied()
        {
            return View();
        }
        // This is our self-destruct button!
        public IActionResult TestCrash()
        {
            // We are literally telling the code to panic and crash right here.
            throw new Exception("Oh no! The database exploded!");
        }
    }
}