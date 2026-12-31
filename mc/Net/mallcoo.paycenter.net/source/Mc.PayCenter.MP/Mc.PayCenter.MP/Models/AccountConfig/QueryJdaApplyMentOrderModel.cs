using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 查询京东聚合进件工单模板
    /// </summary>
    public class QueryJdaApplyMentOrderModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 进件申请渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户支付渠道号(即聚合支付商户号)
        /// </summary>
        public string CustomerNum { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public string MerchantState { get; set; }
        /// <summary>
        /// 申请开始时间
        /// </summary>
        public string ApplyStartTime { get; set; }
        /// <summary>
        /// 申请结束时间
        /// </summary>
        public string ApplyEndTime { get; set; }
        /// <summary>
        /// 申请者
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        /// 主体类型
        /// </summary>
        public string OrgType { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public string ShopAccountId { get; set; }
    }
}