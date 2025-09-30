using Microsoft.AspNetCore.Mvc;
using dotnet_mvc_first_app.Models;

namespace dotnet_mvc_first_app.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            var profile = new ProfileViewModel
            {
                Name = "Nadira Anindita",
                Role = "Web Developer",
                FollowersCount = 753,
                FollowingCount = 430,
                FriendsCount = 369,
                Email = "nadira@example.com"
            };

            return View(profile); // Kirim model ke view
        }
    }
}
