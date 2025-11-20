using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DemoDBFirst.Models
{
    public class CartItem
    {
        public int idPro { get; set; }
        public string namePro { get; set; }
        public int quantity { get; set; }
        public double price { get; set; }
         public decimal total => quantity * (decimal)price;
    }
}