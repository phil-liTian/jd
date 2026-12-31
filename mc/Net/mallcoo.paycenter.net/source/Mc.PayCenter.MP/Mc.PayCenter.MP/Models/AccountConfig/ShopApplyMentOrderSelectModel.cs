using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ShopApplyMentOrderSelectModel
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
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户支付渠道号(即渠道商户号)
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public string AccountType { get; set; }
        /// <summary>
        /// 微信商户状态
        /// </summary>
        public string WxMerchantState { get; set; }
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