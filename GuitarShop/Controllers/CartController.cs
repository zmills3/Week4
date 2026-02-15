using Microsoft.AspNetCore.Mvc;

namespace GuitarShop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(string slug)
        {
            TempData["message"] = "Product added to cart.";

            return RedirectToAction("List", "Product");
            
        }
    }
}
