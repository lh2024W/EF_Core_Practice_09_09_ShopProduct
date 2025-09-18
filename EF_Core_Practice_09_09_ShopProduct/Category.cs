using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;


        public int ProductId { get; set; }
        public Product Product { get; set; }
        public List<Product> Products { get; set; }
    }
}
