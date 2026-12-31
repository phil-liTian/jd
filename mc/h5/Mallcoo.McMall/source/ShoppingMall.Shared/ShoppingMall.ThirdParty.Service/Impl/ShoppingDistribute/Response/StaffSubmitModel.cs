using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 员工代下单-定制单提交
    /// </summary>
    public class StaffSubmitModel
    {
        /// <summary>
        /// 库存经销商ID(员工)
        /// </summary>
        public long AgentID { get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 电商商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 库存扣减数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 电商商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 库存经销商商户号
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 库存批次ID
        /// </summary>
        public long StockItemID { get; set; }
    }
}
