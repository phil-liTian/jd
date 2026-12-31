using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 查库存
    /// </summary>
    public class InventoryQueryRequest : DistributeRequest
    {
       
        /// <summary>
        /// 商品相关信息
        /// </summary>
        public List<QueryProductModel> Products { get; set; }

        /// <summary>
        /// 电商交易订单ID
        /// </summary>
        public long TradeID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 是否需要查询所有
        /// </summary>
        public bool ContainsAllWhenNonBind;

        public InventoryQueryRequest()
        {
            Products = new List<QueryProductModel>();
        }

        public InventoryQueryRequest(long mallID,long tradeID,long customerID)
        {
            Products = new List<QueryProductModel>();
            ProjectID = mallID;
            TradeID = tradeID;
            CustomerID = customerID;
        }
    }

    /// <summary>
    /// 查询库存商品信息
    /// </summary>
    public class QueryProductModel
    {

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品skuID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }
    }
}
