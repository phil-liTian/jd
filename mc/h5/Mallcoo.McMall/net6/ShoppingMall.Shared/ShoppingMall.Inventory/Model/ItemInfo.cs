using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory.Model
{
    /// <summary>
    /// 第三方返回的商品信息
    /// </summary>
    public class ItemInfo
    {
        /// <summary>
        /// 商品销售编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 组别代码
        /// </summary>
        public string GroupCode { get; set; }

        /// <summary>
        /// 组别名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
