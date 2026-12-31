using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.request
{
    /// <summary>
    /// 获取商品优惠金额、积分以及退还库存
    /// </summary>
    public class PromotionWithBackStockRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 接口标识符(订货单单号)
        /// </summary>
        public string PurchaseOrderNo { get; set; }

        /// <summary>
        /// 经销商ID
        /// </summary>
        public long AgentID { get; set; }

        /// <summary>
        /// sku集合
        /// </summary>
        public List<OrderSkuDto> SkuList { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatorName { get; set; }
    }

    /// <summary>
    /// 对应订单商品明细
    /// </summary>
    public class OrderSkuDto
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
    }
}
