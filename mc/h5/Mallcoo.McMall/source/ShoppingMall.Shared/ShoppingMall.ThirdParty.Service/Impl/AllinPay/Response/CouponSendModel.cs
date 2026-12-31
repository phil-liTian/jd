using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response
{
    /// <summary>
    /// 发券
    /// </summary>
    public class CouponSendModel
    {
        /// <summary>
        /// 流水号
        /// </summary>
        public string tranNo { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public string tranDateTime { get; set; }

        /// <summary>
        /// 交易券明细
        /// </summary>
        public List<CouponSendDetail> list { get; set; }
    }

    public class CouponSendDetail {

        /// <summary>
        /// 模板 ID
        /// </summary>
        public long templateId { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string couponName { get; set; }

        /// <summary>
        /// 券号
        /// </summary>
        public string couponNo { get; set; }
    }
}
