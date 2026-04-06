using Microsoft.AspNetCore.Mvc;
using SV22T1020631.BusinessLayers;
using SV22T1020631.Models.Sales;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SV22T1020631.BusinessLayers.Shop;

namespace SV22T1020631.Shop.Controllers
{
    public class CartController : Controller
    {
        private const string CART_SESSION = "Shopping_Cart";

        private List<OrderDetailViewInfo> GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(CART_SESSION);
            if (!string.IsNullOrEmpty(json))
            {
                return JsonConvert.DeserializeObject<List<OrderDetailViewInfo>>(json);
            }
            return new List<OrderDetailViewInfo>();
        }

        private void SaveCartToSession(List<OrderDetailViewInfo> cart)
        {
            var json = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CART_SESSION, json);
        }

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productID, int quantity = 1, decimal salePrice = 0)
        {
            try
            {
                var cart = GetCartFromSession();
                var item = cart.FirstOrDefault(x => x.ProductID == productID);

                if (item != null)
                {
                    item.Quantity += quantity;
                }
                else
                {
                    var product = await CatalogDataService.GetProductAsync(productID);
                    if (product == null) return Json(new { success = false, message = "Sản phẩm không tồn tại" });

                    cart.Add(new OrderDetailViewInfo
                    {
                        ProductID = productID,
                        ProductName = product.ProductName,
                        Photo = product.Photo,
                        Unit = product.Unit,
                        Quantity = quantity,
                        SalePrice = salePrice > 0 ? salePrice : product.Price
                    });
                }

                SaveCartToSession(cart);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public int GetCartCount()
        {
            var cart = GetCartFromSession();
            return cart.Sum(x => x.Quantity);
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productID, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);

            if (item != null)
            {
                if (quantity <= 0) cart.Remove(item);
                else item.Quantity = quantity;

                SaveCartToSession(cart);
                return Json(new { success = true, newCount = cart.Sum(x => x.Quantity) });
            }
            return Json(new { success = false });
        }

        public IActionResult Remove(int productID)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart);
            }
            return RedirectToAction("Index");
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CART_SESSION);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                if (userId == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });

                var cart = GetCartFromSession();
                if (cart.Count == 0) return Json(new { success = false, message = "Giỏ hàng trống!" });

                var order = new Order
                {
                    CustomerID = userId.Value,
                    OrderTime = DateTime.Now,
                    Status = (OrderStatusEnum)1, 
                    DeliveryAddress = "", 
                    DeliveryProvince = ""
                };

                int orderID = await SalesDataService.AddOrderAsync(order);

                foreach (var item in cart)
                {
                    await SalesDataService.AddDetailAsync(new OrderDetail
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    });
                }

                HttpContext.Session.Remove(CART_SESSION);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}