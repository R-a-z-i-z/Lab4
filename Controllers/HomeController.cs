using Microsoft.AspNetCore.Mvc;

namespace Lab4.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Home";
            ViewData["BodyClass"] = "Home-Page";
            ViewData["PageStylesheet"] = "HomeStyle.css";
            return View();
        }
        public IActionResult Error()
        {
            return View();
        }

    }
}
