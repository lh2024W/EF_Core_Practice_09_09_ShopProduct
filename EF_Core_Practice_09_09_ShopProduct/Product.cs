using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; } 


        public List<Shop> Shops { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }


        public int ProductAdictionId {  get; set; }
        public ProductAddition ProductAddition { get; set; }


        public List<ShopProduct> ShopProducts { get; set; }
    }
}
