using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request
{
    /// <summary>
    /// 直充下单
    /// </summary>
    public class CQDirectSubmitRequest:CQBaseRequest
    {
        /// <summary>
        /// 商户提交的订单号，最长32位(商户保证其唯一性)
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 充值账号
        /// </summary>
        public string recharge_number { get; set; }

        /// <summary>
        /// 充值产品编号
        /// </summary>
        public int product_id { get; set; }

        /// <summary>
        /// 充值数量（默认为1），数量范围1-99
        /// </summary>
        public int amount { get; set; }

        /// <summary>
        /// 橙券主动通知订单结果地址
        /// </summary>
        public string notify_url { get; set; }

        /// <summary>
        /// 版本号（默认传 1.0）
        /// </summary>
        public string version { get; set; } = "1.0";
    }
}
