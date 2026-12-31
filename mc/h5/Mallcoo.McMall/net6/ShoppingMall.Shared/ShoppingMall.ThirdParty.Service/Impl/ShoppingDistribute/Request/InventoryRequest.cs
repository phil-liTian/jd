using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 库存相关
    /// </summary>
    public class InventoryRequest: DistributeRequest
    {
        /// <summary>
        /// 电商C端用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 电商交易订单ID
        /// </summary>
        public long TradeID { get; set; }

        /// <summary>
        /// 商品订单信息列表
        /// </summary>
        public List<InventoryProductModel> Products { get; set; }

        public InventoryRequest() {
            Products = new List<InventoryProductModel>();
        }

        public InventoryRequest(long customerID, long tradeID,long mallId)
        {
            CustomerID = customerID;
            TradeID = tradeID;
            ProjectID = mallId;
            Products = new List<InventoryProductModel>();
        }
    }
  
    /// <summary>
    /// 商品列表
    /// </summary>
    public class InventoryProductModel
    {
        /// <summary>
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 商品扣减数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品SKUID
        /// </summary>
        public string RefSkuID { get; set; }
    }
}

