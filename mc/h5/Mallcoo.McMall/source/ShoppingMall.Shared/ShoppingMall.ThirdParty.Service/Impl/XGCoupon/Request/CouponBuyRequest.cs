using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request
{
    /// <summary>
    /// 团券接口
    /// </summary>
    public class CouponBuyRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public string organizationRefId { get; set; }

        /// <summary>
        /// 券模板编码
        /// </summary>
        public string templateRefId { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 外部售券单号--- 外部售券单号，保证唯一
        /// </summary>
        public string outBizNo { get; set; }

        /// <summary>
        /// 实付金额---买券实付金额
        /// </summary>
        public string payAmount { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        public string payTime { get; set; }
    }
}
