using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    /// <summary>
    /// 消息订阅请求 - 券发放通知
    /// </summary>
    public class MQCouponSendNotifyRequest : MQ.MQBaseRequest<MQCouponSendNotifyModel>, ISearchKey
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }

    /// <summary>
    /// 券发放通知内容
    /// </summary>
    public class MQCouponSendNotifyModel : MQCouponNotify
    {
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        #region 券规则数据
        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }
        #endregion

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool? IsThirdVCode { get; set; }
    }
}
