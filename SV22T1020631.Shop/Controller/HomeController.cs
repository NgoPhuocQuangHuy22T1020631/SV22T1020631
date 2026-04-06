
using Microsoft.AspNetCore.Mvc;

namespace SV22T1020631.Shop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int page = 1) 
        {
            ViewBag.Page = page; 
            return View();
        }
    }
}
