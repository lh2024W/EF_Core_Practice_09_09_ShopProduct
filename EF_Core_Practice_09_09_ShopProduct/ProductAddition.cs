using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class ProductAddition
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Picture { get; set; } = string.Empty;


        public int ProductId { get; set; }
        public Product Product { get; set; }
        
    }
}
