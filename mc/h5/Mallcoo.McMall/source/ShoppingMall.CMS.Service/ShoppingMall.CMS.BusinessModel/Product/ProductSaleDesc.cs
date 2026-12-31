using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductSaleDesc
    {
        public long ID { get; set; }

        public long ProductID { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品规格编码
        /// </summary>
        public string SkuCode { get; set; }

        public Status Status { get; set; }

        public long SaleCount { get; set; }

        public long StoreCount { get; set; }

        public bool IsDefault { get; set; }
    }
}
