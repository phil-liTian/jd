using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public class SubsidyOrderListRequest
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
        /// 补差
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 结算中心补差状态
        /// </summary>
        public string SettleSubsidyState { get; set; }

        /// <summary>
        /// 渠道补差状态
        /// </summary>
        public string ChannelSubsidyState { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 页码属性
        /// </summary>
        public PageEntity Pager { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartCreateTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndCreateTime { get; set; }
    }
}