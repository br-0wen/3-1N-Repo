using Microsoft.AspNetCore.Mvc;
using mvc2.Models;

namespace mvc2.Controllers
{
    public class UserController : Controller
    {
        List<User> users = new List<User>();

        public UserController()
        {
            users = new List<User>
            {
                new User { ID = 1, Name = "Alice" },
                new User { ID = 2, Name = "Bob" },
                new User { ID = 3, Name = "Charlie" }
            };
        }

        public IActionResult Index()
        {

            User user = new User();
            user.ID = 100;
            user.Name = "Juan dela Cruz";

            ViewBag.KahitNaAnongKeyword = "User List";
            ViewData["KahitNaAno"] = true;
            ViewBag.UserInfo = user;

            return View(users);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Save(User user)
        {
            users.Add(user);

            return View("Index", users );
        }
    }
}
