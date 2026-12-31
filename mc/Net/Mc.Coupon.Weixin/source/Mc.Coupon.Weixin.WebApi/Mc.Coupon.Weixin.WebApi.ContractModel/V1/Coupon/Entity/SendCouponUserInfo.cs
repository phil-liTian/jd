using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 用户信息实体-[多券领取接口]
    /// </summary>
    public class SendCouponUserInfo
    {
        /// <summary>
        /// 事务ID【非必传】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【必填】【不可重复】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 单张券订单号【目前无需业务赋值，由券中心自动生成】【全局唯一】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 投放ID【必填】
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】
        /// </summary>
        public string UserRefID { get; set; }

        /// <summary>
        /// 用户姓名【选填】
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称【选填】
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员卡号【选填】
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码【选填】
        /// </summary>
        public string Mobile { get; set; }
    }
}
