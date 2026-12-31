using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 获取分账比例
    /// </summary>
    public class DistributeRateRequest:DistributeRequest
    {
        /// <summary>
        /// 电商C端用户ID
        /// </summary>
        public long CustomerID { get; set; }


        /// <summary>
        /// 是否优惠价购买
        /// </summary>
        public bool HasDiscount { get; set; }

        /// <summary>
        /// 交易订单号
        /// </summary>
        public long TradeID { get; set; }


        /// <summary>
        /// 商品订单信息列表
        /// </summary>
        public List<InventoryProductModel> Products { get; set; }

        /// <summary>
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }

        public DistributeRateRequest()
        {
            Products = new List<InventoryProductModel>();
        }

        public DistributeRateRequest(long uid,long mallID, bool hasDiscount, long tradeID, string userCode)
        {
            CustomerID = uid;
            ProjectID = mallID;
            HasDiscount = hasDiscount;
            TradeID = tradeID;
            UserCode = userCode;
            Products = new List<InventoryProductModel>();
        }
    }
}
