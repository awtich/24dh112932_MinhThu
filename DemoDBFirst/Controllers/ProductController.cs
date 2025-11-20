using DemoDBFirst.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace DemoDBFirst.Controllers
{
    public class ProductController : Controller
    {
        QLBH2026Entities db = new QLBH2026Entities();
        // GET: Product
        public ActionResult Index(decimal? _min, decimal? _max)
        {
            var proFilter = db.Products.AsQueryable();
            if (_min.HasValue)
                proFilter = proFilter.Where(s => s.Price >= _min.Value);
            if (_max.HasValue)
                proFilter = proFilter.Where(s => s.Price <= _max.Value);
            return View(proFilter.ToList());
        }
        public ActionResult IndexCustomer(decimal? _min, decimal? _max)
        {
            var proFilter = db.Products.AsQueryable();
            if (_min.HasValue)
                proFilter = proFilter.Where(s => s.Price >= _min.Value);
            if (_max.HasValue)
                proFilter = proFilter.Where(s => s.Price <= _max.Value);
            return View(proFilter.ToList());
        }
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.listcate = new SelectList(db.Categories, "IDCate", "NameCate");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product pro)
        {
            // Luôn chuẩn bị sẵn DropDownList phòng trường hợp phải quay lại View
            ViewBag.listcate = new SelectList(db.Categories, "IDCate", "NameCate");

            // BƯỚC 1: Kiểm tra xem data người dùng nhập có hợp lệ không
            // (Dựa trên các [Range], [Required]... trong Model của bạn)
            if (ModelState.IsValid)
            {
                // BƯỚC 2: SỬA ĐIỀU KIỆN IF TẠI ĐÂY
                // Kiểm tra xem người dùng CÓ upload file không
                if (pro.ImageUpload != null && pro.ImageUpload.ContentLength > 0)
                {
                    // Lấy tên file (để tránh trùng tên, nên thêm timestamp)
                    string fileName = Path.GetFileNameWithoutExtension(pro.ImageUpload.FileName);
                    string extention = Path.GetExtension(pro.ImageUpload.FileName);

                    // Ví dụ tạo tên file duy nhất:
                    // fileName = fileName + DateTime.Now.ToString("yymmssfff") + extention;

                    // Hoặc giữ nguyên tên file gốc (như code của bạn):
                    fileName = fileName + extention;

                    // Đường dẫn lưu file
                    string path = Path.Combine(Server.MapPath("~/img/"), fileName);

                    // Lưu file ảnh vào thư mục ~/img/
                    pro.ImageUpload.SaveAs(path);

                    // Gán đường dẫn file (để lưu vào DB)
                    pro.ImagePro = "~/img/" + fileName;
                }
                else
                {
                    // (Tùy chọn) Nếu người dùng không upload,
                    // bạn có thể gán một ảnh mặc định
                    pro.ImagePro = "~/img/unnamed.jpg";
                }

                // BƯỚC 3: Lưu sản phẩm vào DB
                db.Products.Add(pro);
                db.SaveChanges();

                // Chuyển về trang Index sau khi lưu thành công
                return RedirectToAction("Index");
            }

            // BƯỚC 4: Nếu ModelState không hợp lệ (ví dụ: nhập giá sai)
            // Quay lại View "Create" và hiển thị các lỗi validation
            return View(pro);
        }
        // GET: Product/Edit/5
        // (Đã thêm kiểm tra an toàn)
        [HttpGet]
        public ActionResult Edit(int? id) // <-- Dùng int? để kiểm tra null
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product pro = db.Products.Find(id);
            if (pro == null)
            {
                return HttpNotFound();
            }

            // Gửi list category và CHỌN SẴN category cũ
            ViewBag.listcate = new SelectList(db.Categories, "IDCate", "NameCate", pro.IDCate);
            return View(pro);
        }

        // POST: Product/Edit/5
        // (Đã sửa 2 lỗi logic)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product pro) // pro này là model từ Form
        {
            // Luôn chuẩn bị SelectList phòng trường hợp ModelState.IsValid == false
            ViewBag.listcate = new SelectList(db.Categories, "IDCate", "NameCate", pro.IDCate);

            if (ModelState.IsValid)
            {
                // Lấy đối tượng GỐC từ database
                var proEdit = db.Products.Find(pro.ProductID);

                // Cập nhật các trường
                proEdit.NamePro = pro.NamePro;
                proEdit.DecriptionPro = pro.DecriptionPro;
                proEdit.Price = pro.Price;
                proEdit.IDCate = pro.IDCate;

                // 1. KIỂM TRA ẢNH MỚI
                if (pro.ImageUpload != null && pro.ImageUpload.ContentLength > 0)
                {
                    // (Nên thêm code xóa ảnh cũ tại đây nếu cần)

                    // Lưu ảnh mới
                    string fileName = Path.GetFileNameWithoutExtension(pro.ImageUpload.FileName);
                    string extention = Path.GetExtension(pro.ImageUpload.FileName);
                    fileName = fileName + extention;
                    string path = Path.Combine(Server.MapPath("~/img/"), fileName);
                    pro.ImageUpload.SaveAs(path);

                    // 2. SỬA LỖI 2: Gán ảnh mới vào 'proEdit'
                    proEdit.ImagePro = "~/img/" + fileName;
                }

                // 3. SỬA LỖI 1: Xóa toàn bộ khối 'else'
                // Nếu không upload ảnh mới, 'proEdit.ImagePro' (ảnh cũ)
                // sẽ được giữ nguyên.

                // Đánh dấu đối tượng là đã sửa đổi
                // (Mặc dù gán thủ công thì không cần, nhưng nó rõ ràng)
                db.Entry(proEdit).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            // Nếu IsValid == false, quay lại form Edit với model 'pro' (đang chứa lỗi)
            return View(pro);
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Product/Delete/5
        // Action này được gọi khi người dùng bấm nút "Delete" trên form
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);

            // (Tùy chọn nâng cao: Xóa file ảnh vật lý trong thư mục ~/img/)
            // try
            // {
            //     if (!string.IsNullOrEmpty(product.ImagePro))
            //     {
            //        string imagePath = Server.MapPath(product.ImagePro);
            //        if (System.IO.File.Exists(imagePath))
            //        {
            //            System.IO.File.Delete(imagePath);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
                
            //}

            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}