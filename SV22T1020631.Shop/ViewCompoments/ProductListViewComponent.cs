using Microsoft.AspNetCore.Mvc;
using SV22T1020631.BusinessLayers;
using SV22T1020631.Models.Catalog;

namespace SV22T1020631.Shop.ViewComponents
{
    public class ProductListViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(
            string searchValue = "",
            int categoryID = 0,
            decimal minPrice = 0,
            decimal maxPrice = 0,
            int page = 1,
            int pageSize = 20)
        {
            var input = new ProductSearchInput()
            {
                Page = page,
                PageSize = pageSize,
                SearchValue = searchValue ?? "",
                CategoryID = categoryID,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SupplierID = 0
            };
            ViewBag.CurrentPage = page;
            ViewBag.CurrentSearchValue = searchValue;
            ViewBag.CurrentCategoryID = categoryID;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;

            var result = await CatalogDataService.ListProductsAsync(input);
            return View(result);
        }
    }
}