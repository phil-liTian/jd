using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory.Model
{
    /// <summary>
    /// 第三方接口返回的原始的实体结构
    /// </summary>
    public class Item
    {
        public string SKU { get; set; }

        public string DESCRIPTION { get; set; }

        public string GROUP0CODE { get; set; }

        public string GROUP0DESC { get; set; }

        public int STOCK { get; set; }

        public decimal UPRICE { get; set; }

        public decimal BONUS { get; set; }

        public string REMARKS { get; set; }
    }
}
