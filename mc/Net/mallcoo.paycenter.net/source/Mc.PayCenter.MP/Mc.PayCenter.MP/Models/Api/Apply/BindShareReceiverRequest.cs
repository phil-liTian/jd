using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 添加分账接收方请求参数
    /// </summary>
    public class BindShareReceiverRequest
    {
        /// <summary>
        /// 商户Id（ShopAccount主键）
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
        /// <summary>
        ///业务渠道请求体
        /// </summary>
        public string Body { get; set; }
    }
}