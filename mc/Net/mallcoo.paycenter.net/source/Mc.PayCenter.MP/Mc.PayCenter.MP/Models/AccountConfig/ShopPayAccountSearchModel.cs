using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ShopPayAccountSearchModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        public string AccountType { get; set; }
        /// <summary>
        /// 微信进件主体类型
        /// </summary>
        public string OrgType { get; set; }
        /// <summary>
        /// 微信进件状态
        /// </summary>
        public string ApplyMentStatus { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string  MchId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>

        public long ShopId { get; set; }
        /// <summary>
        /// 支付业务状态
        /// </summary>

        public string PayBusinessStatus { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public string ShopStatus { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public string ApplyChannel { get; set; }
    }
}