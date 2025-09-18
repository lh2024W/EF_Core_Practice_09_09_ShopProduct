using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new List<Product>();

        public List<ShopProduct> ShopProducts { get; set; }
    }
}
