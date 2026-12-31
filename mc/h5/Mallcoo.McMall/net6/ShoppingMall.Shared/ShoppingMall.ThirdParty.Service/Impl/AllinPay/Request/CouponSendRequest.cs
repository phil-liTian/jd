using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request
{
    /// <summary>
    /// 发券
    /// </summary>
    public class CouponSendRequest
    {

        /// <summary>
        /// 店铺 ID
        /// </summary>
        public string shopId { get; set; }

        /// <summary>
        /// 收银员 id
        /// </summary>
        public string operUserId { get; set; }

        /// <summary>
        /// 外部发券订单号
        /// </summary>
        public string orderId { get; set; }

        /// <summary>
        /// 券类型
        /// 1-电子券
        /// 2-纸质券
        /// </summary>
        public string couponType { get; set; } = "1";

        /// <summary>
        /// 发券数量
        /// </summary>
        public string num { get; set; }

        /// <summary>
        /// 券模板 Id
        /// </summary>
        public string couponTemplateId { get; set; }

        /// <summary>
        /// 接受券的会员账号类型
        /// 1- 手机号 
        /// 2- 会员卡号
        /// 3- Openid 
        /// </summary>
        public string idType { get; set; } = "1";

        /// <summary>
        /// 接受券的会员账号
        /// </summary>
        public string memberId { get; set; }

        /// <summary>
        /// 自定义面额
        /// 券模板初始金额为 0 时有效。 金额卡券: 单位：分 计次卡券：单位：次
        /// </summary>
        public long initAmount { get; set; }
    }
}
