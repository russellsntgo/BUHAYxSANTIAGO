using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class UserController : Controller
    {
        [HttpGet]
        public IActionResult Create(int id, string name)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UserModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Success", model);
            }

            return View(model);
        }

        public IActionResult Success(UserModel model)
        {
            return View(model);
        }
    }
}
