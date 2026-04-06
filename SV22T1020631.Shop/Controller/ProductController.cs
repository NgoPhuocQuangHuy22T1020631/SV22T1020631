using Microsoft.AspNetCore.Mvc;
using SV22T1020631.BusinessLayers;
using SV22T1020631.Models.Catalog;

namespace SV22T1020631.Shop.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index(string searchValue = "", int categoryID = 0, decimal minPrice = 0, decimal maxPrice = 0, int page = 1)
        {
            ViewBag.SearchValue = searchValue;
            ViewBag.CategoryID = categoryID;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Page = page;
            return View();
        }
        public IActionResult Search(string searchValue = "", int categoryID = 0, decimal minPrice = 0, decimal maxPrice = 0, int page = 1)
        {
            return ViewComponent("ProductList", new
            {
                searchValue = searchValue,
                categoryID = categoryID,
                minPrice = minPrice,
                maxPrice = maxPrice,
                page = page
            });
        }
        public async Task<IActionResult> Details(int id = 0)
        {
            if (id <= 0)
            {
                return RedirectToAction("Index");
            }

            var product = await CatalogDataService.GetProductAsync(id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);

            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);

            return View(product);
        }

    }
}