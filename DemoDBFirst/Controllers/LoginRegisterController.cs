using DemoDBFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace DemoDBFirst.Controllers
{
    public class LoginRegisterController : Controller
    {
        QLBH2026Entities db = new QLBH2026Entities();
        // GET: LoginRegister
        // Tao form login
        public ActionResult Index()
        {
            return View();
        }
        // xu ly login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AdminUser adminUser)
        {

            var checkID = db.AdminUsers.
                Where(s => s.ID.Equals(adminUser.ID));
            var checkPass = db.AdminUsers.
               Where(s => s.PasswordUser.Equals(adminUser.PasswordUser));
            if (checkID == null)
            {
                ViewBag.ErrLoginID = "sai ID";
                return View("Index");
            }
            if (checkPass == null)
            {
                ViewBag.ErrLoginPass = "sai passwprd";
                return View("Index");
            }
            if (checkID != null && checkPass != null)
            {
                Session["ID"] = adminUser.ID;
                Session["RoleUser"] = adminUser.RoleUser;
                if (Session["RoleUser"].ToString() == "admin")
                {
                    return RedirectToAction("Index", "Product");
                }
                else
                {
                    return RedirectToAction("IndexCustomer", "Product");
                }

            }
            return View("Index");
        }
        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction("Index", "LoginRegister");
        }
        [HttpGet] // Bạn có thể thêm [HttpGet] cho rõ ràng, hoặc không cần cũng được
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(AdminUser adminUser)
        {
            var user = db.AdminUsers.FirstOrDefault(
        s => s.ID.Equals(adminUser.ID) &&
             s.PasswordUser.Equals(adminUser.PasswordUser)
    );

            // 2. Kiểm tra xem có tìm thấy người dùng không
            if (user != null)
            {
                // Đăng nhập thành công
                // Lưu thông tin từ ĐÚNG user trong database, không phải từ form
                Session["ID"] = user.ID;
                Session["RoleUser"] = user.RoleUser;

                if (user.RoleUser == "admin")
                {
                    return RedirectToAction("Index", "Product");
                }
                else
                {
                    return RedirectToAction("IndexCustomer", "Product");
                }
            }
            else
            {
                // Đăng nhập thất bại, kiểm tra xem sai ID hay sai Mật khẩu
                var checkID = db.AdminUsers.Any(s => s.ID.Equals(adminUser.ID));
                if (!checkID)
                {
                    ViewBag.ErrLoginID = "Sai ID";
                }
                else
                {
                    ViewBag.ErrLoginPass = "Sai mật khẩu";
                }

                // Trả về view "Index" để hiển thị lại form login
                return View("Index");
            }
        }
    }
}