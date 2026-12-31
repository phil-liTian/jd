using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public class SubsidyOrderListModel
    {
        public Pager<SubsidyOrderEntity> OrderList { get; set; }
    }

    public class SubsidyOrderEntity
    {
        /// <summary>
        /// 支付中心补差订单号
        /// </summary>
        public string SubsidyId { get; set; }

        /// <summary>
        /// 渠道补差订单号
        /// </summary>
        public string SubsidyOrderNo { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 补差方商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 可退补差金额
        /// </summary>
        public decimal CanReturnSubsidyAmount { get; set; }

        /// <summary>
        /// 结算中心补差状态
        /// </summary>
        public int SettleSubsidyState { get; set; }

        /// <summary>
        /// 结算中心补差状态描述
        /// </summary>
        public string SettleSubsidyStateDescription { get; set; }

        /// <summary>
        /// 渠道补差状态
        /// </summary>
        public int ChannelSubsidyState { get; set; }

        /// <summary>
        /// 渠道补差状态描述
        /// </summary>
        public string ChannelSubsidyStateDescription { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 最后执行时间
        /// </summary>
        public string UpdateTime { get; set; }

        /// <summary>
        /// 是否已经重试补差了
        /// </summary>
        public bool IsRetried { get; set; }
        /// <summary>
        /// 额外内容
        /// </summary>
        public string AdditionalContent { get; set; }
        /// <summary>
        /// 是否支持重试补差
        /// </summary>
        public bool IsSupportRetrySubsidy { get; set; }


        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }
    }
}