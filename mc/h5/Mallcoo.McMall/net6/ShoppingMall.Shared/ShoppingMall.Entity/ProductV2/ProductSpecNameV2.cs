using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ProductV2
{
    /// <summary>
    /// 商品规格分类
    /// </summary>
    public class ProductSpecNameV2
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        public string Name { get; set; }

        public string Spell { get; set; }
    }
}
