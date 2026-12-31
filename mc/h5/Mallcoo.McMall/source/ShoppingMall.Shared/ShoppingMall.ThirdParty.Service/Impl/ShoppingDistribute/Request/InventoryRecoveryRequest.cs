using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 退库存
    /// </summary>
    public class InventoryRecoveryRequest : DistributeRequest
    {
        /// <summary>
        /// 是否部分退库存
        /// </summary>
        public bool PartRefund { get; set; }

        /// <summary>
        /// 电商交易订单ID
        /// </summary>
        public long TradeID { get; set; }

        /// <summary>
        /// 商品订单信息列表
        /// </summary>
        public List<InventoryProductMv> Products { get; set; }

        public InventoryRecoveryRequest()
        {
            Products = new List<InventoryProductMv>();
        }

        public InventoryRecoveryRequest(long tradeID, long mallId)
        {
            PartRefund = true;
            TradeID = tradeID;
            ProjectID = mallId;
            Products = new List<InventoryProductMv>();
        }


    }

    public class InventoryProductMv
    {

        /// <summary>
        /// 商品扣减数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ReturnItemID { get; set; }

        /// <summary>
        /// 商品SKUID
        /// </summary>
        public long StockItemID { get; set; }
    }
}
