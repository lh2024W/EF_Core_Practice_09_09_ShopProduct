using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class ShopProduct
    {
        public int ShopId { get; set; }
        public Shop Shop { get; set; }


        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
