using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.dto
{

    public class PromotionWithBackStockDTO
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细id
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 商品SKUID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 返回库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// 券优惠金额
        /// </summary>
        public decimal Promotion { get; set; }

        /// <summary>
        /// 券优惠对应积分
        /// </summary>
        public decimal Bonus { get; set; }

    }
}
