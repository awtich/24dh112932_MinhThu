using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DemoDBFirst.Models;

namespace DemoDBFirst.Controllers
{
    public class CartController : Controller
    {
        // KHOI  tao csdl
        QLBH2026Entities db = new QLBH2026Entities();
        // tao danh sach cac dong hang
        public List<CartItem> GetCartItems()
        {
             var cart =Session["Cart"] as List<CartItem>;
            if (cart == null)

            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;

        }
        // GET: Cart
        // giao dien gio hang
        public ActionResult Index()
        {
            var cart = GetCartItems();
            ViewBag.Total = cart.Sum(item => item.total);
            ViewBag.Count = cart.Sum(s => s.quantity);
            return View(cart);
        }
        public ActionResult Add(int id)
        {
            var cart = GetCartItems();
            var product= db.Products.Find(id);
            var item=cart.FirstOrDefault(s => s.idPro == id);
            // truong hop sp da co trong gio hang
            if (item != null)
            {
                item.quantity++;
            }
            else
            {
                // truong hop sp chua co trong gio hang
               cart.Add(new CartItem {
                   idPro=product.ProductID,
                   namePro=product.NamePro,
                   quantity=1,
                   price=(double)product.Price

               });
                
            }
            return RedirectToAction("Index");
        }
       
        // viet ham xoa trong gio hang
        public ActionResult Remove(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(s => s.idPro == id);
            if (item != null) cart.Remove(item);
            return RedirectToAction("Index");
        }
        // thanh toan
                public ActionResult ThanhToan(int IDCus, string DCNhanHang)
        {
            var cart = GetCartItems();
            if(!cart.Any())
            {
                TempData["Error"] = "Khong co san pham de thanh toan";

                return RedirectToAction("Index", "Cart");

            }
            //tao don hang
            var order = new OrderPro
            {
                IDCus = IDCus,
                DateOrder = DateTime.Now,
                AddressDeliverry = DCNhanHang,
                TotalAmount = cart.Sum(i => i.total)
            };
            db.OrderProes.Add(order);
            db.SaveChanges();
            // luu chi tiet don hang
            foreach (var item in cart)
            {
                var orderDetail = new OrderDetail
                {
                    IDOrder = order.ID,
                    IDProduct = item.idPro,
                    Quantity = item.quantity,
                   UnitPrice = (double?)item.price
                };
                db.OrderDetails.Add(orderDetail);
            }
            db.SaveChanges();
            // sau khi thanh toan xong xoa gio hang
             
            Session["Cart"] = null;
            TempData["Success"] = "Ban da thanh toan don hang thanh cong!";
            return RedirectToAction("IndexCustomer", "Product");
        }

    }
}