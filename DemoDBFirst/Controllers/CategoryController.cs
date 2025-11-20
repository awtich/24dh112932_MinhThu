using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DemoDBFirst.Models;

namespace DemoDBFirst.Controllers
{
    public class CategoryController : Controller
    {
        // khoi tao database
        QLBH2026Entities db = new QLBH2026Entities();
        // GET: Category
        public ActionResult danhSachDanhMuc()
        {
            return View(db.Categories.ToList());
        }
        public ActionResult danhSachDanhMuc2()
        {
            return View(db.Categories.ToList());
        }
        [HttpGet]
        public ActionResult Them()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(Category cate)
        {
            db.Categories.Add(cate);
            db.SaveChanges();
            return RedirectToAction("danhSachDanhMuc2");
        }
        [HttpGet]
        public ActionResult Sua( string id)
        {
            var cate = db.Categories.Find(id);
            return View(cate);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(string id, Category cate)
        {
            var cate2 = db.Categories.Find(id);
            cate2.NameCate = cate.NameCate;
            db.SaveChanges();
            return RedirectToAction("danhSachDanhMuc2");
        }

        [HttpGet]
        public ActionResult Xoa(string id)
        {
            var cate = db.Categories.Find(id);
            return View(cate);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id, Category cate)
        {
           cate =db.Categories.Find(id.TrimEnd());
            db.Categories.Remove(cate);
            db.SaveChanges();
            return RedirectToAction("danhSachDanhMuc2");
        }
        public ActionResult ChiTiet(string id)
        {
            var cate = db.Categories.Find(id);
            return View(cate);
        }

    }
}