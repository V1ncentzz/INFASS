using infass.Models;
using Microsoft.AspNetCore.Mvc;

namespace YourProjectName.Controllers
{
    public class AccountController : Controller
    {
        // Display Login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Process Login form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(
            string email,
            string password,
            bool rememberMe)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "Please enter your email and password.";
                return View();
            }

            // Add your actual login checking here.

            return RedirectToAction("Index", "Home");
        }

        // Display Register page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Process AJAX Register form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FullName) ||
                string.IsNullOrWhiteSpace(user.Email) ||
                string.IsNullOrWhiteSpace(user.Password) ||
                string.IsNullOrWhiteSpace(user.ConfirmPassword))
            {
                return Json(new
                {
                    success = false,
                    message = "Please complete all fields."
                });
            }

            if (user.Password != user.ConfirmPassword)
            {
                return Json(new
                {
                    success = false,
                    message = "Passwords do not match."
                });
            }

            string sqlStatement = user.Sql();

            return Json(new
            {
                success = true,
                message = "Successfully Registered!",
                fullName = user.FullName,
                email = user.Email,
                password = user.Password,
                confirmPassword = user.ConfirmPassword,
                sql = sqlStatement
            });
        }
    }
}