using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SV22T1020631.BusinessLayers;
using SV22T1020631.BusinessLayers.Shop;
using SV22T1020631.Models.Partner;
using System.Security.Cryptography;
using System.Text;


namespace SV22T1020631.Shop.Controllers
{
    public class AccountController : Controller
    {
        /// <summary>
        /// Helper mã hóa MD5
        /// </summary>
        private string ToMD5(string str)
        {
            if (string.IsNullOrEmpty(str)) return "";
            using (MD5 md5 = MD5.Create())
            {
                byte[] fromData = Encoding.UTF8.GetBytes(str);
                byte[] targetData = md5.ComputeHash(fromData);
                StringBuilder byte2String = new StringBuilder();
                for (int i = 0; i < targetData.Length; i++)
                {
                    byte2String.Append(targetData[i].ToString("x2"));
                }
                return byte2String.ToString();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new AccountCustomer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(AccountCustomer model, string confirmPassword)
        {
            if (model.Password != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp.");
            }

            if (ModelState.IsValid)
            {

                model.Password = ToMD5(model.Password);

                int result = CustomerAccountService.Register(model);

                if (result == -1)
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng bởi một tài khoản khác.");
                    return View(model);
                }

                if (result > 0)
                {
                    TempData["Message"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("", "Đăng ký thất bại do lỗi hệ thống.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ Email và Mật khẩu.");
                return View();
            }

            string hashedPass = ToMD5(password);

            var user = CustomerAccountService.Login(email, hashedPass);

            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác.");
                return View();
            }

            if (user.IsLocked)
            {
                ModelState.AddModelError("", "Tài khoản của bạn hiện đang bị khóa.");
                return View();
            }

            // --- LƯU SESSION ---
            HttpContext.Session.SetInt32("UserId", user.CustomerID);
            HttpContext.Session.SetString("UserDisplayName", user.ContactName ?? "Khách hàng");
            HttpContext.Session.SetString("UserName", user.CustomerName ?? "");

            await HttpContext.Session.CommitAsync();

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Profile()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null) return RedirectToAction("Login");

            var data = CustomerAccountService.GetCustomer(customerId.Value);
            if (data == null) return NotFound();

            return View(data);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null) return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null) return RedirectToAction("Login");

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Xác nhận mật khẩu mới không khớp.");
            }

            if (oldPassword == newPassword)
            {
                ModelState.AddModelError("", "Mật khẩu mới không được trùng với mật khẩu cũ.");
            }

            if (ModelState.IsValid)
            {
                string hashedOld = ToMD5(oldPassword);
                string hashedNew = ToMD5(newPassword);

                bool result = CustomerAccountService.ChangePassword(customerId.Value, hashedOld, hashedNew);

                if (result)
                {
                    TempData["Message"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    ModelState.AddModelError("", "Mật khẩu hiện tại không chính xác.");
                }
            }

            return View();
        }
        [HttpGet]
        public IActionResult EditProfile()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null) return RedirectToAction("Login");

            var data = CustomerAccountService.GetCustomer(customerId.Value);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(AccountCustomer model)
        {
            if (ModelState.IsValid)
            {
                bool result = CustomerAccountService.UpdateCustomer(model);
                if (result)
                {
                    HttpContext.Session.SetString("UserDisplayName", model.ContactName ?? "");

                    TempData["Message"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction("Profile");
                }
                ModelState.AddModelError("", "Cập nhật thất bại. Vui lòng thử lại.");
            }
            return View(model);
        }
    }
}