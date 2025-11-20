using System;
using System.Collections.Generic;
using System.ComponentModel; // Chứa DisplayName
using System.ComponentModel.DataAnnotations; // Chứa Range, NotMapped
using System.ComponentModel.DataAnnotations.Schema; // Chứa NotMapped
using System.Web; // Chứa HttpPostedFileBase
namespace DemoDBFirst.Models
{
    // PHẦN 1: (Bạn vừa làm - Đã đúng)
    // Gắn Metadata và thêm thuộc tính ImageUpload
    [MetadataType(typeof(ProductMetadata))]
    public partial class Product
    {
        [NotMapped]
        public HttpPostedFileBase ImageUpload { get; set; }

    }


    // PHẦN 2: (Phần bạn cần có)
    // Định nghĩa class Metadata để chứa "trang trí"
    public class ProductMetadata
    {
        // Copy tất cả các [DisplayName], [Range], v.v...
        // từ file Product.cs (file tự động sinh) vào đây.

        [DisplayName("Ma SP")]
        public int ProductID { get; set; }

        [DisplayName("Ten SP")]
        public string NamePro { get; set; }

        [DisplayName("Mo Ta SP")]
        public string DecriptionPro { get; set; }

        [DisplayName("Danh Muc")]
        public string IDCate { get; set; }

        [Range(1000, 50000, ErrorMessage = "Gia phai tu 1k den 50k")]
        [DisplayName("Gia")]
        public Nullable<decimal> Price { get; set; }

        [DisplayName("Hinh anh")]
        public string ImagePro { get; set; }
    }



}