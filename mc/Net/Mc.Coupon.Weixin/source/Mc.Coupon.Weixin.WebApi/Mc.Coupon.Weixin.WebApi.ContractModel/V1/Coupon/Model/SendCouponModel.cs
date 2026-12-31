using Mc.Coupon.Weixin.Enum.ConponCenter;
using Mc.Coupon.Weixin.WebApi.Code;
using System;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 多券领取接口
    /// </summary>
    public class SendCouponModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public string PICMID { get; set; }

        /// <summary>
        /// 领券返回状态
        /// </summary>
        public APIClientCode Code { get; set; }

        /// <summary>
        /// 领券返回状态描述
        /// </summary>
        public string CodeMsg { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }
        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }
        /// <summary>
        /// 券码展示方式
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        #region 用户相关信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户关联ID【微信OpenID、支付宝OpenID】
        /// </summary>
        public string UserRefID { get; set; }
        #endregion

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }
    }
}
